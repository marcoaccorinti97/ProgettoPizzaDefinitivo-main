import { Injectable } from '@angular/core';
import { HttpClient } from '@angular/common/http';
import { DailyKpiResponse } from '../models/reporting.models';

@Injectable({ providedIn: 'root' })
export class ReportingService {
  private readonly apiBaseUrl = 'https://localhost:7180';

  constructor(private readonly http: HttpClient) {}

  getDailyKpis(restaurantId: string, dateUtc: string) {
    return this.http.get<DailyKpiResponse>(
      `${this.apiBaseUrl}/api/restaurants/${restaurantId}/reporting/kpis/daily?dateUtc=${encodeURIComponent(dateUtc)}`
    );
  }
}
