import { Link, Outlet, useNavigate } from "react-router-dom";
import { useEffect } from "react";
import { useQuery } from "@tanstack/react-query";
import { authApi } from "../api/auth";
import { tokenStorage } from "../api/client";
import { useAppDispatch, useAppSelector } from "../app/hooks";
import { logout, setCurrentUser } from "../features/auth/authSlice";

export default function Layout() {
  const dispatch = useAppDispatch();
  const navigate = useNavigate();
  const { fullName, organizationName, roles } = useAppSelector((s) => s.auth);

  const { data: me } = useQuery({
    queryKey: ["me"],
    queryFn: authApi.me,
    enabled: !organizationName,
  });

  useEffect(() => {
    if (me) {
      dispatch(setCurrentUser(me));
    }
  }, [me, dispatch]);

  async function handleLogout() {
    const refreshToken = tokenStorage.getRefreshToken();
    if (refreshToken) {
      try {
        await authApi.logout(refreshToken);
      } catch {
        // best-effort server-side revoke; proceed with local logout regardless
      }
    }
    dispatch(logout());
    navigate("/login");
  }

  return (
    <div className="app-shell">
      <header className="app-header">
        <Link to="/projects" className="brand">
          TaskPulse
        </Link>
        <div className="header-right">
          <span className="org-pill">{organizationName ?? me?.organizationName}</span>
          <span className="user-name">
            {fullName ?? me?.fullName}
            {roles.includes("Admin") && <span className="role-badge">Admin</span>}
          </span>
          <button className="btn-ghost" onClick={handleLogout}>
            Sign out
          </button>
        </div>
      </header>
      <main className="app-main">
        <Outlet />
      </main>
    </div>
  );
}
