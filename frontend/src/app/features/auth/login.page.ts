import { Component, signal } from '@angular/core';
import { CommonModule } from '@angular/common';
import { FormBuilder, ReactiveFormsModule, Validators } from '@angular/forms';
import { Router } from '@angular/router';
import { AuthService } from '../../core/services/auth.service';

@Component({
  selector: 'app-login-page',
  standalone: true,
  imports: [CommonModule, ReactiveFormsModule],
  template: `
    <section class="card">
      <h1>Staff Login</h1>
      <p>Default seed user: admin / Admin123!</p>

      <form [formGroup]="form" (ngSubmit)="submit()">
        <label>
          Username
          <input type="text" formControlName="username" />
        </label>

        <label>
          Password
          <input type="password" formControlName="password" />
        </label>

        <button type="submit" [disabled]="form.invalid || loading()">Sign in</button>
      </form>

      <p class="error" *ngIf="error()">{{ error() }}</p>
    </section>
  `,
  styles: [
    `
      .card {
        max-width: 420px;
        margin: 6rem auto;
        padding: 1.5rem;
        border-radius: 12px;
        background: #ffffff;
        box-shadow: 0 16px 40px rgba(0, 0, 0, 0.08);
      }
      form {
        display: grid;
        gap: 1rem;
      }
      label {
        display: grid;
        gap: 0.4rem;
        font-weight: 600;
      }
      input {
        border: 1px solid #cbd5e1;
        border-radius: 8px;
        padding: 0.6rem 0.7rem;
      }
      button {
        background: #0f766e;
        color: #fff;
        border: 0;
        border-radius: 8px;
        padding: 0.7rem;
        font-weight: 700;
        cursor: pointer;
      }
      button:disabled {
        opacity: 0.6;
        cursor: not-allowed;
      }
      .error {
        color: #b91c1c;
      }
    `
  ]
})
export class LoginPage {
  protected readonly loading = signal(false);
  protected readonly error = signal('');
  protected readonly form;

  constructor(
    private readonly formBuilder: FormBuilder,
    private readonly authService: AuthService,
    private readonly router: Router
  ) {
    this.form = this.formBuilder.nonNullable.group({
      username: ['', [Validators.required]],
      password: ['', [Validators.required]]
    });
  }

  submit(): void {
    if (this.form.invalid) {
      return;
    }

    const { username, password } = this.form.getRawValue();

    this.loading.set(true);
    this.error.set('');

    this.authService.loginStaff(username, password).subscribe({
      next: () => {
        this.loading.set(false);
        void this.router.navigate(['/dashboard']);
      },
      error: () => {
        this.loading.set(false);
        this.error.set('Login failed. Check your credentials.');
      }
    });
  }
}
