export interface InventoryDailyUsageItem {
  stockItemId: string;
  ingredientName: string;
  unit: string;
  expectedUsage: number;
  currentOnHand: number;
  reorderLevel: number;
  isLowStock: boolean;
}

export interface InventoryAdjustRequest {
  stockItemId: string;
  newOnHandQty: number;
}

export interface InventoryAdjustResult {
  stockItemId: string;
  newOnHandQty: number;
  isLowStock: boolean;
}

export interface CreateStockItemRequest {
  ingredientName: string;
  onHandQty: number;
  reorderLevel: number;
  unit: string;
}
