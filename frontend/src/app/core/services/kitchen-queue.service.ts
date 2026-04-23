import { Injectable, signal } from '@angular/core';
import { HttpClient } from '@angular/common/http';
import { interval, of, Subscription, switchMap, catchError, startWith } from 'rxjs';
import {
  CreateKitchenTicketRequest,
  KitchenTicket,
  KitchenTicketStatus,
  UpdateKitchenTicketStatusRequest
} from '../models/kitchen.models';

@Injectable({ providedIn: 'root' })
export class KitchenQueueService {
  private readonly apiBaseUrl = 'https://localhost:7180';
  private pollingSub?: Subscription;

  readonly queue = signal<KitchenTicket[]>([]);

  constructor(private readonly http: HttpClient) {}

  startPolling(restaurantId: string, intervalMs = 5000): void {
    this.stopPolling();

    this.pollingSub = interval(intervalMs)
      .pipe(
        startWith(0),
        switchMap(() =>
          this.http
            .get<KitchenTicket[]>(`${this.apiBaseUrl}/api/restaurants/${restaurantId}/kitchen/queue`)
            .pipe(catchError(() => of([])))
        )
      )
      .subscribe((tickets) => this.queue.set(tickets));
  }

  stopPolling(): void {
    this.pollingSub?.unsubscribe();
    this.pollingSub = undefined;
  }

  createTicket(restaurantId: string, request: CreateKitchenTicketRequest) {
    return this.http.post<KitchenTicket>(`${this.apiBaseUrl}/api/restaurants/${restaurantId}/kitchen/tickets`, request);
  }

  updateStatus(ticketId: string, status: KitchenTicketStatus) {
    const body: UpdateKitchenTicketStatusRequest = { status };
    return this.http.patch<{ id: string; status: string }>(`${this.apiBaseUrl}/api/kitchen/tickets/${ticketId}/status`, body);
  }
}
