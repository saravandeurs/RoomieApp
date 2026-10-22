export type ChoreFrequency = 'Daily' | 'Weekly' | 'Monthly' | 'Yearly';

export interface Chore {
  choreId: string;
  description: string;
  roomName: string;
  frequency: ChoreFrequency;
  points: number;
}