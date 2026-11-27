import { apiClient } from "./client";
import type { BoardTask, BoardTaskStatus, TaskPriority } from "../types";

export interface CreateTaskPayload {
  title: string;
  description: string;
  priority: TaskPriority;
  assigneeId: string | null;
  dueDateUtc: string | null;
}

export type UpdateTaskPayload = Omit<CreateTaskPayload, "assigneeId">;

export const tasksApi = {
  listByProject: (projectId: string) =>
    apiClient.get<BoardTask[]>(`/api/projects/${projectId}/tasks`).then((r) => r.data),

  create: (projectId: string, payload: CreateTaskPayload) =>
    apiClient.post<BoardTask>(`/api/projects/${projectId}/tasks`, payload).then((r) => r.data),

  update: (taskId: string, payload: UpdateTaskPayload) =>
    apiClient.put<BoardTask>(`/api/tasks/${taskId}`, payload).then((r) => r.data),

  updateStatus: (taskId: string, status: BoardTaskStatus) =>
    apiClient.patch<BoardTask>(`/api/tasks/${taskId}/status`, { status }).then((r) => r.data),

  assign: (taskId: string, assigneeId: string | null) =>
    apiClient.patch<BoardTask>(`/api/tasks/${taskId}/assign`, { assigneeId }).then((r) => r.data),

  remove: (taskId: string) => apiClient.delete(`/api/tasks/${taskId}`),
};
