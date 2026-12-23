import { AfterViewInit, Component, ElementRef, EventEmitter, Input, OnInit, Output, ViewChild, inject } from '@angular/core';
import { AbstractControl, NonNullableFormBuilder, ReactiveFormsModule, ValidatorFn, Validators } from '@angular/forms';
import {
  Entity, EntityKind, Equipment, EquipmentConditionRequest, EquipmentRequest, EquipmentStatus,
  MaintenanceTask, MaintenanceTaskRequest, Technician, TechnicianRequest
} from '../core/models';
import { Column, DataRow } from './data-list.component';

export type EditorMode = 'create' | 'edit' | 'condition' | 'details';

export type EditorSubmission =
  | { kind: 'equipment'; id?: number; request: EquipmentRequest }
  | { kind: 'technicians'; id?: number; request: TechnicianRequest }
  | { kind: 'tasks'; id?: number; request: MaintenanceTaskRequest }
  | { kind: 'condition'; id: number; request: EquipmentConditionRequest };

const integer: ValidatorFn = control => Number.isInteger(control.value) ? null : { integer: true };
const requiredText = (limit: number) => [Validators.required, Validators.pattern(/\S/), Validators.maxLength(limit)];
const boundedInteger = (min: number, max: number) => [Validators.required, integer, Validators.min(min), Validators.max(max)];

function localDate(utc: string): string {
  const date = new Date(utc);
  const local = new Date(date.getTime() - date.getTimezoneOffset() * 60000);
  return local.toISOString().slice(0, 16);
}

@Component({
  selector: 'app-entity-editor',
  imports: [ReactiveFormsModule],
  templateUrl: './entity-editor.component.html'
})
export class EntityEditorComponent implements OnInit, AfterViewInit {
  @Input({ required: true }) kind!: EntityKind;
  @Input({ required: true }) mode!: EditorMode;
  @Input() item: Entity | null = null;
  @Input() equipment: Equipment[] = [];
  @Input() technicians: Technician[] = [];
  @Input() detailRow: DataRow | null = null;
  @Input() columns: Column[] = [];
  @Input() busy = false;
  @Input() error = '';
  @Output() submitted = new EventEmitter<EditorSubmission>();
  @Output() dismissed = new EventEmitter<void>();
  @ViewChild('dialog') dialog!: ElementRef<HTMLDialogElement>;

  private readonly fb = inject(NonNullableFormBuilder);
  localError = '';

  readonly equipmentForm = this.fb.group({
    inventoryNumber: ['', requiredText(40)],
    name: ['', requiredText(120)],
    location: ['', requiredText(120)],
    criticality: [3, boundedInteger(1, 5)]
  });

  readonly technicianForm = this.fb.group({
    fullName: ['', requiredText(120)],
    specialization: ['', requiredText(120)],
    maxActiveTasks: [3, boundedInteger(1, 20)],
    isAvailable: [true]
  });

  readonly taskForm = this.fb.group({
    equipmentId: [0, boundedInteger(1, 2147483647)],
    technicianId: [0, boundedInteger(1, 2147483647)],
    description: ['', requiredText(500)],
    deadlineUtc: [localDate(new Date(Date.now() + 86400000).toISOString()), Validators.required]
  });

  readonly conditionForm = this.fb.group({
    status: this.fb.control<EquipmentStatus>('Operational', Validators.required),
    downtimeHours: [0, boundedInteger(0, 2147483647)]
  });

  get title(): string {
    if (this.mode === 'details') return 'Подробная информация';
    if (this.mode === 'condition') return 'Изменить состояние';
    const names: Record<EntityKind, string> = {
      equipment: 'оборудование', technicians: 'специалиста', tasks: 'задачу'
    };
    return (this.mode === 'create' ? 'Добавить ' : 'Изменить ') + names[this.kind];
  }

  ngOnInit(): void {
    if (this.kind === 'equipment' && this.item) {
      const item = this.item as Equipment;
      this.equipmentForm.setValue({
        inventoryNumber: item.inventoryNumber, name: item.name, location: item.location, criticality: item.criticality
      });
      this.conditionForm.setValue({status: item.status, downtimeHours: item.downtimeHours});
    } else if (this.kind === 'technicians' && this.item) {
      const item = this.item as Technician;
      this.technicianForm.setValue({
        fullName: item.fullName, specialization: item.specialization,
        maxActiveTasks: item.maxActiveTasks, isAvailable: item.isAvailable
      });
    } else if (this.kind === 'tasks' && this.item) {
      const item = this.item as MaintenanceTask;
      this.taskForm.setValue({
        equipmentId: item.equipmentId, technicianId: item.technicianId,
        description: item.description, deadlineUtc: localDate(item.deadlineUtc)
      });
    }
  }

  ngAfterViewInit(): void {
    this.dialog.nativeElement.showModal();
  }

  invalid(control: AbstractControl): boolean {
    return control.touched && control.invalid;
  }

  conditionChanged(): void {
    if (this.conditionForm.controls.status.value === 'Operational') {
      this.conditionForm.controls.downtimeHours.setValue(0);
    }
  }

  dismiss(event?: Event): void {
    event?.preventDefault();
    if (!this.busy) this.dismissed.emit();
  }

  submit(): void {
    this.localError = '';
    if (this.busy || this.mode === 'details') return;

    const id = this.item?.id;

    if (this.mode === 'condition') {
      this.conditionForm.markAllAsTouched();
      if (this.conditionForm.invalid || id === undefined) return;
      const request = this.conditionForm.getRawValue();
      if (request.status === 'Operational' && request.downtimeHours !== 0) {
        this.localError = 'У исправного оборудования простой должен быть равен нулю.';
        return;
      }
      this.submitted.emit({kind: 'condition', id, request});
      return;
    }

    if (this.kind === 'equipment') {
      this.equipmentForm.markAllAsTouched();
      if (this.equipmentForm.invalid) return;
      const value = this.equipmentForm.getRawValue();
      this.submitted.emit({kind: 'equipment', id, request: {
        ...value, inventoryNumber: value.inventoryNumber.trim(), name: value.name.trim(), location: value.location.trim()
      }});
    } else if (this.kind === 'technicians') {
      this.technicianForm.markAllAsTouched();
      if (this.technicianForm.invalid) return;
      const value = this.technicianForm.getRawValue();
      this.submitted.emit({kind: 'technicians', id, request: {
        ...value, fullName: value.fullName.trim(), specialization: value.specialization.trim()
      }});
    } else {
      this.taskForm.markAllAsTouched();
      if (this.taskForm.invalid) return;
      const value = this.taskForm.getRawValue();
      const date = new Date(value.deadlineUtc);
      if (Number.isNaN(date.getTime())) {
        this.localError = 'Укажите корректные дату и время.';
        return;
      }
      this.submitted.emit({kind: 'tasks', id, request: {
        ...value, description: value.description.trim(), deadlineUtc: date.toISOString()
      }});
    }
  }
}
