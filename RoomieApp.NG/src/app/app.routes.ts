import { Routes } from '@angular/router';
import { TenantList } from './tenant-list/tenant-list';
import { ChoreList } from './chore-list/chore-list';
import { ScheduleList } from './schedule-list/schedule-list';
import { Overview } from './overview/overview';
import { AuthGuard } from './guards/auth.guard';
import { Login } from './login/login';

export const routes: Routes = [
  { path: 'login', component: Login },
  { path: 'overview', component: Overview, canActivate: [AuthGuard] },
  { path: 'tenants', component: TenantList, canActivate: [AuthGuard] },
  { path: 'chores', component: ChoreList, canActivate: [AuthGuard] },
  { path: 'schedule', component: ScheduleList, canActivate: [AuthGuard] },
  { path: '', redirectTo: '/overview', pathMatch: 'full' }
];
