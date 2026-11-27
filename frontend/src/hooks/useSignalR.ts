import { useEffect, useRef } from "react";
import { HubConnection, HubConnectionBuilder, LogLevel } from "@microsoft/signalr";
import { useQueryClient } from "@tanstack/react-query";
import { API_BASE_URL, tokenStorage } from "../api/client";
import type { BoardTask } from "../types";

export function useBoardRealtime(projectId: string | undefined) {
  const queryClient = useQueryClient();
  const connectionRef = useRef<HubConnection | null>(null);

  useEffect(() => {
    if (!projectId) return;

    const connection = new HubConnectionBuilder()
      .withUrl(`${API_BASE_URL}/hubs/board`, {
        accessTokenFactory: () => tokenStorage.getAccessToken() ?? "",
      })
      .withAutomaticReconnect()
      .configureLogging(LogLevel.Warning)
      .build();

    connectionRef.current = connection;

    const tasksKey = ["tasks", projectId];

    connection.on("TaskCreated", (task: BoardTask) => {
      if (task.projectId !== projectId) return;
      queryClient.setQueryData<BoardTask[]>(tasksKey, (prev) =>
        prev ? [task, ...prev.filter((t) => t.id !== task.id)] : [task],
      );
    });

    connection.on("TaskUpdated", (task: BoardTask) => {
      if (task.projectId !== projectId) return;
      queryClient.setQueryData<BoardTask[]>(tasksKey, (prev) =>
        prev ? prev.map((t) => (t.id === task.id ? task : t)) : [task],
      );
    });

    connection.on("TaskDeleted", (payload: { projectId: string; taskId: string }) => {
      if (payload.projectId !== projectId) return;
      queryClient.setQueryData<BoardTask[]>(tasksKey, (prev) =>
        prev ? prev.filter((t) => t.id !== payload.taskId) : prev,
      );
    });

    connection
      .start()
      .then(() => connection.invoke("JoinProject", projectId))
      .catch((err) => console.error("SignalR connection failed", err));

    return () => {
      connection.invoke("LeaveProject", projectId).catch(() => undefined);
      connection.stop();
    };
  }, [projectId, queryClient]);

  return connectionRef;
}
