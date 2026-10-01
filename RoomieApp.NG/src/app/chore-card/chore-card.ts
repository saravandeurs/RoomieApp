import { Component, Input } from '@angular/core';
import { Chore } from '../models/chore';

@Component({
  selector: 'app-chore-card',
  imports: [],
  templateUrl: './chore-card.html',
  styleUrl: './chore-card.css'
})
export class ChoreCard {
  @Input() chore!: Chore;
}
