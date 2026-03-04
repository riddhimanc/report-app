// src/app/app.routes.ts
import { Routes } from '@angular/router';
import { LoginComponent } from './auth/login/login.component';
import { DashboardLayoutComponent } from './layouts/dashboard-layout/dashboard-layout.component';
import { ReportViewerComponent } from './report-viewer/report-viewer.component';
import { authGuard } from './auth/auth-guard'; 

export const routes: Routes = [
  // 1. Landing Page (Login)
  { path: 'login', component: LoginComponent },

  // 2. Protected Dashboard
  {
    path: '',
    component: DashboardLayoutComponent,
    canActivate: [authGuard], // This prevents bypassing the login screen
    children: [
      { path: 'reports/:id', component: ReportViewerComponent },
      { path: '', redirectTo: 'reports/sales_summary', pathMatch: 'full' }
    ]
  },

  // 3. Fallback
  { path: '**', redirectTo: 'login' }
];