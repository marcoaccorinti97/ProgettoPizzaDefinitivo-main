import { Injectable, computed, signal } from '@angular/core';
import { HttpClient } from '@angular/common/http';
import { Observable, map, tap } from 'rxjs';
import { AuthResponse, CurrentSession } from '../models/auth.models';

interface JwtPayload {
  unique_name?: string;
  role?: string;
  subject_type?: 'staff' | 'customer';
}

@Injectable({ providedIn: 'root' })
export class AuthService {
  private readonly storageKey = 'restaurant.session';
  private readonly apiBaseUrl = 'https://localhost:7180';
  private readonly sessionSignal = signal<CurrentSession | null>(this.loadSession());

  readonly session = this.sessionSignal.asReadonly();
  readonly isAuthenticated = computed(() => this.sessionSignal() !== null);
  readonly role = computed(() => this.sessionSignal()?.role ?? '');

  constructor(private readonly http: HttpClient) {}

  loginStaff(username: string, password: string): Observable<CurrentSession> {
    return this.http
      .post<AuthResponse>(`${this.apiBaseUrl}/api/auth/login`, { username, password })
      .pipe(map((response) => this.persistFromResponse(response)));
  }

  registerCustomer(email: string, password: string, fullName: string, phone?: string): Observable<CurrentSession> {
    return this.http
      .post<AuthResponse>(`${this.apiBaseUrl}/api/auth/register`, { email, password, fullName, phone })
      .pipe(map((response) => this.persistFromResponse(response)));
  }

  refresh(): Observable<CurrentSession> {
    const session = this.sessionSignal();
    if (!session) {
      throw new Error('No active session.');
    }

    return this.http
      .post<AuthResponse>(`${this.apiBaseUrl}/api/auth/refresh`, { refreshToken: session.refreshToken })
      .pipe(map((response) => this.persistFromResponse(response)));
  }

  logout(): void {
    localStorage.removeItem(this.storageKey);
    this.sessionSignal.set(null);
  }

  getAccessToken(): string | null {
    return this.sessionSignal()?.accessToken ?? null;
  }

  private persistFromResponse(response: AuthResponse): CurrentSession {
    const payload = this.decodeJwtPayload(response.accessToken);
    const session: CurrentSession = {
      accessToken: response.accessToken,
      refreshToken: response.refreshToken,
      role: response.role,
      subjectType: response.subjectType,
      subjectName: payload.unique_name ?? 'unknown'
    };

    localStorage.setItem(this.storageKey, JSON.stringify(session));
    this.sessionSignal.set(session);
    return session;
  }

  private loadSession(): CurrentSession | null {
    const raw = localStorage.getItem(this.storageKey);
    if (!raw) {
      return null;
    }

    try {
      return JSON.parse(raw) as CurrentSession;
    } catch {
      localStorage.removeItem(this.storageKey);
      return null;
    }
  }

  private decodeJwtPayload(token: string): JwtPayload {
    const parts = token.split('.');
    if (parts.length < 2) {
      return {};
    }

    const normalized = parts[1].replace(/-/g, '+').replace(/_/g, '/');
    const json = atob(normalized);
    return JSON.parse(json) as JwtPayload;
  }
}
