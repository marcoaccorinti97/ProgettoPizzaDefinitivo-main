export interface MenuItem {
  id: string;
  restaurantId: string;
  name: string;
  price: number;
  isAvailable: boolean;
  updatedAtUtc: string;
}

export interface CreateMenuItemRequest {
  name: string;
  price: number;
}

export interface UpdateMenuAvailabilityRequest {
  isAvailable: boolean;
}
