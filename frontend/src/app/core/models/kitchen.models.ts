export type KitchenTicketStatus = 'Pending' | 'InProgress' | 'Ready' | 'Completed';

export interface KitchenTicket {
  id: string;
  restaurantId: string;
  reservationId?: string | null;
  description: string;
  status: KitchenTicketStatus;
  createdAtUtc: string;
  updatedAtUtc: string;
  completedAtUtc?: string | null;
}

export interface CreateKitchenTicketRequest {
  reservationId?: string | null;
  description: string;
}

export interface UpdateKitchenTicketStatusRequest {
  status: KitchenTicketStatus;
}
