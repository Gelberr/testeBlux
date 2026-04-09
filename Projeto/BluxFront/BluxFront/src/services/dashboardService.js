import api from "./api";

// ─────────────────────────────────────────────────────────────
// Busca TODOS os equipamentos paginados e retorna como array
// Usado apenas para calcular os totais de status (Ativo, Inativo, Manutencao)
// O backend limita tamanhoPagina a 50, então buscamos em paralelo
// ─────────────────────────────────────────────────────────────
const fetchTodosEquipamentos = async () => {
  const TAMANHO_PAGINA = 50;

  const primeiraPagina = await api.get("/equipamentos", {
    params: { pagina: 1, tamanhoPagina: TAMANHO_PAGINA },
  });

  const { totalPaginas, dados: dadosPrimeiraPagina } = primeiraPagina.data;

  if (totalPaginas <= 1) return dadosPrimeiraPagina;

  const paginasRestantes = Array.from(
    { length: totalPaginas - 1 },
    (_, i) => i + 2,
  );

  const respostas = await Promise.all(
    paginasRestantes.map((pagina) =>
      api.get("/equipamentos", {
        params: { pagina, tamanhoPagina: TAMANHO_PAGINA },
      }),
    ),
  );

  return [...dadosPrimeiraPagina, ...respostas.flatMap((r) => r.data.dados)];
};

// ─────────────────────────────────────────────────────────────
// Busca todas as categorias ativas
// O endpoint já retorna "totalEquipamentos" por categoria,
// então usamos isso direto para o gráfico — sem processar
// a lista de equipamentos para isso
// ─────────────────────────────────────────────────────────────
const fetchCategorias = async () => {
  const response = await api.get("/categorias");
  return response.data; // CategoriaRespostaDTO[]
};

// ─────────────────────────────────────────────────────────────
// Função principal exportada para o Dashboard.jsx
// ─────────────────────────────────────────────────────────────
export const getDashboardStats = async () => {
  // Busca equipamentos e categorias em paralelo
  const [equipamentos, categorias] = await Promise.all([
    fetchTodosEquipamentos(),
    fetchCategorias(),
  ]);

  // ── Totais por status ─────────────────────────────────────

  const total = equipamentos.length;

  const ativos = equipamentos.filter(
    (e) => e.equipamentoStatus === "Ativo",
  ).length;

  const inativos = equipamentos.filter(
    (e) => e.equipamentoStatus === "Inativo",
  ).length;

  const emManutencao = equipamentos.filter(
    (e) => e.equipamentoStatus === "Manutencao",
  ).length;

  // ── Dados para o gráfico de categorias ───────────────────
  // Usa o totalEquipamentos já calculado pelo backend
  // Filtra categorias sem equipamentos para não poluir o gráfico
  const porCategoria = categorias
    .filter((c) => c.totalEquipamentos > 0)
    .map((c) => ({
      categoria: c.categoriaNome,
      quantidade: c.totalEquipamentos,
    }));

  // ── Total de categorias ───────────────────────────────────
  const totalCategorias = categorias.length;

  return {
    total,
    ativos,
    inativos,
    emManutencao,
    categorias: totalCategorias,
    porCategoria,
  };
};
