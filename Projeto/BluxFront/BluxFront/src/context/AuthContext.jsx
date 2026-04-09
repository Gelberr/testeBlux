// src/context/AuthContext.jsx
import { createContext, useContext, useEffect, useState } from "react";

const AuthContext = createContext(null);

// ─── Shape do sessionStorage ───────────────────────────────────────────────
// Chave única usada para persistir os dados da sessão
const SESSION_KEY = "blux_session";

// ─── Helpers ──────────────────────────────────────────────────────────────
const salvarSessao = (dados) =>
  sessionStorage.setItem(SESSION_KEY, JSON.stringify(dados));

const limparSessao = () => sessionStorage.removeItem(SESSION_KEY);

const carregarSessao = () => {
  try {
    const raw = sessionStorage.getItem(SESSION_KEY);
    return raw ? JSON.parse(raw) : null;
  } catch {
    return null;
  }
};

// ─── Provider ─────────────────────────────────────────────────────────────
export function AuthProvider({ children }) {
  const [user, setUser] = useState(null); // dados do usuário logado
  const [token, setToken] = useState(null); // JWT
  const [loading, setLoading] = useState(true); // evita flash de tela

  // Ao montar, tenta restaurar a sessão do sessionStorage
  useEffect(() => {
    const sessao = carregarSessao();

    if (sessao) {
      setUser(sessao.user);
      setToken(sessao.token);
    }

    setLoading(false);
  }, []);

  // ── login ────────────────────────────────────────────────────────────────
  // Chamado após POST /api/autenticacao/login com sucesso
  // Recebe o objeto exato que a API retorna
  const login = (dadosApi) => {
    const user = {
      id: dadosApi.usuarioId,
      name: dadosApi.usuarioNome,
      email: dadosApi.usuarioEmail,
      role: dadosApi.usuarioRole, // "Admin" | "User"
    };

    const token = dadosApi.token;

    // Persiste no sessionStorage — some ao fechar o navegador
    salvarSessao({ user, token });

    setUser(user);
    setToken(token);
  };

  // ── logout ───────────────────────────────────────────────────────────────
  const logout = () => {
    limparSessao();
    setUser(null);
    setToken(null);
  };

  // ── helpers de role ──────────────────────────────────────────────────────
  const isAdmin = user?.role === "Admin";
  const isUser = user?.role === "User";

  return (
    <AuthContext.Provider
      value={{ user, token, loading, login, logout, isAdmin, isUser }}
    >
      {children}
    </AuthContext.Provider>
  );
}

// ─── Hook ─────────────────────────────────────────────────────────────────
export function useAuth() {
  const ctx = useContext(AuthContext);
  if (!ctx) throw new Error("useAuth deve ser usado dentro de <AuthProvider>");
  return ctx;
}
