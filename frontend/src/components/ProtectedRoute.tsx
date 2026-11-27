import { Navigate, Outlet } from "react-router-dom";
import { tokenStorage } from "../api/client";

export default function ProtectedRoute() {
  const hasToken = Boolean(tokenStorage.getAccessToken());

  if (!hasToken) {
    return <Navigate to="/login" replace />;
  }

  return <Outlet />;
}
