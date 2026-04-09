import api from "./api";

const BASE_URL = "/Equipamentos";

// ── Listagem paginada com filtros ──────────────────────────────
export const getEquipamentos = async ({
  categoriaId = null,
  status = null,
  busca = "",
  pagina = 1,
  tamanhoPagina = 10,
} = {}) => {
  const params = { pagina, tamanhoPagina };

  if (categoriaId) params.categoriaId = categoriaId;
  if (status !== null && status !== "") params.status = status;
  if (busca.trim()) params.busca = busca.trim();

  const response = await api.get(BASE_URL, { params });
  return response.data;
};

// ── Buscar por ID ──────────────────────────────────────────────
export const getEquipamentoPorId = async (id) => {
  const response = await api.get(`${BASE_URL}/${id}`);
  return response.data;
};

// ── Criar ──────────────────────────────────────────────────────
export const criarEquipamento = async (dados) => {
  const response = await api.post(BASE_URL, dados);
  return response.data;
};

// ── Editar ─────────────────────────────────────────────────────
export const editarEquipamento = async (id, dados) => {
  const response = await api.put(`${BASE_URL}/${id}`, dados);
  return response.data;
};

// ── Soft Delete ────────────────────────────────────────────────
export const deletarEquipamento = async (id) => {
  const response = await api.delete(`${BASE_URL}/${id}`);
  return response.data;
};

// ── Ativar ─────────────────────────────────────────────────────
export const ativarEquipamento = async (id) => {
  const response = await api.put(`${BASE_URL}/${id}/Ativar`);
  return response.data;
};

// ── Enviar para Manutenção ─────────────────────────────────────
export const manutencaoEquipamento = async (id) => {
  const response = await api.put(`${BASE_URL}/${id}/Manutencao`);
  return response.data;
};

export async function exportarEquipamentosPdf(filtros = {}) {
  const response = await api.get(`${BASE_URL}/Exportar`, {
    // 👈 consistente com o padrão
    params: {
      formato: "pdf", // 👈 sempre PDF, o backend pode usar isso para decidir o tipo de resposta
      busca: filtros.busca || null,
      categoriaId: filtros.categoriaId || null,
      status: filtros.status || null,
    },
    responseType: "blob",
  });

  const url = window.URL.createObjectURL(new Blob([response.data]));
  const link = document.createElement("a");
  link.href = url;
  link.setAttribute("download", "equipamentos.pdf");
  document.body.appendChild(link);
  link.click();
  link.remove();
  window.URL.revokeObjectURL(url);
}
