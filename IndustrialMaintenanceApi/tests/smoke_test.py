"""Optional HTTP integration test; uses a temporary SQLite DB, not the user's DB."""
import json
import os
import socket
import subprocess
import tempfile
import time
from datetime import datetime, timedelta, timezone
from pathlib import Path
from urllib.error import HTTPError, URLError
from urllib.request import Request, urlopen

PROJECT = Path(__file__).resolve().parents[1]
checks = 0


def check(condition, message):
    global checks
    if not condition:
        raise AssertionError(message)
    checks += 1


def date_after(**kwargs):
    return (datetime.now(timezone.utc) + timedelta(**kwargs)).isoformat()


def request(base, method, path, expected, body=None):
    data = None if body is None else json.dumps(body).encode()
    req = Request(base + path, data=data, method=method,
                  headers={"Content-Type": "application/json"} if data else {})
    try:
        with urlopen(req, timeout=5) as response:
            status = response.status
            text = response.read()
            headers = dict(response.headers)
    except HTTPError as error:
        status = error.code
        text = error.read()
        headers = dict(error.headers)
    check(status == expected, f"{method} {path}: expected {expected}, got {status}: {text!r}")
    return json.loads(text) if text else None, headers


def check_swagger(base):
    # Swagger UI is served locally, and the development root redirects to it.
    with urlopen(base + "/", timeout=5) as response:
        html = response.read().decode()
        check(response.status == 200 and response.geturl().endswith("/swagger/index.html"),
              "development root redirects to Swagger UI")
        check("Swagger" in html and "swagger-ui-bundle.js" in html,
              "Swagger UI HTML loads")
    with urlopen(base + "/swagger/swagger-ui-bundle.js", timeout=5) as response:
        check(response.status == 200 and len(response.read()) > 10000,
              "Swagger UI assets are available from the API server")

    document, _ = request(base, "GET", "/swagger/v1/swagger.json", 200)
    check(document["info"]["version"] == "v1", "OpenAPI v1 document")
    routes = {
        "/api/equipment": {"get": "200", "post": "201"},
        "/api/equipment/{id}": {"get": "200", "put": "200", "delete": "204"},
        "/api/equipment/{id}/condition": {"put": "200"},
        "/api/technicians": {"get": "200", "post": "201"},
        "/api/technicians/{id}": {"get": "200", "put": "200", "delete": "204"},
        "/api/tasks": {"get": "200", "post": "201"},
        "/api/tasks/{id}": {"get": "200", "put": "200", "delete": "204"},
        "/api/tasks/{id}/start": {"post": "200"},
        "/api/tasks/{id}/complete": {"post": "200"},
        "/api/tasks/{id}/cancel": {"post": "200"},
        "/api/reports/schedule": {"get": "200"},
        "/api/reports/critical": {"get": "200"},
        "/api/reports/equipment-summary": {"get": "200"},
        "/api/reports/technician-workload": {"get": "200"},
    }
    paths = document["paths"]
    check(set(paths) == set(routes), "Swagger documents exactly the 14 API paths")
    check(sum(len(methods) for methods in routes.values()) == 23, "23 API operations")
    for path, methods in routes.items():
        check(set(paths[path]) == set(methods), f"correct HTTP methods for {path}")
        for method, status in methods.items():
            operation = paths[path][method]
            check(status in operation["responses"], f"documented success: {method} {path}")
            check(bool(operation.get("summary")), f"operation title: {method} {path}")
            check(all(p["name"] != "cancellationToken" for p in operation.get("parameters", [])),
                  f"CancellationToken is not a client input: {method} {path}")
    condition = paths["/api/equipment/{id}/condition"]["put"]
    check({"200", "400", "404", "409"} <= set(condition["responses"]),
          "documented condition response codes")
    create = paths["/api/equipment"]["post"]
    check("requestBody" in create and {"201", "400", "409"} <= set(create["responses"]),
          "documented create request and response codes")
    schemas = document["components"]["schemas"]
    check("EquipmentRequest" in schemas and "EquipmentResponse" in schemas,
          "request and response schemas are separate")
    check({"inventoryNumber", "name", "location", "criticality"} <= set(schemas["EquipmentRequest"]["required"]),
          "equipment required fields in Swagger")
    check({"equipmentId", "technicianId", "description", "deadlineUtc"} <=
          set(schemas["MaintenanceTaskRequest"]["required"]), "task required fields in Swagger")
    check("priorityScore" not in schemas["MaintenanceTaskRequest"]["properties"] and
          "priorityScore" in schemas["MaintenanceTaskResponse"]["properties"],
          "computed priority belongs to response schema only")
    check({"Operational", "Faulty"} <= set(schemas["EquipmentStatus"]["enum"]),
          "enum schema documents string values")


