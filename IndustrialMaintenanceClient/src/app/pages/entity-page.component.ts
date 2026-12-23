import { Component, OnInit, inject } from '@angular/core';
import { ActivatedRoute } from '@angular/router';
import { firstValueFrom, forkJoin } from 'rxjs';
import { ApiService, errorMessage } from '../core/api.service';
import { Entity, EntityKind, Equipment, Technician, MaintenanceTask } from '../core/models';
import { Column, DataListComponent, DataRow, FilterOption, RowActionKind } from '../shared/data-list.component';
import { EditorMode, EditorSubmission, EntityEditorComponent } from '../shared/entity-editor.component';
import {
  equipmentColumns, technicianColumns, taskColumns, equipmentFilters, availabilityFilters, taskFilters,
  equipmentRow, technicianRow, taskRow
} from '../shared/presentation';

const configurations: Record<EntityKind, { title: string; description: string; add: string; columns: Column[]; filters: FilterOption[] }> = {
  equipment: { title: 'Оборудование', description: 'Управление парком оборудования и контроль технического состояния.', add: 'Добавить оборудование', columns: equipmentColumns, filters: equipmentFilters },
  technicians: { title: 'Специалисты', description: 'Состав команды, специализации и доступность для новых задач.', add: 'Добавить специалиста', columns: technicianColumns, filters: availabilityFilters },
  tasks: { title: 'Задачи обслуживания', description: 'Планирование работ и динамический приоритет на основе данных сервера.', add: 'Добавить задачу', columns: taskColumns, filters: taskFilters }
};

@Component({
  selector: 'app-entity-page',
  imports: [DataListComponent, EntityEditorComponent],
  templateUrl: './entity-page.component.html'
})
export class EntityPageComponent implements OnInit {
  private readonly api = inject(ApiService);
  private readonly route = inject(ActivatedRoute);

  readonly kind = this.route.snapshot.data['kind'] as EntityKind;
  readonly config = configurations[this.kind];

  equipment: Equipment[] = [];
  technicians: Technician[] = [];
  tasks: MaintenanceTask[] = [];
  rows: DataRow[] = [];
  selected: Entity | null = null;
  selectedRow: DataRow | null = null;
  editorMode: EditorMode | null = null;
  loading = false;
  loaded = false;
  busy = false;
  error = '';
  editorError = '';
  message = '';

  ngOnInit(): void {
    void this.load();
  }

  get stats(): { label: string; value: number; tone: string }[] {
    if (this.kind === 'equipment') {
      return [
        {label: 'Всего оборудования', value: this.equipment.length, tone: 'neutral'},
        {label: 'Исправно', value: this.equipment.filter(item => item.status === 'Operational').length, tone: 'good'},
        {label: 'Неисправно', value: this.equipment.filter(item => item.status === 'Faulty').length, tone: 'danger'},
        {label: 'Простой, часов', value: this.equipment.reduce((sum, item) => sum + item.downtimeHours, 0), tone: 'warning'}
      ];
    }
    if (this.kind === 'technicians') {
      return [
        {label: 'Всего специалистов', value: this.technicians.length, tone: 'neutral'},
        {label: 'Доступны', value: this.technicians.filter(item => item.isAvailable).length, tone: 'good'},
        {label: 'Недоступны', value: this.technicians.filter(item => !item.isAvailable).length, tone: 'warning'}
      ];
    }
    return [
      {label: 'Всего задач', value: this.tasks.length, tone: 'neutral'},
      {label: 'Запланировано', value: this.tasks.filter(item => item.status === 'Planned').length, tone: 'info'},
      {label: 'В работе', value: this.tasks.filter(item => item.status === 'InProgress').length, tone: 'warning'},
      {label: 'Критический приоритет', value: this.tasks.filter(item => item.priority === 'Critical').length, tone: 'danger'}
    ];
  }

