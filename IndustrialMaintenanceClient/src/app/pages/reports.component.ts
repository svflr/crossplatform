import { Component, OnInit, inject } from '@angular/core';
import { firstValueFrom, forkJoin } from 'rxjs';
import { ApiService, errorMessage } from '../core/api.service';
import { ScheduleRow, EquipmentSummaryRow, TechnicianWorkloadRow } from '../core/models';
import { DataListComponent, Column, DataRow, FilterOption } from '../shared/data-list.component';
import {
  scheduleColumns, summaryColumns, workloadColumns, taskFilters, equipmentFilters, availabilityFilters,
  scheduleRow, summaryRow, workloadRow
} from '../shared/presentation';

type ReportKind = 'schedule' | 'critical' | 'summary' | 'workload';

@Component({
  selector: 'app-reports',
  imports: [DataListComponent],
  templateUrl: './reports.component.html'
})
export class ReportsComponent implements OnInit {
  private readonly api = inject(ApiService);

  readonly tabs: { key: ReportKind; label: string }[] = [
    {key: 'schedule', label: 'План обслуживания'},
    {key: 'critical', label: 'Критические задачи'},
    {key: 'summary', label: 'Сводка оборудования'},
    {key: 'workload', label: 'Загрузка специалистов'}
  ];

  selected: ReportKind = 'schedule';
  schedule: ScheduleRow[] = [];
  critical: ScheduleRow[] = [];
  summary: EquipmentSummaryRow[] = [];
  workload: TechnicianWorkloadRow[] = [];
  rows: DataRow[] = [];
  loading = false;
  loaded = false;
  error = '';

  ngOnInit(): void {
    void this.load();
  }

  get columns(): Column[] {
    if (this.selected === 'summary') return summaryColumns;
    if (this.selected === 'workload') return workloadColumns;
    return scheduleColumns;
  }

  get filters(): FilterOption[] {
    if (this.selected === 'summary') return equipmentFilters;
    if (this.selected === 'workload') return availabilityFilters;
    return taskFilters;
  }

  get stats(): { label: string; value: number; tone: string }[] {
    return [
      {label: 'В плане обслуживания', value: this.schedule.length, tone: 'info'},
      {label: 'Критические задачи', value: this.critical.length, tone: 'danger'},
      {label: 'Единиц оборудования', value: this.summary.length, tone: 'neutral'},
      {label: 'Могут принять задачу', value: this.workload.filter(item => item.canAcceptTask).length, tone: 'good'}
    ];
  }

  select(kind: ReportKind): void {
    this.selected = kind;
    this.updateRows();
  }

  async load(): Promise<void> {
    this.loading = true;
    this.error = '';
    try {
      const result = await firstValueFrom(forkJoin({
        schedule: this.api.getSchedule(),
        critical: this.api.getCriticalTasks(),
        summary: this.api.getEquipmentSummary(),
        workload: this.api.getTechnicianWorkload()
      }));
      this.schedule = result.schedule;
      this.critical = result.critical;
      this.summary = result.summary;
      this.workload = result.workload;
      this.updateRows();
      this.loaded = true;
    } catch (error) {
      this.error = errorMessage(error);
    } finally {
      this.loading = false;
    }
  }

  private updateRows(): void {
    switch (this.selected) {
      case 'schedule': this.rows = this.schedule.map(scheduleRow); break;
      case 'critical': this.rows = this.critical.map(scheduleRow); break;
      case 'summary': this.rows = this.summary.map(summaryRow); break;
      case 'workload': this.rows = this.workload.map(workloadRow); break;
    }
  }
}
