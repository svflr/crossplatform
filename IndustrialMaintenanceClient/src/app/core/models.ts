export type EquipmentStatus = 'Operational' | 'Faulty';
export type MaintenanceStatus = 'Planned' | 'InProgress' | 'Completed' | 'Cancelled';
export type PriorityLevel = 'Inactive' | 'Low' | 'Medium' | 'High' | 'Critical';
export type EntityKind = 'equipment' | 'technicians' | 'tasks';

export interface EquipmentRequest {
  inventoryNumber: string;
  name: string;
  location: string;
  criticality: number;
}

export interface Equipment extends EquipmentRequest {
  id: number;
  status: EquipmentStatus;
  downtimeHours: number;
}

export interface EquipmentConditionRequest {
  status: EquipmentStatus;
  downtimeHours: number;
}

export interface TechnicianRequest {
  fullName: string;
  specialization: string;
  maxActiveTasks: number;
  isAvailable: boolean;
}

export interface Technician extends TechnicianRequest {
  id: number;
}

export interface MaintenanceTaskRequest {
  equipmentId: number;
  technicianId: number;
  description: string;
  deadlineUtc: string;
}

export interface MaintenanceTask extends MaintenanceTaskRequest {
  id: number;
  status: MaintenanceStatus;
  priorityScore: number;
  priority: PriorityLevel;
}

export interface ScheduleRow {
  taskId: number;
  description: string;
  equipmentId: number;
  equipmentName: string;
  equipmentStatus: EquipmentStatus;
  technicianId: number;
  technicianName: string;
  deadlineUtc: string;
  status: MaintenanceStatus;
  priorityScore: number;
  priority: PriorityLevel;
}

export interface EquipmentSummaryRow {
  equipmentId: number;
  equipmentName: string;
  status: EquipmentStatus;
  totalTasks: number;
  activeTasks: number;
  completedTasks: number;
}

export interface TechnicianWorkloadRow {
  technicianId: number;
  technicianName: string;
  specialization: string;
  activeTasks: number;
  maxActiveTasks: number;
  isAvailable: boolean;
  canAcceptTask: boolean;
}

export type Entity = Equipment | Technician | MaintenanceTask;

export const equipmentStatusLabels: Record<EquipmentStatus, string> = {
  Operational: 'Исправно',
  Faulty: 'Неисправно'
};

export const taskStatusLabels: Record<MaintenanceStatus, string> = {
  Planned: 'Запланирована',
  InProgress: 'В работе',
  Completed: 'Выполнена',
  Cancelled: 'Отменена'
};

export const priorityLabels: Record<PriorityLevel, string> = {
  Inactive: 'Неактивный',
  Low: 'Низкий',
  Medium: 'Средний',
  High: 'Высокий',
  Critical: 'Критический'
};
