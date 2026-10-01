// Read-only view: how many chores one tenant has completed/pending/overdue
export interface TenantSummary {
  tenantId: string;
  name: string;
  completed: number;
  pending: number;
  overdue: number;
}
