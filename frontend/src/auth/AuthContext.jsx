import { createContext, useCallback, useContext, useEffect, useMemo, useState } from "react";
import { TOKEN_KEY } from "../api/client";
import { authApi } from "../api/endpoints";

const AuthContext = createContext(null);

export const ROLES = {
  Admin: "Admin",
  Manager: "Manager",
  Mentor: "Mentor",
  Student: "Student",
};

export const ADMIN_OR_MANAGER = [ROLES.Admin, ROLES.Manager];
export const STAFF = [ROLES.Admin, ROLES.Manager, ROLES.Mentor];
export const ADMIN_OR_MENTOR = [ROLES.Admin, ROLES.Mentor];

export function AuthProvider({ children }) {
  const [user, setUser] = useState(null);
  const [loading, setLoading] = useState(() => Boolean(localStorage.getItem(TOKEN_KEY)));

  const logout = useCallback(() => {
    localStorage.removeItem(TOKEN_KEY);
    setUser(null);
  }, []);

  useEffect(() => {
    if (!localStorage.getItem(TOKEN_KEY)) return;
    authApi
      .me()
      .then((res) => setUser(res.data))
      .catch(() => logout())
      .finally(() => setLoading(false));
  }, [logout]);

  useEffect(() => {
    const onUnauthorized = () => setUser(null);
    window.addEventListener("crm:unauthorized", onUnauthorized);
    return () => window.removeEventListener("crm:unauthorized", onUnauthorized);
  }, []);

  const login = useCallback(async (userName, password) => {
    const res = await authApi.login(userName, password);
    localStorage.setItem(TOKEN_KEY, res.data.token);
    setUser(res.data.user);
    return res.data.user;
  }, []);

  const hasRole = useCallback((roles) => Boolean(user) && roles.includes(user.role), [user]);

  const value = useMemo(
    () => ({ user, loading, login, logout, hasRole, setUser }),
    [user, loading, login, logout, hasRole]
  );

  return <AuthContext.Provider value={value}>{children}</AuthContext.Provider>;
}

export function useAuth() {
  return useContext(AuthContext);
}
