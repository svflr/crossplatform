import { Component, Input, Output, EventEmitter, OnChanges } from '@angular/core';
import { FormsModule } from '@angular/forms';

export type Tone = 'neutral' | 'good' | 'warning' | 'danger' | 'info';
export type RowActionKind = 'details' | 'edit' | 'condition' | 'delete' | 'start' | 'complete' | 'cancel';

export interface Cell {
  text: string;
  sort?: string | number;
  tone?: Tone;
}

export interface Column {
  key: string;
  label: string;
}

export interface RowAction {
  kind: RowActionKind;
  label: string;
}

export interface DataRow {
  id: number;
  cells: Record<string, Cell>;
  filter: string;
  actions?: RowAction[];
}

export interface FilterOption {
  value: string;
  label: string;
}

@Component({
  selector: 'app-data-list',
  imports: [FormsModule],
  templateUrl: './data-list.component.html'
})
export class DataListComponent implements OnChanges {
  @Input({ required: true }) columns: Column[] = [];
  @Input({ required: true }) rows: DataRow[] = [];
  @Input() filters: FilterOption[] = [];
  @Input() filterLabel = 'Статус';
  @Input() initialSort = '';
  @Input() initialDescending = false;
  @Output() rowAction = new EventEmitter<{ id: number; kind: RowActionKind }>();

  search = '';
  filter = '';
  sortKey = '';
  descending = false;
  mode: 'table' | 'cards' = 'table';

  ngOnChanges(): void {
    if (!this.columns.some(column => column.key === this.sortKey)) {
      this.sortKey = this.columns.some(column => column.key === this.initialSort)
        ? this.initialSort : this.columns[0]?.key ?? '';
      this.descending = this.initialDescending;
    }

    if (!this.filters.some(option => option.value === this.filter)) {
      this.filter = '';
    }
  }

  get visibleRows(): DataRow[] {
    const query = this.search.trim().toLocaleLowerCase('ru-RU');
    const filtered = this.rows.filter(row =>
      (!this.filter || row.filter === this.filter) &&
      (!query || Object.values(row.cells).some(cell => cell.text.toLocaleLowerCase('ru-RU').includes(query)))
    );

    return filtered.sort((left, right) => {
      const first = left.cells[this.sortKey];
      const second = right.cells[this.sortKey];
      const a = first?.sort ?? first?.text ?? '';
      const b = second?.sort ?? second?.text ?? '';
      const result = typeof a === 'number' && typeof b === 'number'
        ? a - b
        : String(a).localeCompare(String(b), 'ru-RU', { numeric: true });
      return this.descending ? -result : result;
    });
  }

  get hasActions(): boolean {
    return this.rows.some(row => !!row.actions?.length);
  }

  sortBy(key: string): void {
    if (this.sortKey === key) {
      this.descending = !this.descending;
    } else {
      this.sortKey = key;
      this.descending = false;
    }
  }

  reset(): void {
    this.search = '';
    this.filter = '';
    this.sortKey = this.columns.some(column => column.key === this.initialSort)
      ? this.initialSort : this.columns[0]?.key ?? '';
    this.descending = this.initialDescending;
  }
}
