import { Injectable } from '@angular/core';
import { HttpClient } from '@angular/common/http';
import { CreateMenuItemRequest, MenuItem, UpdateMenuAvailabilityRequest } from '../models/menu.models';

@Injectable({ providedIn: 'root' })
export class MenuService {
  private readonly apiBaseUrl = 'https://localhost:7180';

  constructor(private readonly http: HttpClient) {}

  getAll(restaurantId: string) {
    return this.http.get<MenuItem[]>(`${this.apiBaseUrl}/api/restaurants/${restaurantId}/menu/all`);
  }

  create(restaurantId: string, request: CreateMenuItemRequest) {
    return this.http.post<MenuItem>(`${this.apiBaseUrl}/api/restaurants/${restaurantId}/menu-items`, request);
  }

  updateAvailability(menuItemId: string, isAvailable: boolean) {
    const body: UpdateMenuAvailabilityRequest = { isAvailable };
    return this.http.patch<{ id: string; isAvailable: boolean }>(`${this.apiBaseUrl}/api/menu-items/${menuItemId}/availability`, body);
  }
}
