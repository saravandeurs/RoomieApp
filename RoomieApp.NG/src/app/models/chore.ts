export type ChoreFrequency = 'Daily' | 'Weekly' | 'Monthly' | 'Yearly';

export interface Chore {
  choreId: string;
  description: string;
  roomName: string;
  frequency: ChoreFrequency;
  points: number;
  householdId: string;
  householdName?: string | null; // filled by the API when reading
}