  async load(): Promise<void> {
    this.loading = true;
    this.error = '';
    try {
      if (this.kind === 'equipment') {
        this.equipment = await firstValueFrom(this.api.getEquipment());
        this.rows = this.equipment.map(equipmentRow);
      } else if (this.kind === 'technicians') {
        this.technicians = await firstValueFrom(this.api.getTechnicians());
        this.rows = this.technicians.map(technicianRow);
      } else {
        const data = await firstValueFrom(forkJoin({
          equipment: this.api.getEquipment(), technicians: this.api.getTechnicians(), tasks: this.api.getTasks()
        }));
        this.equipment = data.equipment;
        this.technicians = data.technicians;
        this.tasks = data.tasks;
        this.rows = this.tasks.map(task => taskRow(task, this.equipment, this.technicians));
      }
      this.loaded = true;
    } catch (error) {
      this.error = errorMessage(error);
    } finally {
      this.loading = false;
    }
  }

  create(): void {
    this.selected = null;
    this.selectedRow = null;
    this.editorError = '';
    this.editorMode = 'create';
  }

  closeEditor(): void {
    if (this.busy) return;
    this.editorMode = null;
    this.selected = null;
    this.editorError = '';
  }

  private async getEntity(id: number): Promise<Entity> {
    if (this.kind === 'equipment') return firstValueFrom(this.api.getEquipmentById(id));
    if (this.kind === 'technicians') return firstValueFrom(this.api.getTechnicianById(id));
    return firstValueFrom(this.api.getTaskById(id));
  }

  private formatEntity(entity: Entity): DataRow {
    if (this.kind === 'equipment') return equipmentRow(entity as Equipment);
    if (this.kind === 'technicians') return technicianRow(entity as Technician);
    return taskRow(entity as MaintenanceTask, this.equipment, this.technicians);
  }

  async action(event: {id: number; kind: RowActionKind}): Promise<void> {
    if (this.busy || this.loading) return;
    this.error = '';
    this.message = '';

    if (event.kind === 'details' || event.kind === 'edit' || event.kind === 'condition') {
      this.busy = true;
      try {
        this.selected = await this.getEntity(event.id);
        this.selectedRow = this.formatEntity(this.selected);
        this.editorError = '';
        this.editorMode = event.kind;
      } catch (error) {
        this.error = errorMessage(error);
      } finally {
        this.busy = false;
      }
      return;
    }

    if (event.kind === 'delete' && !window.confirm('Удалить выбранную запись?')) return;
    if (event.kind === 'cancel' && !window.confirm('Отменить выбранную задачу?')) return;

    this.busy = true;
    try {
      if (event.kind === 'delete') {
        if (this.kind === 'equipment') await firstValueFrom(this.api.deleteEquipment(event.id));
        else if (this.kind === 'technicians') await firstValueFrom(this.api.deleteTechnician(event.id));
        else await firstValueFrom(this.api.deleteTask(event.id));
      } else if (event.kind === 'start') {
        await firstValueFrom(this.api.startTask(event.id));
      } else if (event.kind === 'complete') {
        await firstValueFrom(this.api.completeTask(event.id));
      } else if (event.kind === 'cancel') {
        await firstValueFrom(this.api.cancelTask(event.id));
      }
      this.message = 'Операция выполнена.';
      await this.load();
    } catch (error) {
      this.error = errorMessage(error);
    } finally {
      this.busy = false;
    }
  }

  async save(submission: EditorSubmission): Promise<void> {
    if (this.busy) return;
    this.busy = true;
    this.editorError = '';
    this.message = '';

    try {
      if (submission.kind === 'condition') {
        await firstValueFrom(this.api.changeCondition(submission.id, submission.request));
      } else if (submission.kind === 'equipment') {
        await firstValueFrom(submission.id === undefined
          ? this.api.createEquipment(submission.request)
          : this.api.updateEquipment(submission.id, submission.request));
      } else if (submission.kind === 'technicians') {
        await firstValueFrom(submission.id === undefined
          ? this.api.createTechnician(submission.request)
          : this.api.updateTechnician(submission.id, submission.request));
      } else {
        await firstValueFrom(submission.id === undefined
          ? this.api.createTask(submission.request)
          : this.api.updateTask(submission.id, submission.request));
      }
      this.editorMode = null;
      this.selected = null;
      this.message = 'Изменения сохранены.';
      await this.load();
    } catch (error) {
      this.editorError = errorMessage(error);
    } finally {
      this.busy = false;
    }
  }
}
