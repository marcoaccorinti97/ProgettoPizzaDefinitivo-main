import { Component, OnDestroy, OnInit } from '@angular/core';
import { CommonModule } from '@angular/common';
import { FormsModule } from '@angular/forms';
import { KitchenQueueService } from '../../core/services/kitchen-queue.service';
import { KitchenTicket, KitchenTicketStatus } from '../../core/models/kitchen.models';

@Component({
  selector: 'app-kitchen-queue-page',
  standalone: true,
  imports: [CommonModule, FormsModule],
  template: `
    <section class="layout">
      <h1>Kitchen Queue</h1>
      <p class="hint">Polling every 5 seconds.</p>

      <form class="create-form" (ngSubmit)="createTicket()">
        <input
          type="text"
          name="description"
          [(ngModel)]="description"
          placeholder="New ticket description"
          required
        />
        <button type="submit">Create Ticket</button>
      </form>

      <div class="grid" *ngIf="service.queue().length; else emptyState">
        <article class="card" *ngFor="let ticket of service.queue()">
          <h2>{{ ticket.description }}</h2>
          <p>Status: <strong>{{ ticket.status }}</strong></p>
          <p>Created: {{ ticket.createdAtUtc | date : 'short' }}</p>
          <div class="actions">
            <button type="button" (click)="setStatus(ticket, 'InProgress')">Start</button>
            <button type="button" (click)="setStatus(ticket, 'Ready')">Ready</button>
            <button type="button" (click)="setStatus(ticket, 'Completed')">Complete</button>
          </div>
        </article>
      </div>

      <ng-template #emptyState>
        <p>No active tickets in queue.</p>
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
      .hint {
        color: #475569;
      }
      .create-form {
        display: flex;
        gap: 0.75rem;
        margin: 1rem 0 1.25rem;
      }
      .create-form input {
        flex: 1;
        padding: 0.6rem;
      }
      .grid {
        display: grid;
        gap: 1rem;
        grid-template-columns: repeat(auto-fit, minmax(230px, 1fr));
      }
      .card {
        border: 1px solid #e2e8f0;
        border-radius: 10px;
        padding: 1rem;
      }
      .actions {
        display: flex;
        gap: 0.5rem;
        flex-wrap: wrap;
      }
    `
  ]
})
export class KitchenQueuePage implements OnInit, OnDestroy {
  protected description = '';
  private readonly restaurantId = '00000000-0000-0000-0000-000000000001';

  constructor(protected readonly service: KitchenQueueService) {}

  ngOnInit(): void {
    this.service.startPolling(this.restaurantId, 5000);
  }

  ngOnDestroy(): void {
    this.service.stopPolling();
  }

  protected createTicket(): void {
    const value = this.description.trim();
    if (!value) {
      return;
    }

    this.service.createTicket(this.restaurantId, { description: value }).subscribe({
      next: () => {
        this.description = '';
        this.service.startPolling(this.restaurantId, 5000);
      }
    });
  }

  protected setStatus(ticket: KitchenTicket, status: KitchenTicketStatus): void {
    if (ticket.status === status) {
      return;
    }

    this.service.updateStatus(ticket.id, status).subscribe({
      next: () => this.service.startPolling(this.restaurantId, 5000)
    });
  }
}
