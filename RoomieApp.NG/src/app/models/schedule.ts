export type ScheduleStatus = 'Pending' | 'Completed' | 'Overdue';

export interface Schedule {
  scheduleId: string;
  tenantId: string | null;
  choreId: string | null;
  dueDate: string; // ISO date string
  status: ScheduleStatus;
}
