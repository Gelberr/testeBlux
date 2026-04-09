import api from "./api";

const authService = {
  // POST /auth/login
  login: async (UsuarioEmail, UsuarioSenha) => {
    const response = await api.post("/Autenticacao/login", {
      UsuarioEmail,
      UsuarioSenha,
    });
    return response.data; // ← retorna { token, user }
  },

  // POST /auth/logout (se sua API tiver)
  logout: async () => {
    await api.post("/auth/logout");
  },
};

export default authService;
