import { Component, inject, NgZone, OnInit } from '@angular/core';
import { ChoreCard } from '../chore-card/chore-card';
import { Chore } from '../models/chore';
import { ChoreService } from '../services/chore';

@Component({
  selector: 'app-chore-list',
  imports: [ChoreCard],
  templateUrl: './chore-list.html',
  styleUrl: './chore-list.css'
})
export class ChoreList implements OnInit {
  private choreService = inject(ChoreService);
  private ngZone = inject(NgZone);

  chores: Chore[] = [];
  loading = true;
  error: string | null = null;

  ngOnInit(): void {
    this.choreService.getChores().subscribe({
      next: (chores) => {
        this.ngZone.run(() => {
          this.chores = chores;
          this.loading = false;
        });
      },
      error: (err) => {
        this.ngZone.run(() => {
          this.error = 'Could not load chores. Is the API running at http://localhost:5100?';
          this.loading = false;
        });
        console.error(err);
      }
    });
  }
}