def run_tests(base):
    check_swagger(base)
    def req(method, path, code, body=None):
        return request(base, method, path, code, body)[0]

    # Initial DB and combined reports
    check(len(req("GET", "/api/equipment", 200)) == 3, "seed: equipment")
    check(len(req("GET", "/api/technicians", 200)) == 3, "seed: technicians")
    check(len(req("GET", "/api/tasks", 200)) == 3, "seed: tasks")
    schedule = req("GET", "/api/reports/schedule", 200)
    check(schedule[0]["priorityScore"] == 100, "seed: critical compressor at top")
    check(schedule[0]["equipmentName"] and schedule[0]["technicianName"], "three-model join")
    check(req("GET", "/api/reports/critical", 200)[0]["priority"] == "Critical", "critical report")
    check(len(req("GET", "/api/reports/equipment-summary", 200)) == 3, "equipment report")
    check(len(req("GET", "/api/reports/technician-workload", 200)) == 3, "workload report")

    eq = {"inventoryNumber": "TEST-001", "name": "Test pump", "location": "Shop", "criticality": 4}
    equipment, headers = request(base, "POST", "/api/equipment", 201, eq)
    eid = equipment["id"]
    check(headers.get("Location", "").endswith(f"/api/equipment/{eid}"), "201 Location")
    check(isinstance(eid, int) and eid > 0, "integer ID generated")
    check(set(equipment) == {"id", "inventoryNumber", "name", "location", "criticality", "status",
                            "downtimeHours"}, "equipment public DTO")
    check(req("GET", f"/api/equipment/{eid}", 200) == equipment, "GET returns equipment DTO")
    not_found = req("GET", "/api/equipment/999999", 404)
    check(not_found["status"] == 404 and not_found["detail"], "controller returns ProblemDetails")
    req("PUT", "/api/equipment/999999", 404, eq)
    req("DELETE", "/api/equipment/999999", 404)
    req("POST", "/api/equipment", 409, {**eq, "inventoryNumber": " test-001 "})
    req("POST", "/api/equipment", 400, {**eq, "criticality": 9})
    req("POST", "/api/equipment", 400, {**eq, "id": 123})
    req("POST", "/api/equipment", 400, {**eq, "name": "   "})
    req("POST", "/api/equipment", 400, {**eq, "criticality": "wrong"})
    req("PUT", f"/api/equipment/{eid}", 200, {**eq, "name": "Updated pump"})
    req("PUT", f"/api/equipment/{eid}", 409, {**eq, "inventoryNumber": "P-101"})
    check(req("GET", f"/api/equipment/{eid}", 200)["inventoryNumber"] == "TEST-001",
          "failed update does not persist")
    req("PUT", f"/api/equipment/{eid}/condition", 400, {"status": "Unknown", "downtimeHours": 0})
    req("PUT", f"/api/equipment/{eid}/condition", 400, {"status": 1, "downtimeHours": 0})
    req("PUT", f"/api/equipment/{eid}/condition", 400, {"status": "Faulty", "downtimeHours": -1})
    req("PUT", f"/api/equipment/{eid}/condition", 400, {"downtimeHours": 4})
    req("PUT", f"/api/equipment/{eid}/condition", 409, {"status": "Operational", "downtimeHours": 3})

    tech = {"fullName": "Test Mechanic", "specialization": "Mechanical", "maxActiveTasks": 1,
            "isAvailable": True}
    technician, tech_headers = request(base, "POST", "/api/technicians", 201, tech)
    tid = technician["id"]
    check(tech_headers.get("Location", "").endswith(f"/api/technicians/{tid}"), "technician Location")
    check(set(technician) == {"id", "fullName", "specialization", "maxActiveTasks",
                             "isAvailable"}, "technician public DTO")
    req("GET", f"/api/technicians/{tid}", 200)
    req("POST", "/api/technicians", 400, {**tech, "maxActiveTasks": 0})
    req("PUT", f"/api/technicians/{tid}", 200, {**tech, "fullName": "Updated mechanic"})
    unavailable_id = req("POST", "/api/technicians", 201, {**tech, "isAvailable": False})["id"]
    replacement_id = req("POST", "/api/technicians", 201, {**tech, "fullName": "Replacement",
                                                          "maxActiveTasks": 2})["id"]
    workload = req("GET", "/api/reports/technician-workload", 200)
    empty_tech = next(row for row in workload if row["technicianId"] == replacement_id)
    check(empty_tech["activeTasks"] == 0 and empty_tech["canAcceptTask"], "GroupJoin preserves empty technician")
    summary = req("GET", "/api/reports/equipment-summary", 200)
    empty_equipment = next(row for row in summary if row["equipmentId"] == eid)
    check(empty_equipment["totalTasks"] == 0, "GroupJoin preserves empty equipment")

    plan = {"equipmentId": eid, "technicianId": tid, "description": "Check pump",
            "deadlineUtc": date_after(days=7)}
    req("POST", "/api/tasks", 400, {k: v for k, v in plan.items() if k != "technicianId"})
    req("POST", "/api/tasks", 404, {**plan, "equipmentId": 999999})
    req("POST", "/api/tasks", 404, {**plan, "technicianId": 999999})
    req("POST", "/api/tasks", 409, {**plan, "technicianId": unavailable_id})
    req("POST", "/api/tasks", 400, {k: v for k, v in plan.items() if k != "deadlineUtc"})
    req("POST", "/api/tasks", 400, {**plan, "deadlineUtc": None})
    req("POST", "/api/tasks", 400, {**plan, "deadlineUtc": "0001-01-01T00:00:00Z"})
    req("POST", "/api/tasks", 400, {**plan, "equipmentId": 0})
    req("POST", "/api/tasks", 400, {**plan, "priorityScore": 100})
    task, task_headers = request(base, "POST", "/api/tasks", 201, plan)
    task_id = task["id"]
    check(task_headers.get("Location", "").endswith(f"/api/tasks/{task_id}"), "task Location")
    check(set(task) == {"id", "equipmentId", "technicianId", "description", "deadlineUtc",
                        "status", "priorityScore", "priority"}, "task public DTO")
    check(task["priorityScore"] == 40 and task["priority"] == "Medium", "initial priority")
    req("POST", "/api/tasks", 409, plan)
    req("DELETE", f"/api/equipment/{eid}", 409)
    req("DELETE", f"/api/technicians/{tid}", 409)

    # Reassignment is validated and the aggregate reports reflect it.
    req("PUT", f"/api/tasks/{task_id}", 409, {**plan, "technicianId": unavailable_id})
    reassigned = req("PUT", f"/api/tasks/{task_id}", 200, {**plan, "technicianId": replacement_id})
    check(reassigned["technicianId"] == replacement_id, "technician reassigned")
    extra_id = req("POST", "/api/tasks", 201, {**plan, "technicianId": replacement_id})["id"]
    req("PUT", f"/api/technicians/{replacement_id}", 409,
        {**tech, "fullName": "Replacement", "maxActiveTasks": 1})
    assigned = next(row for row in req("GET", "/api/reports/schedule", 200) if row["taskId"] == task_id)
    check(assigned["equipmentName"] == "Updated pump" and assigned["technicianName"] == "Replacement",
          "SQL join returns names from both related tables")
    req("DELETE", f"/api/tasks/{extra_id}", 204)
    req("PUT", f"/api/tasks/{task_id}", 200, plan)

    req("PUT", f"/api/equipment/{eid}/condition", 200, {"status": "Faulty", "downtimeHours": 24})
    task = req("GET", f"/api/tasks/{task_id}", 200)
    check(task["priorityScore"] == 80 and task["priority"] == "Critical", "dynamic fault priority")
    critical = req("GET", "/api/reports/critical", 200)
    check(any(row["taskId"] == task_id for row in critical), "dynamic priority in report")
    req("PUT", f"/api/equipment/{eid}", 200, {**eq, "criticality": 3})
    check(req("GET", f"/api/tasks/{task_id}", 200)["priorityScore"] == 70, "criticality change")
    req("PUT", f"/api/equipment/{eid}", 200, eq)
    req("PUT", f"/api/equipment/{eid}/condition", 200, {"status": "Operational", "downtimeHours": 0})
    check(req("GET", f"/api/tasks/{task_id}", 200)["priorityScore"] == 40, "restored condition")

    # Time-dependent priority: no writes between two GETs.
    short_plan = {**plan, "deadlineUtc": date_after(seconds=5)}
    check(req("PUT", f"/api/tasks/{task_id}", 200, short_plan)["priorityScore"] == 50, "due soon")
    time.sleep(5.2)
    check(req("GET", f"/api/tasks/{task_id}", 200)["priorityScore"] == 60, "priority rises after deadline")
    req("PUT", f"/api/tasks/{task_id}", 200, plan)

    workload = req("GET", "/api/reports/technician-workload", 200)
    row = next(item for item in workload if item["technicianId"] == tid)
    check(row["activeTasks"] == 1 and not row["canAcceptTask"], "capacity report")
    req("POST", f"/api/tasks/{task_id}/complete", 409)
    req("PUT", f"/api/technicians/{tid}", 200, {**tech, "isAvailable": False})
    req("POST", f"/api/tasks/{task_id}/start", 409)
    req("PUT", f"/api/technicians/{tid}", 200, tech)
    started = req("POST", f"/api/tasks/{task_id}/start", 200)
    check(started["status"] == "InProgress" and started["priorityScore"] == 45, "start")
    req("POST", f"/api/tasks/{task_id}/start", 409)
    req("PUT", f"/api/tasks/{task_id}", 409, plan)
    req("POST", f"/api/tasks/{task_id}/cancel", 409)
    req("DELETE", f"/api/tasks/{task_id}", 409)
    completed = req("POST", f"/api/tasks/{task_id}/complete", 200)
    check(completed["status"] == "Completed" and completed["priority"] == "Inactive"
          and completed["priorityScore"] == 0, "complete")
    req("POST", f"/api/tasks/{task_id}/complete", 409)
    req("PUT", f"/api/tasks/{task_id}", 409, plan)
    check(not any(row["taskId"] == task_id for row in req("GET", "/api/reports/schedule", 200)),
          "closed task absent from active schedule")
    summary = req("GET", "/api/reports/equipment-summary", 200)
    row = next(item for item in summary if item["equipmentId"] == eid)
    check(row["completedTasks"] == 1 and row["activeTasks"] == 0, "equipment summary")
    second_id = req("POST", "/api/tasks", 201, plan)["id"]
    req("POST", f"/api/tasks/{second_id}/cancel", 200)
    req("DELETE", f"/api/tasks/{second_id}", 204)
    req("GET", f"/api/tasks/{second_id}", 404)
    req("DELETE", f"/api/tasks/{task_id}", 204)
    req("DELETE", f"/api/technicians/{unavailable_id}", 204)
    req("DELETE", f"/api/technicians/{replacement_id}", 204)
    req("DELETE", f"/api/technicians/{tid}", 204)
    req("GET", f"/api/technicians/{tid}", 404)

    # Keep one record for checking persistence after a restart.
    return eid


