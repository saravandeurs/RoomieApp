import { ComponentFixture, TestBed } from '@angular/core/testing';
import { provideHttpClient } from '@angular/common/http';
import { provideHttpClientTesting } from '@angular/common/http/testing';
import { ChoreList } from './chore-list';
import { Chore } from '../models/chore';

// Unit tests for the points stepper on the Chores page.
// We do not call fixture.detectChanges(), so ngOnInit (which loads from the API) never runs:
// we only test the component's own logic.
describe('ChoreList', () => {
  let component: ChoreList;
  let fixture: ComponentFixture<ChoreList>;
  let chore: Chore;

  beforeEach(async () => {
    await TestBed.configureTestingModule({
      imports: [ChoreList],
      providers: [provideHttpClient(), provideHttpClientTesting()]
    }).compileComponents();

    fixture = TestBed.createComponent(ChoreList);
    component = fixture.componentInstance;

    // Arrange: one chore with 2 points
    chore = { choreId: 'C001', description: 'Wash dishes', roomName: 'Kitchen', frequency: 'Daily', points: 2, householdId: 'H001' };
    component.chores = [chore];
  });

  it('should create', () => {
    expect(component).toBeTruthy();
  });

  it('changePoints() changes the points on screen but marks the chore as unsaved', () => {
    component.changePoints(chore, 1);

    expect(component.pointsOf(chore)).toBe(3);
    expect(chore.points).toBe(2);              // the saved value is unchanged
    expect(component.isChanged(chore)).toBe(true);
    expect(component.changedCount).toBe(1);
  });

  it('changing back to the saved value is no longer a change', () => {
    component.changePoints(chore, 1);
    component.changePoints(chore, -1);

    expect(component.isChanged(chore)).toBe(false);
    expect(component.changedCount).toBe(0);
  });

  it('points can never go below 1', () => {
    chore.points = 1;

    component.changePoints(chore, -1);

    expect(component.pointsOf(chore)).toBe(1);
  });

  it('points can never go above 5', () => {
    chore.points = 5;

    component.changePoints(chore, 1);

    expect(component.pointsOf(chore)).toBe(5);
  });
});
