import { useState, type FormEvent } from "react";
import type { BoardTask, OrgUser, TaskPriority } from "../../types";
import { TASK_PRIORITIES } from "../../types";

interface Props {
  task: BoardTask | null;
  orgUsers: OrgUser[];
  onClose: () => void;
  onSave: (values: {
    title: string;
    description: string;
    priority: TaskPriority;
    dueDateUtc: string | null;
    assigneeId: string | null;
  }) => void;
  onDelete?: () => void;
  isSaving: boolean;
}

export default function TaskModal({ task, orgUsers, onClose, onSave, onDelete, isSaving }: Props) {
  const [title, setTitle] = useState(task?.title ?? "");
  const [description, setDescription] = useState(task?.description ?? "");
  const [priority, setPriority] = useState<TaskPriority>(task?.priority ?? "Medium");
  const [dueDate, setDueDate] = useState(task?.dueDateUtc?.slice(0, 10) ?? "");
  const [assigneeId, setAssigneeId] = useState(task?.assigneeId ?? "");

  function handleSubmit(event: FormEvent) {
    event.preventDefault();
    onSave({
      title,
      description,
      priority,
      dueDateUtc: dueDate ? new Date(dueDate).toISOString() : null,
      assigneeId: assigneeId || null,
    });
  }

  return (
    <div className="modal-backdrop" onClick={onClose}>
      <form className="modal-card" onClick={(e) => e.stopPropagation()} onSubmit={handleSubmit}>
        <h3>{task ? "Edit task" : "New task"}</h3>

        <label>
          Title
          <input value={title} onChange={(e) => setTitle(e.target.value)} required autoFocus />
        </label>

        <label>
          Description
          <textarea value={description} onChange={(e) => setDescription(e.target.value)} rows={3} />
        </label>

        <div className="form-row">
          <label>
            Priority
            <select value={priority} onChange={(e) => setPriority(e.target.value as TaskPriority)}>
              {TASK_PRIORITIES.map((p) => (
                <option key={p} value={p}>
                  {p}
                </option>
              ))}
            </select>
          </label>

          <label>
            Due date
            <input type="date" value={dueDate} onChange={(e) => setDueDate(e.target.value)} />
          </label>
        </div>

        <label>
          Assignee
          <select value={assigneeId} onChange={(e) => setAssigneeId(e.target.value)}>
            <option value="">Unassigned</option>
            {orgUsers.map((u) => (
              <option key={u.id} value={u.id}>
                {u.fullName}
              </option>
            ))}
          </select>
        </label>

        <div className="modal-actions">
          {task && onDelete && (
            <button type="button" className="btn-danger" onClick={onDelete}>
              Delete
            </button>
          )}
          <div className="modal-actions-right">
            <button type="button" className="btn-ghost" onClick={onClose}>
              Cancel
            </button>
            <button type="submit" disabled={isSaving}>
              {isSaving ? "Saving..." : "Save"}
            </button>
          </div>
        </div>
      </form>
    </div>
  );
}
