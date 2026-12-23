import {
  Equipment, Technician, MaintenanceTask, ScheduleRow, EquipmentSummaryRow, TechnicianWorkloadRow,
  EquipmentStatus, MaintenanceStatus, PriorityLevel, equipmentStatusLabels, taskStatusLabels, priorityLabels
} from '../core/models';
import { Cell, Column, DataRow, RowAction, Tone } from './data-list.component';

export const equipmentColumns: Column[] = [
  { key: 'name', label: 'Оборудование' },
  { key: 'inventory', label: 'Инв. номер' },
  { key: 'location', label: 'Расположение' },
  { key: 'criticality', label: 'Критичность' },
  { key: 'status', label: 'Состояние' },
  { key: 'downtime', label: 'Простой, ч' }
];

export const technicianColumns: Column[] = [
  { key: 'name', label: 'Специалист' },
  { key: 'specialization', label: 'Специализация' },
  { key: 'capacity', label: 'Лимит задач' },
  { key: 'status', label: 'Доступность' }
];

export const taskColumns: Column[] = [
  { key: 'description', label: 'Задача' },
  { key: 'equipment', label: 'Оборудование' },
  { key: 'technician', label: 'Специалист' },
  { key: 'deadline', label: 'Срок' },
  { key: 'status', label: 'Статус' },
  { key: 'priority', label: 'Приоритет' }
];

export const scheduleColumns: Column[] = [
  ...taskColumns.slice(0, 2),
  { key: 'equipmentStatus', label: 'Состояние оборудования' },
  ...taskColumns.slice(2)
];

export const summaryColumns: Column[] = [
  { key: 'name', label: 'Оборудование' },
  { key: 'status', label: 'Состояние' },
  { key: 'total', label: 'Всего задач' },
  { key: 'active', label: 'Активные' },
  { key: 'completed', label: 'Выполненные' }
];

export const workloadColumns: Column[] = [
  { key: 'name', label: 'Специалист' },
  { key: 'specialization', label: 'Специализация' },
  { key: 'active', label: 'Активные задачи' },
  { key: 'capacity', label: 'Лимит' },
  { key: 'availability', label: 'Доступность' },
  { key: 'accept', label: 'Может принять задачу' }
];

export const equipmentFilters = Object.entries(equipmentStatusLabels).map(([value, label]) => ({value, label}));
export const taskFilters = Object.entries(taskStatusLabels).map(([value, label]) => ({value, label}));
export const availabilityFilters = [{value: 'true', label: 'Доступен'}, {value: 'false', label: 'Недоступен'}];

const detailAction: RowAction = {kind: 'details', label: 'Просмотр'};
const editAction: RowAction = {kind: 'edit', label: 'Изменить'};
const deleteAction: RowAction = {kind: 'delete', label: 'Удалить'};

function text(value: string): Cell {
  return { text: value };
}

function number(value: number, suffix = ''): Cell {
  return { text: String(value) + suffix, sort: value };
}

function badge(value: string, tone: Tone, sort?: string | number): Cell {
  return { text: value, tone, sort };
}

function equipmentStatus(status: EquipmentStatus): Cell {
  return badge(equipmentStatusLabels[status], status === 'Faulty' ? 'danger' : 'good');
}

function taskStatus(status: MaintenanceStatus): Cell {
  const tones: Record<MaintenanceStatus, Tone> = {
    Planned: 'info', InProgress: 'warning', Completed: 'good', Cancelled: 'neutral'
  };
  return badge(taskStatusLabels[status], tones[status]);
}

function priority(level: PriorityLevel, score: number): Cell {
  const tones: Record<PriorityLevel, Tone> = {
    Inactive: 'neutral', Low: 'good', Medium: 'info', High: 'warning', Critical: 'danger'
  };
  return badge(`${priorityLabels[level]} · ${score}`, tones[level], score);
}

function deadline(value: string): Cell {
  const date = new Date(value);
  return { text: date.toLocaleString('ru-RU', {day: '2-digit', month: '2-digit', year: 'numeric', hour: '2-digit', minute: '2-digit'}), sort: date.getTime() };
}

function availability(value: boolean): Cell {
  return badge(value ? 'Доступен' : 'Недоступен', value ? 'good' : 'neutral');
}

export function equipmentRow(item: Equipment): DataRow {
  return {
    id: item.id, filter: item.status,
    cells: {
      name: text(item.name), inventory: text(item.inventoryNumber), location: text(item.location),
      criticality: number(item.criticality, '/5'), status: equipmentStatus(item.status),
      downtime: number(item.downtimeHours)
    },
    actions: [detailAction, editAction, {kind: 'condition', label: 'Состояние'}, deleteAction]
  };
}

export function technicianRow(item: Technician): DataRow {
  return {
    id: item.id, filter: String(item.isAvailable),
    cells: {
      name: text(item.fullName), specialization: text(item.specialization),
      capacity: number(item.maxActiveTasks), status: availability(item.isAvailable)
    },
    actions: [detailAction, editAction, deleteAction]
  };
}

export function taskRow(item: MaintenanceTask, equipment: Equipment[], technicians: Technician[]): DataRow {
  const actions: RowAction[] = [detailAction];
  if (item.status === 'Planned') {
    actions.push(editAction, {kind: 'start', label: 'Начать'}, {kind: 'cancel', label: 'Отменить'});
  } else if (item.status === 'InProgress') {
    actions.push({kind: 'complete', label: 'Завершить'});
  }
  if (item.status !== 'InProgress') actions.push(deleteAction);

  return {
    id: item.id, filter: item.status,
    cells: {
      description: text(item.description),
      equipment: text(equipment.find(entry => entry.id === item.equipmentId)?.name ?? '#' + item.equipmentId),
      technician: text(technicians.find(entry => entry.id === item.technicianId)?.fullName ?? '#' + item.technicianId),
      deadline: deadline(item.deadlineUtc), status: taskStatus(item.status),
      priority: priority(item.priority, item.priorityScore)
    },
    actions
  };
}

export function scheduleRow(item: ScheduleRow): DataRow {
  return {
    id: item.taskId, filter: item.status,
    cells: {
      description: text(item.description), equipment: text(item.equipmentName),
      equipmentStatus: equipmentStatus(item.equipmentStatus), technician: text(item.technicianName),
      deadline: deadline(item.deadlineUtc), status: taskStatus(item.status), priority: priority(item.priority, item.priorityScore)
    }
  };
}

export function summaryRow(item: EquipmentSummaryRow): DataRow {
  return {
    id: item.equipmentId, filter: item.status,
    cells: {
      name: text(item.equipmentName), status: equipmentStatus(item.status),
      total: number(item.totalTasks), active: number(item.activeTasks), completed: number(item.completedTasks)
    }
  };
}

export function workloadRow(item: TechnicianWorkloadRow): DataRow {
  return {
    id: item.technicianId, filter: String(item.isAvailable),
    cells: {
      name: text(item.technicianName), specialization: text(item.specialization),
      active: number(item.activeTasks), capacity: number(item.maxActiveTasks),
      availability: availability(item.isAvailable), accept: badge(item.canAcceptTask ? 'Да' : 'Нет', item.canAcceptTask ? 'good' : 'neutral')
    }
  };
}
