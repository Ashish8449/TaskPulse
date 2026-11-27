import { apiClient } from "./client";
import type { AuthResponse, CurrentUser } from "../types";

export interface RegisterPayload {
  email: string;
  password: string;
  fullName: string;
  organizationName: string;
}

export interface LoginPayload {
  email: string;
  password: string;
}

export const authApi = {
  register: (payload: RegisterPayload) =>
    apiClient.post<AuthResponse>("/api/auth/register", payload).then((r) => r.data),

  login: (payload: LoginPayload) =>
    apiClient.post<AuthResponse>("/api/auth/login", payload).then((r) => r.data),

  me: () => apiClient.get<CurrentUser>("/api/auth/me").then((r) => r.data),

  logout: (refreshToken: string) => apiClient.post("/api/auth/logout", { refreshToken }),
};
