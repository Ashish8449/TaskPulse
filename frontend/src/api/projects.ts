import { apiClient } from "./client";
import type { Project } from "../types";

export interface CreateProjectPayload {
  name: string;
  description: string;
}

export const projectsApi = {
  list: () => apiClient.get<Project[]>("/api/projects").then((r) => r.data),

  getById: (id: string) => apiClient.get<Project>(`/api/projects/${id}`).then((r) => r.data),

  create: (payload: CreateProjectPayload) =>
    apiClient.post<Project>("/api/projects", payload).then((r) => r.data),

  update: (id: string, payload: CreateProjectPayload) =>
    apiClient.put<Project>(`/api/projects/${id}`, payload).then((r) => r.data),

  remove: (id: string) => apiClient.delete(`/api/projects/${id}`),
};
