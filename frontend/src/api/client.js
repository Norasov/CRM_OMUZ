import axios from "axios";

export const TOKEN_KEY = "crm_token";

const api = axios.create({
  baseURL: import.meta.env.VITE_API_URL ?? "http://localhost:5207/api",
  headers: { "Content-Type": "application/json" },
});

api.interceptors.request.use((config) => {
  const token = localStorage.getItem(TOKEN_KEY);
  if (token) config.headers.Authorization = `Bearer ${token}`;
  return config;
});

api.interceptors.response.use(
  (response) => response.data,
  (error) => {
    const body =
      error.response?.data && typeof error.response.data === "object"
        ? error.response.data
        : {
            success: false,
            data: null,
            message: error.response ? `HTTP ${error.response.status}` : "NETWORK",
            errors: [],
            code: error.response?.status ?? 0,
          };

    if (body.code === undefined) body.code = error.response?.status ?? 0;

    if (body.code === 401 && !error.config?.url?.includes("/auth/login")) {
      localStorage.removeItem(TOKEN_KEY);
      window.dispatchEvent(new Event("crm:unauthorized"));
    }
    return Promise.reject(body);
  }
);

export default api;
