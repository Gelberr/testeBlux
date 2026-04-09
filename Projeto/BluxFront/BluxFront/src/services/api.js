import axios from "axios";

// ─── Helpers para ler a sessão do AuthContext ──────────────────────────────
const SESSION_KEY = "blux_session";

const getToken = () => {
  try {
    const raw = sessionStorage.getItem(SESSION_KEY);
    const sessao = raw ? JSON.parse(raw) : null;
    return sessao?.token ?? null;
  } catch {
    return null;
  }
};

// ─── Instância do Axios ────────────────────────────────────────────────────
const api = axios.create({
  baseURL: import.meta.env.VITE_API_URL,
  headers: {
    "Content-Type": "application/json",
  },
});

// ← adiciona isso temporariamente
//console.log("baseURL:", import.meta.env.VITE_API_URL);

// ─── Interceptor de REQUEST → injeta o token automaticamente ──────────────
api.interceptors.request.use((config) => {
  const token = getToken();

  if (token) {
    config.headers.Authorization = `Bearer ${token}`;
  }

  return config;
});

// ─── Interceptor de RESPONSE → trata erros globais ────────────────────────
api.interceptors.response.use(
  (response) => response,

  (error) => {
    if (error.response?.status === 401) {
      // Token expirado ou inválido → limpa a sessão e redireciona
      sessionStorage.removeItem(SESSION_KEY);
      window.location.href = "/login";
    }

    return Promise.reject(error);
  },
);

export default api;