def main():
    with socket.socket() as sock:
        sock.bind(("127.0.0.1", 0))
        port = sock.getsockname()[1]
    base = f"http://127.0.0.1:{port}"

    subprocess.run(["dotnet", "build", str(PROJECT / "IndustrialMaintenanceApi.csproj"), "-warnaserror"],
                   check=True)
    with tempfile.TemporaryDirectory() as temp:
        env = os.environ.copy()
        env["ConnectionStrings__DefaultConnection"] = f"Data Source={temp}/test.db;Foreign Keys=True"
        log_path = Path(temp) / "server.log"

        def start(environment="Development"):
            server_env = {**env, "ASPNETCORE_ENVIRONMENT": environment, "DOTNET_ENVIRONMENT": environment}
            with log_path.open("a") as log:
                process = subprocess.Popen(
                    ["dotnet", str(PROJECT / "bin/Debug/net10.0/IndustrialMaintenanceApi.dll"), "--urls", base],
                    cwd=PROJECT, env=server_env, stdout=log, stderr=subprocess.STDOUT)
            for _ in range(150):
                if process.poll() is not None:
                    raise RuntimeError(log_path.read_text())
                try:
                    with urlopen(base + "/api/equipment", timeout=1) as response:
                        if response.status == 200:
                            return process
                except (URLError, TimeoutError):
                    time.sleep(0.2)
            stop(process)
            raise RuntimeError("Server startup timeout:\n" + log_path.read_text())

        def stop(process):
            process.terminate()
            try:
                process.wait(timeout=10)
            except subprocess.TimeoutExpired:
                process.kill()
                process.wait()

        process = start()
        try:
            eid = run_tests(base)
        finally:
            stop(process)

        process = start()
        try:
            item, _ = request(base, "GET", f"/api/equipment/{eid}", 200)
            check(item["inventoryNumber"] == "TEST-001", "data persists after restart")
            request(base, "DELETE", f"/api/equipment/{eid}", 204)
            request(base, "GET", f"/api/equipment/{eid}", 404)
            check(len(request(base, "GET", "/api/equipment", 200)[0]) == 3, "seed not duplicated")
        finally:
            stop(process)

        # Outside Development Swagger is not published, while the actual API still works.
        process = start("Production")
        try:
            request(base, "GET", "/swagger/index.html", 404)
            request(base, "GET", "/swagger/v1/swagger.json", 404)
            check(len(request(base, "GET", "/api/equipment", 200)[0]) == 3,
                  "production API remains available")
        finally:
            stop(process)

    print(f"PASS: {checks} HTTP and data assertions.")


if __name__ == "__main__":
    main()
