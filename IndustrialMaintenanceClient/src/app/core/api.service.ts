import { Injectable, inject } from '@angular/core';
import { HttpClient, HttpErrorResponse } from '@angular/common/http';
import {
  Equipment, EquipmentRequest, EquipmentConditionRequest,
  Technician, TechnicianRequest, MaintenanceTask, MaintenanceTaskRequest,
  ScheduleRow, EquipmentSummaryRow, TechnicianWorkloadRow
} from './models';

@Injectable({ providedIn: 'root' })
export class ApiService {
  private readonly http = inject(HttpClient);
  private readonly base = '/api';

  getEquipment() {
    return this.http.get<Equipment[]>(`${this.base}/equipment`);
  }

  getEquipmentById(id: number) {
    return this.http.get<Equipment>(`${this.base}/equipment/${id}`);
  }

  createEquipment(request: EquipmentRequest) {
    return this.http.post<Equipment>(`${this.base}/equipment`, request);
  }

  updateEquipment(id: number, request: EquipmentRequest) {
    return this.http.put<Equipment>(`${this.base}/equipment/${id}`, request);
  }

  changeCondition(id: number, request: EquipmentConditionRequest) {
    return this.http.put<Equipment>(`${this.base}/equipment/${id}/condition`, request);
  }

  deleteEquipment(id: number) {
    return this.http.delete<void>(`${this.base}/equipment/${id}`);
  }

  getTechnicians() {
    return this.http.get<Technician[]>(`${this.base}/technicians`);
  }

  getTechnicianById(id: number) {
    return this.http.get<Technician>(`${this.base}/technicians/${id}`);
  }

  createTechnician(request: TechnicianRequest) {
    return this.http.post<Technician>(`${this.base}/technicians`, request);
  }

  updateTechnician(id: number, request: TechnicianRequest) {
    return this.http.put<Technician>(`${this.base}/technicians/${id}`, request);
  }

  deleteTechnician(id: number) {
    return this.http.delete<void>(`${this.base}/technicians/${id}`);
  }

  getTasks() {
    return this.http.get<MaintenanceTask[]>(`${this.base}/tasks`);
  }

  getTaskById(id: number) {
    return this.http.get<MaintenanceTask>(`${this.base}/tasks/${id}`);
  }

  createTask(request: MaintenanceTaskRequest) {
    return this.http.post<MaintenanceTask>(`${this.base}/tasks`, request);
  }

  updateTask(id: number, request: MaintenanceTaskRequest) {
    return this.http.put<MaintenanceTask>(`${this.base}/tasks/${id}`, request);
  }

  startTask(id: number) {
    return this.http.post<MaintenanceTask>(`${this.base}/tasks/${id}/start`, null);
  }

  completeTask(id: number) {
    return this.http.post<MaintenanceTask>(`${this.base}/tasks/${id}/complete`, null);
  }

  cancelTask(id: number) {
    return this.http.post<MaintenanceTask>(`${this.base}/tasks/${id}/cancel`, null);
  }

  deleteTask(id: number) {
    return this.http.delete<void>(`${this.base}/tasks/${id}`);
  }

  getSchedule() {
    return this.http.get<ScheduleRow[]>(`${this.base}/reports/schedule`);
  }

  getCriticalTasks() {
    return this.http.get<ScheduleRow[]>(`${this.base}/reports/critical`);
  }

  getEquipmentSummary() {
    return this.http.get<EquipmentSummaryRow[]>(`${this.base}/reports/equipment-summary`);
  }

  getTechnicianWorkload() {
    return this.http.get<TechnicianWorkloadRow[]>(`${this.base}/reports/technician-workload`);
  }
}

export function errorMessage(error: unknown): string {
  if (!(error instanceof HttpErrorResponse)) {
    return 'Не удалось выполнить операцию. Попробуйте ещё раз.';
  }

  if (error.status === 0 || error.status === 502 || error.status === 504) {
    return 'Не удалось связаться с API. Проверьте запуск сервера на порту 5080.';
  }

  const body: unknown = error.error;
  if (body && typeof body === 'object') {
    const problem = body as { detail?: string; title?: string; errors?: Record<string, string[]> };
    const messages = problem.errors ? Object.values(problem.errors).flat() : [];
    return problem.detail || messages.join(' ') || problem.title || `Ошибка HTTP ${error.status}`;
  }

  return `Ошибка HTTP ${error.status}. Проверьте доступность серверной части.`;
}
