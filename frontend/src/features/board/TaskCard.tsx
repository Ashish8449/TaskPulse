import type { BoardTask } from "../../types";

interface Props {
  task: BoardTask;
  onClick: () => void;
  onDragStart: (event: React.DragEvent) => void;
}

const PRIORITY_COLORS: Record<string, string> = {
  Low: "#64748b",
  Medium: "#2563eb",
  High: "#d97706",
  Urgent: "#dc2626",
};

export default function TaskCard({ task, onClick, onDragStart }: Props) {
  return (
    <div className="task-card" draggable onDragStart={onDragStart} onClick={onClick}>
      <div className="task-card-top">
        <span className="priority-dot" style={{ background: PRIORITY_COLORS[task.priority] }} />
        <span className="priority-label">{task.priority}</span>
      </div>
      <p className="task-title">{task.title}</p>
      {task.dueDateUtc && (
        <p className="task-due">Due {new Date(task.dueDateUtc).toLocaleDateString()}</p>
      )}
      {task.assigneeName && <p className="task-assignee">👤 {task.assigneeName}</p>}
    </div>
  );
}
