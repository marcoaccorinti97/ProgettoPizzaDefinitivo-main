import { Component, OnInit, signal } from '@angular/core';
import { CommonModule } from '@angular/common';
import { FormsModule } from '@angular/forms';
import { ReportingService } from '../../core/services/reporting.service';
import { DailyKpiResponse } from '../../core/models/reporting.models';

@Component({
  selector: 'app-reporting-page',
  standalone: true,
  imports: [CommonModule, FormsModule],
  template: `
    <section class="layout">
      <h1>Daily Reporting</h1>

      <div class="filters">
        <label>
          Report date
          <input type="date" [(ngModel)]="selectedDate" (change)="load()" />
        </label>
      </div>

      <div class="grid" *ngIf="kpis(); else emptyState">
        <article class="card">
          <h2>Reservations Total</h2>
          <p>{{ kpis()!.reservationsTotal }}</p>
        </article>
        <article class="card ok">
          <h2>Reservations Confirmed</h2>
          <p>{{ kpis()!.reservationsConfirmed }}</p>
        </article>
        <article class="card warn">
          <h2>Reservations Cancelled</h2>
          <p>{{ kpis()!.reservationsCancelled }}</p>
        </article>
        <article class="card">
          <h2>Kitchen Tickets Completed</h2>
          <p>{{ kpis()!.kitchenTicketsCompleted }}</p>
        </article>
        <article class="card">
          <h2>Menu Available / Total</h2>
          <p>{{ kpis()!.menuItemsAvailable }} / {{ kpis()!.menuItemsTotal }}</p>
        </article>
        <article class="card" [class.warn]="kpis()!.stockItemsLowStock > 0">
          <h2>Low Stock Items</h2>
          <p>{{ kpis()!.stockItemsLowStock }}</p>
        </article>
      </div>

      <ng-template #emptyState>
        <p>No report data available.</p>
      </ng-template>
    </section>
  `,
  styles: [
    `
      .layout {
        max-width: 980px;
        margin: 2rem auto;
        background: #fff;
        border-radius: 12px;
        padding: 1.5rem;
        box-shadow: 0 12px 30px rgba(0, 0, 0, 0.08);
      }
      .filters {
        margin-bottom: 1rem;
      }
      .grid {
        display: grid;
        gap: 1rem;
        grid-template-columns: repeat(auto-fit, minmax(220px, 1fr));
      }
      .card {
        border: 1px solid #e2e8f0;
        border-radius: 10px;
        padding: 0.9rem;
      }
      .card p {
        font-size: 1.5rem;
        font-weight: 700;
      }
      .ok {
        border-color: #22c55e;
      }
      .warn {
        border-color: #f59e0b;
      }
    `
  ]
})
export class ReportingPage implements OnInit {
  protected readonly kpis = signal<DailyKpiResponse | null>(null);
  protected selectedDate = new Date().toISOString().slice(0, 10);

  private readonly restaurantId = '00000000-0000-0000-0000-000000000001';

  constructor(private readonly reportingService: ReportingService) {}

  ngOnInit(): void {
    this.load();
  }

  protected load(): void {
    const dateUtc = `${this.selectedDate}T00:00:00Z`;

    this.reportingService.getDailyKpis(this.restaurantId, dateUtc).subscribe({
      next: (response) => this.kpis.set(response)
    });
  }
}
