export interface Tenant {
  tenantId: string;
  householdId: string;
  householdName?: string | null; // filled by the API when reading
  name: string;
  email: string;
  moveInDate: string; // ISO date string (e.g. "2026-01-15"); C# DateOnly serializes this way
}
