import http.cookiejar
import re
import sys
import urllib.error
import urllib.parse
import urllib.request
from html.parser import HTMLParser

BASE = sys.argv[1] if len(sys.argv) > 1 else "http://localhost:5081"
BASE = BASE.rstrip("/")

class NoRedirect(urllib.request.HTTPRedirectHandler):
    def redirect_request(self, req, fp, code, msg, headers, newurl):
        return None

class FormParser(HTMLParser):
    def __init__(self):
        super().__init__()
        self.token = None

    def handle_starttag(self, tag, attrs):
        values = dict(attrs)
        if tag == "input" and values.get("name") == "__RequestVerificationToken":
            self.token = values.get("value")

client = urllib.request.build_opener(
    urllib.request.HTTPCookieProcessor(http.cookiejar.CookieJar()),
    NoRedirect(),
)

client.addheaders = [("Accept-Language", "ru-RU,ru;q=0.9")]

def request(path, fields=None):
    data = urllib.parse.urlencode(fields).encode() if fields is not None else None
    try:
        response = client.open(BASE + path, data=data, timeout=15)
    except urllib.error.HTTPError as error:
        response = error
    with response:
        return response.status, response.read().decode("utf-8", errors="replace")

def check(condition, message):
    if not condition:
        raise AssertionError(message)
    print("PASS:", message)

def token(path):
    status, page = request(path)
    check(status == 200, f"GET {path}")
    parser = FormParser()
    parser.feed(page)
    check(bool(parser.token), f"Antiforgery token on {path}")
    return parser.token

def post(path, fields):
    fields = {**fields, "__RequestVerificationToken": token(path)}
    return request(path, fields)

def main():
    status, page = request("/Movies")
    check(status == 200 and "Interstellar" in page and "Release Date" in page, "Initial movies and display annotations")
    check(request("/")[0] == 200, "Home")
    status, page = request("/HelloWorld/Welcome?name=Roman&numTimes=3")
    check(status == 200 and page.count("Hello, Roman!") == 3, "Welcome query parameters")
    check(request("/Movies/Details/999999")[0] == 404, "Missing record is 404")
    check(request("/Movies/Create", {"Title": "No token"})[0] == 400, "Reject POST without antiforgery token")
    fields = {"Title": "Smoke Test Movie", "ReleaseDate": "2024-01-15", "Genre": "Drama", "Price": "10.50"}
    status, _ = post("/Movies/Create", {**fields, "Title": "", "Price": "-2"})
    check(status == 200, "Invalid form is redisplayed")
    check("Smoke Test Movie" not in request("/Movies")[1], "Invalid form does not insert data")
    status, _ = post("/Movies/Create", fields)
    check(status == 302, "Create redirects to list")
    status, page = request("/Movies")

    row = re.search(r"<tr>\s*<td>Smoke Test Movie</td>(.*?)</tr>", page, re.S)
    check(row is not None, "Created movie in list")
    assert row is not None
    match = re.search(r'/Movies/Details/(\d+)', row.group(1))
    check(match is not None, "Row has a details link")
    assert match is not None
    movie_id = match.group(1)
    status, page = request(f"/Movies/Details/{movie_id}")
    check(status == 200 and "Smoke Test Movie" in page, "Read by ID")
    edit = f"/Movies/Edit/{movie_id}"
    status, _ = post(edit, {**fields, "Id": "1", "Price": "12.75"})
    check(status == 404, "Mismatched route and form IDs rejected")
    status, _ = post(edit, {**fields, "Id": movie_id, "Price": "12.75"})
    check(status == 302, "Update redirects to list")
    check("12.75" in request(f"/Movies/Details/{movie_id}")[1], "Updated price")
    delete = f"/Movies/Delete/{movie_id}"
    token(delete)
    check(request(f"/Movies/Details/{movie_id}")[0] == 200, "GET Delete leaves row intact")
    status, _ = post(delete, {})
    check(status == 302, "Confirmed delete redirects")
    check(request(f"/Movies/Details/{movie_id}")[0] == 404, "Deleted record is gone")
    check(request("/Movies/Details/1")[0] == 200, "Seed record unchanged")

if __name__ == "__main__":
    main()
