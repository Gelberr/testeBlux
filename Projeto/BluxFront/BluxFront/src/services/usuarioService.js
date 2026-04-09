// usuarioService.js
import api from "./api";

// ─────────────────────────────────────────
// AUTENTICAÇÃO (AutenticacaoController)
// Rotas públicas — não exigem token JWT
// ─────────────────────────────────────────

export const cadastrar = async (dados) => {
  const response = await api.post("/Autenticacao/cadastrar", dados);
  return response.data;
};

export const login = async (dados) => {
  const response = await api.post("/Autenticacao/login", dados);
  return response.data;
};

// ─────────────────────────────────────────
// Requer: token JWT com role "Admin"
// ─────────────────────────────────────────

export const cadastrarAdmin = async (dados) => {
  const response = await api.post("/Autenticacao/cadastrar-admin", dados);
  return response.data;
};

// ─────────────────────────────────────────
// USUÁRIO LOGADO (UsuariosController)
// Requer: token JWT (qualquer role)
// ─────────────────────────────────────────

export const getMeuPerfil = async () => {
  const response = await api.get("/Usuarios/meu-perfil");
  return response.data;
};

export const atualizarPerfil = async (dados) => {
  const response = await api.put("/Usuarios/meu-perfil", dados);
  return response.data;
};

export const alterarSenha = async (dados) => {
  const response = await api.patch("/Usuarios/alterar-senha", dados);
  return response.data;
};

export const desativarMinhaConta = async () => {
  const response = await api.delete("/Usuarios/minha-conta");
  return response.data;
};

// ─────────────────────────────────────────
// ADMINISTRAÇÃO DE USUÁRIOS (AdminUsuariosController)
// Requer: token JWT com role "Admin"
// ─────────────────────────────────────────

export const listarUsuarios = async (pagina = 1, tamanhoPagina = 10) => {
  const response = await api.get("/AdminUsuarios/usuarios", {
    params: { pagina, tamanhoPagina },
  });
  return response.data;
};

export const buscarUsuario = async (id) => {
  const response = await api.get(`/AdminUsuarios/usuarios/${id}`);
  return response.data;
};

export const alterarRole = async (id, novaRole) => {
  const response = await api.patch(
    `/AdminUsuarios/usuarios/${id}/role`,
    novaRole,
  );
  return response.data;
};

export const alterarNome = async (id, novoNome) => {
  const response = await api.patch(`/AdminUsuarios/usuarios/${id}/nome`, {
    novoNome,
  });
  return response.data;
};

export const alterarStatus = async (id, novoStatus) => {
  const response = await api.patch(
    `/AdminUsuarios/usuarios/${id}/status`,
    novoStatus,
  );
  return response.data;
};

export const deletarUsuario = async (id) => {
  const response = await api.delete(`/AdminUsuarios/usuarios/${id}`);
  return response.data;
};
