import { Component, computed } from '@angular/core';
import { CommonModule } from '@angular/common';
import { AuthService } from '../../core/services/auth.service';

@Component({
  selector: 'app-dashboard-page',
  standalone: true,
  imports: [CommonModule],
  template: `
    <section class="layout">
      <h1>Operations Dashboard</h1>
      <p>Signed in as: <strong>{{ authService.session()?.subjectName }}</strong></p>
      <p>Role: <strong>{{ authService.role() }}</strong></p>
      <p>Subject type: <strong>{{ authService.session()?.subjectType }}</strong></p>
      <p class="hint">This is Sprint A baseline. Next modules: reservations, kitchen queue, and inventory.</p>

      <div class="chips">
        <span class="chip" *ngIf="isAdmin()">Admin: user management access enabled.</span>
        <span class="chip" *ngIf="!isAdmin()">Non-admin view. Restricted modules will be blocked by role guard.</span>
      </div>
    </section>
  `,
  styles: [
    `
      .layout {
        max-width: 920px;
        margin: 2rem auto;
        background: #ffffff;
        border-radius: 12px;
        padding: 1.5rem;
        box-shadow: 0 16px 40px rgba(0, 0, 0, 0.08);
      }
      .hint {
        color: #475569;
      }
      .chips {
        margin-top: 1rem;
      }
      .chip {
        display: inline-block;
        background: #e2e8f0;
        border-radius: 999px;
        padding: 0.45rem 0.8rem;
        font-weight: 600;
      }
    `
  ]
})
export class DashboardPage {
  protected readonly isAdmin = computed(() => this.authService.role() === 'Admin');

  constructor(protected readonly authService: AuthService) {}
}
