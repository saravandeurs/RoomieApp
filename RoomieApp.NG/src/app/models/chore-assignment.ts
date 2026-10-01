import { ScheduleStatus } from './schedule';

// Read-only view: one row in the overview, names instead of ids
export interface ChoreAssignment {
  scheduleId: string;
  tenantName: string;
  choreDescription: string;
  roomName: string;
  frequency: string;
  dueDate: string;
  status: ScheduleStatus;
}
