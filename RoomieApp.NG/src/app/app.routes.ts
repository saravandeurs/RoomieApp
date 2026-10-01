import { Routes } from '@angular/router';
import { TenantList } from './tenant-list/tenant-list';
import { ChoreList } from './chore-list/chore-list';
import { ScheduleList } from './schedule-list/schedule-list';
import { Overview } from './overview/overview';

export const routes: Routes = [
  { path: '', redirectTo: 'overview', pathMatch: 'full' },
  { path: 'overview', component: Overview },
  { path: 'tenants', component: TenantList },
  { path: 'chores', component: ChoreList },
  { path: 'schedule', component: ScheduleList }
];
