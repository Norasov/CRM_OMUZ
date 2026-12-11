import axios from "axios";

const api = axios.create({
  baseURL: import.meta.env.VITE_API_URL ?? "http://localhost:5207/api",
  headers: { "Content-Type": "application/json" },
});

api.interceptors.request.use((config) => {
  const token = localStorage.getItem("token");
  if (token) config.headers.Authorization = `Bearer ${token}`;
  return config;
});

api.interceptors.response.use(
  (response) => response.data,
  (error) => {
    const body = error.response?.data ?? {
      success: false,
      message: "Сервер ҷавоб надод. Backend кор мекунад?",
      errors: [],
      code: 0,
    };
    if (body.code === 401) {
      localStorage.removeItem("token");
      if (!location.pathname.startsWith("/login")) location.href = "/login";
    }
    return Promise.reject(body);
  }
);

export default api;

export async function login(userName, password) {
  const res = await api.post("/auth/login", { userName, password });
  localStorage.setItem("token", res.data.token);
  return res.data.user;
}

export const logout = () => localStorage.removeItem("token");
export const getMe = () => api.get("/auth/me");
export const forgotPassword = (email) => api.post("/auth/forgot-password", { email });
export const resetPassword = (email, token, newPassword) =>
  api.post("/auth/reset-password", { email, token, newPassword });

export const getUsers = (params) => api.get("/users", { params });
