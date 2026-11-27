import { useState } from "react";
import { Link, useParams } from "react-router-dom";
import { useMutation, useQuery, useQueryClient } from "@tanstack/react-query";
import { tasksApi } from "../../api/tasks";
import { usersApi } from "../../api/users";
import { projectsApi } from "../../api/projects";
import { useBoardRealtime } from "../../hooks/useSignalR";
import type { BoardTask, BoardTaskStatus } from "../../types";
import { TASK_STATUSES } from "../../types";
import TaskCard from "./TaskCard";
import TaskModal from "./TaskModal";

const COLUMN_LABELS: Record<BoardTaskStatus, string> = {
  Todo: "To Do",
  InProgress: "In Progress",
  InReview: "In Review",
  Done: "Done",
};

export default function BoardPage() {
  const { projectId } = useParams<{ projectId: string }>();
  const queryClient = useQueryClient();
  const [activeTask, setActiveTask] = useState<BoardTask | null | "new">(null);

  useBoardRealtime(projectId);

  const { data: project } = useQuery({
    queryKey: ["project", projectId],
    queryFn: () => projectsApi.getById(projectId!),
    enabled: Boolean(projectId),
  });

  const { data: tasks } = useQuery({
    queryKey: ["tasks", projectId],
    queryFn: () => tasksApi.listByProject(projectId!),
    enabled: Boolean(projectId),
  });

  const { data: orgUsers } = useQuery({ queryKey: ["users"], queryFn: usersApi.list });

  const invalidateTasks = () => queryClient.invalidateQueries({ queryKey: ["tasks", projectId] });

  const createMutation = useMutation({
    mutationFn: (values: Parameters<typeof tasksApi.create>[1]) => tasksApi.create(projectId!, values),
    onSuccess: () => {
      invalidateTasks();
      setActiveTask(null);
    },
  });

  const updateMutation = useMutation({
    mutationFn: (vars: { id: string; values: Parameters<typeof tasksApi.update>[1] }) =>
      tasksApi.update(vars.id, vars.values),
    onSuccess: () => {
      invalidateTasks();
      setActiveTask(null);
    },
  });

  const statusMutation = useMutation({
    mutationFn: (vars: { id: string; status: BoardTaskStatus }) => tasksApi.updateStatus(vars.id, vars.status),
    onSuccess: invalidateTasks,
  });

  const deleteMutation = useMutation({
    mutationFn: (id: string) => tasksApi.remove(id),
    onSuccess: () => {
      invalidateTasks();
      setActiveTask(null);
    },
  });

  function handleDrop(status: BoardTaskStatus, event: React.DragEvent) {
    event.preventDefault();
    const taskId = event.dataTransfer.getData("text/plain");
    if (taskId) {
      statusMutation.mutate({ id: taskId, status });
    }
  }

  const modalTask = activeTask === "new" ? null : activeTask;
  const isModalOpen = activeTask !== null;

  return (
    <div>
      <div className="page-header">
        <div>
          <Link to="/projects" className="back-link">
            ← Projects
          </Link>
          <h2>{project?.name ?? "Board"}</h2>
        </div>
        <button onClick={() => setActiveTask("new")}>+ New task</button>
      </div>

      <div className="board-columns">
        {TASK_STATUSES.map((status) => (
          <div
            key={status}
            className="board-column"
            onDragOver={(e) => e.preventDefault()}
            onDrop={(e) => handleDrop(status, e)}
          >
            <h4>
              {COLUMN_LABELS[status]}{" "}
              <span className="column-count">{tasks?.filter((t) => t.status === status).length ?? 0}</span>
            </h4>
            <div className="column-body">
              {tasks
                ?.filter((t) => t.status === status)
                .map((task) => (
                  <TaskCard
                    key={task.id}
                    task={task}
                    onClick={() => setActiveTask(task)}
                    onDragStart={(e) => e.dataTransfer.setData("text/plain", task.id)}
                  />
                ))}
            </div>
          </div>
        ))}
      </div>

      {isModalOpen && (
        <TaskModal
          task={modalTask}
          orgUsers={orgUsers ?? []}
          isSaving={createMutation.isPending || updateMutation.isPending}
          onClose={() => setActiveTask(null)}
          onDelete={modalTask ? () => deleteMutation.mutate(modalTask.id) : undefined}
          onSave={(values) => {
            if (modalTask) {
              updateMutation.mutate({
                id: modalTask.id,
                values: {
                  title: values.title,
                  description: values.description,
                  priority: values.priority,
                  dueDateUtc: values.dueDateUtc,
                },
              });
            } else {
              createMutation.mutate(values);
            }
          }}
        />
      )}
    </div>
  );
}
