import { ComponentFixture, TestBed } from '@angular/core/testing';
import { provideHttpClient } from '@angular/common/http';
import { provideHttpClientTesting } from '@angular/common/http/testing';
import { ScheduleList } from './schedule-list';
import { Chore } from '../models/chore';
import { Tenant } from '../models/tenant';

// Unit tests for "Generate next month": the fair-points generator.
// The generator uses randomness, so we test the RULES it must always follow,
// not one exact plan.
describe('ScheduleList generator', () => {
  let component: ScheduleList;
  let fixture: ComponentFixture<ScheduleList>;

  const tenants: Tenant[] = ['T001', 'T002', 'T003', 'T004', 'T005'].map(id =>
    ({ tenantId: id, householdId: 'H001', name: id, email: `${id}@email.com`, moveInDate: '2024-01-01' }));

  const chores: Chore[] = [
    { choreId: 'C001', description: 'Wash dishes',        roomName: 'Kitchen',     frequency: 'Daily',   points: 2, householdId: 'H001' },
    { choreId: 'C002', description: 'Take out trash',     roomName: 'Kitchen',     frequency: 'Weekly',  points: 1, householdId: 'H001' },
    { choreId: 'C003', description: 'Vacuum living room', roomName: 'Living Room', frequency: 'Weekly',  points: 2, householdId: 'H001' },
    { choreId: 'C004', description: 'Clean bathroom',     roomName: 'Bathroom',    frequency: 'Weekly',  points: 4, householdId: 'H001' },
    { choreId: 'C005', description: 'Mop floors',         roomName: 'Hallway',     frequency: 'Monthly', points: 3, householdId: 'H001' },
    { choreId: 'C006', description: 'Deep clean fridge',  roomName: 'Kitchen',     frequency: 'Yearly',  points: 5, householdId: 'H001' }
  ];

  beforeEach(async () => {
    await TestBed.configureTestingModule({
      imports: [ScheduleList],
      providers: [provideHttpClient(), provideHttpClientTesting()]
    }).compileComponents();

    fixture = TestBed.createComponent(ScheduleList);
    component = fixture.componentInstance;
    component.tenants = tenants;
    component.chores = chores;
  });

  const countOf = (choreId: string) => component.preview.filter(p => p.choreId === choreId).length;

  it('plans weekly and daily chores every week (4 times)', () => {
    component.generate();

    expect(countOf('C001')).toBe(4);   // daily
    expect(countOf('C002')).toBe(4);   // weekly
    expect(countOf('C004')).toBe(4);   // weekly
  });

  it('plans monthly chores once and yearly chores not at all', () => {
    component.generate();

    expect(countOf('C005')).toBe(1);   // monthly
    expect(countOf('C006')).toBe(0);   // yearly
  });

  it('shares the points fairly: nobody gets more than the biggest chore extra', () => {
    // Run it many times, because the generator is random
    for (let run = 0; run < 50; run++) {
      component.generate();

      const totals = component.previewByTenant.map(p => p.total);
      const difference = Math.max(...totals) - Math.min(...totals);
      expect(difference).toBeLessThanOrEqual(4);   // 4 = the biggest planned chore (Clean bathroom)
    }
  });

  it('never gives a roommate a chore from another household', () => {
    // Arrange: one more household with its own roommate and chore
    component.tenants = [...tenants, { tenantId: 'T006', householdId: 'H002', name: 'T006', email: 'T006@email.com', moveInDate: '2024-01-01' }];
    component.chores = [...chores, { choreId: 'C007', description: 'Water plants', roomName: 'Living Room', frequency: 'Weekly', points: 1, householdId: 'H002' }];

    component.generate();

    // Every planned chore belongs to the same household as the roommate who gets it
    for (const task of component.preview) {
      const tenant = component.tenants.find(t => t.tenantId === task.tenantId)!;
      const chore = component.chores.find(c => c.choreId === task.choreId)!;
      expect(chore.householdId).toBe(tenant.householdId);
    }
  });

  it('shows an error when there are no roommates', () => {
    component.tenants = [];

    component.generate();

    expect(component.preview.length).toBe(0);
    expect(component.generatorError).toBe('You need at least one roommate and one chore.');
  });
});
