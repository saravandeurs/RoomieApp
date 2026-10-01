export interface Tenant {
  tenantId: string;
  name: string;
  email: string;
  moveInDate: string; // ISO date string (e.g. "2026-01-15"); C# DateOnly serializes this way
}
