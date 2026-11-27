import { apiClient } from "./client";
import type { OrgUser } from "../types";

export interface InviteUserPayload {
  email: string;
  fullName: string;
}

export interface InviteUserResult {
  user: OrgUser;
  temporaryPassword: string;
}

export const usersApi = {
  list: () => apiClient.get<OrgUser[]>("/api/users").then((r) => r.data),

  invite: (payload: InviteUserPayload) =>
    apiClient.post<InviteUserResult>("/api/users/invite", payload).then((r) => r.data),
};
