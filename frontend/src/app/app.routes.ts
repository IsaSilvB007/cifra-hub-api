import { Routes } from '@angular/router';
import { authGuard } from './core/guards/auth.guard';
import { guestGuard } from './core/guards/guest.guard';
import { LayoutComponent } from './shared/components/layout/layout.component';
import { LoginComponent } from './features/auth/login/login.component';
import { RegisterComponent } from './features/auth/register/register.component';
import { DashboardPlaceholderComponent } from './features/dashboard/dashboard-placeholder.component';
import { CategoriasComponent } from './features/categorias/categorias.component';
import { FamiliaComponent } from './features/familia/familia.component';

export const routes: Routes = [
  {
    path: 'login',
    component: LoginComponent,
    canActivate: [guestGuard],
  },
  {
    path: 'registrar',
    component: RegisterComponent,
    canActivate: [guestGuard],
  },
  {
    path: '',
    component: LayoutComponent,
    canActivate: [authGuard],
    children: [
      { path: '', redirectTo: 'dashboard', pathMatch: 'full' },
      { path: 'dashboard', component: DashboardPlaceholderComponent },
      { path: 'despesas', component: DashboardPlaceholderComponent },
      { path: 'categorias', component: CategoriasComponent },
      { path: 'familia', component: FamiliaComponent },
    ],
  },
  { path: '**', redirectTo: 'dashboard' },
];
