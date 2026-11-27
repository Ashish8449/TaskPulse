export type BoardTaskStatus = "Todo" | "InProgress" | "InReview" | "Done";
export type TaskPriority = "Low" | "Medium" | "High" | "Urgent";

export const TASK_STATUSES: BoardTaskStatus[] = ["Todo", "InProgress", "InReview", "Done"];
export const TASK_PRIORITIES: TaskPriority[] = ["Low", "Medium", "High", "Urgent"];

export interface AuthResponse {
  userId: string;
  email: string;
  fullName: string;
  organizationId: string;
  roles: string[];
  accessToken: string;
  accessTokenExpiresAtUtc: string;
  refreshToken: string;
  refreshTokenExpiresAtUtc: string;
}

export interface CurrentUser {
  userId: string;
  email: string;
  fullName: string;
  organizationId: string;
  organizationName: string;
  roles: string[];
}

export interface Project {
  id: string;
  name: string;
  description: string;
  taskCount: number;
  createdAtUtc: string;
}

export interface BoardTask {
  id: string;
  projectId: string;
  title: string;
  description: string;
  status: BoardTaskStatus;
  priority: TaskPriority;
  assigneeId: string | null;
  assigneeName: string | null;
  dueDateUtc: string | null;
  createdAtUtc: string;
  updatedAtUtc: string | null;
}

export interface OrgUser {
  id: string;
  email: string;
  fullName: string;
  roles: string[];
}

export interface ApiErrorPayload {
  title?: string;
  status?: number;
  errors?: Record<string, string[]> | string[];
}
