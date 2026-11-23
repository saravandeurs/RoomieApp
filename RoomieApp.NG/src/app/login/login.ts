import { ChangeDetectorRef, Component } from '@angular/core';
import { AuthService } from '../services/auth.service';
import { Router } from '@angular/router';
import { FormsModule } from '@angular/forms';
import { CommonModule } from '@angular/common';

// Lecture 10, slide 24
@Component({
  selector: 'app-login',
  templateUrl: './login.html',
  imports: [FormsModule, CommonModule]
})
export class Login {
  username = '';
  password = '';
  error: string | null = null;
  constructor(private auth: AuthService, private router: Router, private cdr: ChangeDetectorRef) { }

  onSubmit() {
    this.auth.login(this.username, this.password).subscribe({
      next: () => this.router.navigate(['/overview']),
      error: err => {
        this.error = 'Login failed';
        // OnPush: tell Angular to update the screen (Lecture 10, slide 40)
        this.cdr.markForCheck();
      }
    });
  }
}
