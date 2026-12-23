import { Routes } from '@angular/router';
import { authGuard } from './core/auth.service';
import { LoginComponent } from './pages/login.component';
import { EntityPageComponent } from './pages/entity-page.component';
import { ReportsComponent } from './pages/reports.component';

export const routes: Routes = [
  { path: 'login', component: LoginComponent, title: 'Вход — ТОиР' },
  { path: 'equipment', component: EntityPageComponent, data: {kind: 'equipment'}, canActivate: [authGuard], title: 'Оборудование — ТОиР' },
  { path: 'tasks', component: EntityPageComponent, data: {kind: 'tasks'}, canActivate: [authGuard], title: 'Задачи — ТОиР' },
  { path: 'technicians', component: EntityPageComponent, data: {kind: 'technicians'}, canActivate: [authGuard], title: 'Специалисты — ТОиР' },
  { path: 'reports', component: ReportsComponent, canActivate: [authGuard], title: 'Отчёты — ТОиР' },
  { path: '', redirectTo: 'equipment', pathMatch: 'full' },
  { path: '**', redirectTo: 'equipment' }
];
