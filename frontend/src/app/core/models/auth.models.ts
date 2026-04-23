export type SubjectType = 'staff' | 'customer';

export interface AuthResponse {
  accessToken: string;
  refreshToken: string;
  accessTokenExpiresAtUtc: string;
  role: string;
  subjectType: SubjectType;
}

export interface CurrentSession {
  accessToken: string;
  refreshToken: string;
  role: string;
  subjectType: SubjectType;
  subjectName: string;
}
