export interface DailyKpiResponse {
  reportDateUtc: string;
  reservationsTotal: number;
  reservationsConfirmed: number;
  reservationsCancelled: number;
  kitchenTicketsCompleted: number;
  menuItemsTotal: number;
  menuItemsAvailable: number;
  stockItemsLowStock: number;
}
