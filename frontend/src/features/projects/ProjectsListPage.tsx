import { useState, type FormEvent } from "react";
import { useNavigate } from "react-router-dom";
import { useMutation, useQuery, useQueryClient } from "@tanstack/react-query";
import { projectsApi } from "../../api/projects";
import { extractErrorMessage } from "../../api/client";

export default function ProjectsListPage() {
  const navigate = useNavigate();
  const queryClient = useQueryClient();
  const [isCreating, setIsCreating] = useState(false);
  const [name, setName] = useState("");
  const [description, setDescription] = useState("");

  const { data: projects, isLoading } = useQuery({
    queryKey: ["projects"],
    queryFn: projectsApi.list,
  });

  const createMutation = useMutation({
    mutationFn: projectsApi.create,
    onSuccess: () => {
      queryClient.invalidateQueries({ queryKey: ["projects"] });
      setIsCreating(false);
      setName("");
      setDescription("");
    },
  });

  function handleCreate(event: FormEvent) {
    event.preventDefault();
    createMutation.mutate({ name, description });
  }

  return (
    <div>
      <div className="page-header">
        <h2>Projects</h2>
        <button onClick={() => setIsCreating((v) => !v)}>{isCreating ? "Cancel" : "+ New project"}</button>
      </div>

      {isCreating && (
        <form className="inline-card" onSubmit={handleCreate}>
          <label>
            Name
            <input value={name} onChange={(e) => setName(e.target.value)} required autoFocus />
          </label>
          <label>
            Description
            <textarea value={description} onChange={(e) => setDescription(e.target.value)} rows={2} />
          </label>
          {createMutation.isError && <p className="form-error">{extractErrorMessage(createMutation.error)}</p>}
          <button type="submit" disabled={createMutation.isPending}>
            {createMutation.isPending ? "Creating..." : "Create project"}
          </button>
        </form>
      )}

      {isLoading && <p>Loading projects...</p>}

      <div className="project-grid">
        {projects?.map((project) => (
          <button key={project.id} className="project-card" onClick={() => navigate(`/projects/${project.id}`)}>
            <h3>{project.name}</h3>
            <p>{project.description || "No description"}</p>
            <span className="task-count">{project.taskCount} tasks</span>
          </button>
        ))}

        {projects?.length === 0 && !isLoading && (
          <p className="empty-state">No projects yet. Create your first project to start tracking tasks.</p>
        )}
      </div>
    </div>
  );
}
