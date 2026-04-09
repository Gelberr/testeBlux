// src/pages/Login/Login.jsx
import { useState } from "react";
import { useNavigate } from "react-router-dom";
import { useAuth } from "../context/AuthContext";
import authService from "../services/authService"; // ← importa o service
import "./Login.css";

function Login() {
  const { login } = useAuth();
  const navigate = useNavigate();

  const [form, setForm] = useState({ email: "", senha: "" });
  const [erro, setErro] = useState(null);
  const [loading, setLoading] = useState(false);

  // ─── Handlers ─────────────────────────────────────────────────
  const handleChange = (e) => {
    setErro(null);
    setForm((prev) => ({ ...prev, [e.target.name]: e.target.value }));
  };

  const handleSubmit = async (e) => {
    e.preventDefault();
    setErro(null);
    setLoading(true);

    try {
      // ✅ Usa o authService — sem fetch manual, sem /api duplicado
      const dados = await authService.login(form.email, form.senha);

      // Salva sessão no AuthContext → sessionStorage
      login(dados);

      // Redireciona para o dashboard após login
      navigate("/dashboard", { replace: true });
    } catch (error) {
      // Erro 401 — credenciais inválidas
      if (error.response?.status === 401) {
        setErro("E-mail ou senha inválidos.");
      } else {
        // Erro de rede ou servidor offline
        setErro("Não foi possível conectar ao servidor. Tente novamente.");
      }
    } finally {
      setLoading(false);
    }
  };

  // ─── Render ───────────────────────────────────────────────────
  return (
    <div className="login-container">
      <div className="login-card">
        <div className="login-header">
          <h1 className="login-logo">Blux</h1>
          <p className="login-subtitle">Acesse sua conta</p>
        </div>

        <form className="login-form" onSubmit={handleSubmit} noValidate>
          <div className="login-field">
            <label htmlFor="email">E-mail</label>
            <input
              id="email"
              name="email"
              type="email"
              placeholder="seu@email.com"
              value={form.email}
              onChange={handleChange}
              disabled={loading}
              required
              autoFocus
            />
          </div>

          <div className="login-field">
            <label htmlFor="senha">Senha</label>
            <input
              id="senha"
              name="senha"
              type="password"
              placeholder="••••••••"
              value={form.senha}
              onChange={handleChange}
              disabled={loading}
              required
            />
          </div>

          {erro && (
            <div className="login-erro" role="alert">
              ⚠️ {erro}
            </div>
          )}

          <button
            type="submit"
            className="login-btn"
            disabled={loading || !form.email || !form.senha}
          >
            {loading ? "Entrando..." : "Entrar"}
          </button>
        </form>
      </div>
    </div>
  );
}

export default Login;
