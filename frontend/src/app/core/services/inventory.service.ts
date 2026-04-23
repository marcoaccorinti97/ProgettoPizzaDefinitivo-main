import { Injectable } from '@angular/core';
import { HttpClient } from '@angular/common/http';
import {
  CreateStockItemRequest,
  InventoryAdjustRequest,
  InventoryAdjustResult,
  InventoryDailyUsageItem
} from '../models/inventory.models';

@Injectable({ providedIn: 'root' })
export class InventoryService {
  private readonly apiBaseUrl = 'https://localhost:7180';

  constructor(private readonly http: HttpClient) {}

  getDailyUsage(restaurantId: string) {
    return this.http.get<InventoryDailyUsageItem[]>(`${this.apiBaseUrl}/api/restaurants/${restaurantId}/inventory/daily-usage`);
  }

  adjust(restaurantId: string, adjustments: InventoryAdjustRequest[]) {
    return this.http.post<InventoryAdjustResult[]>(`${this.apiBaseUrl}/api/restaurants/${restaurantId}/inventory/adjust`, adjustments);
  }

  createStockItem(restaurantId: string, request: CreateStockItemRequest) {
    return this.http.post(`${this.apiBaseUrl}/api/restaurants/${restaurantId}/inventory/items`, request);
  }
}
