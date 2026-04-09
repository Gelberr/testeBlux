import { useCallback, useEffect, useState } from "react";
import EquipamentoModal from "../../components/Modals/EquipamentoModal";
import {
  ativarEquipamento,
  deletarEquipamento,
  getEquipamentos,
  manutencaoEquipamento,
  exportarEquipamentosPdf,
} from "../../services/equipamentoService";
import categoriaService from "../../services/categoriaService";

// ── Badge de status ────────────────────────────────────────────
const STATUS_BADGE = {
  Ativo: { label: "Ativo", classe: "badge badge-ativo" },
  Inativo: { label: "Inativo", classe: "badge badge-inativo" },
  Manutencao: { label: "Manutenção", classe: "badge badge-manutencao" },
};

function StatusBadge({ status }) {
  const config = STATUS_BADGE[status] ?? {
    label: status,
    classe: "badge badge-inativo",
  };
  return <span className={config.classe}>{config.label}</span>;
}

const PAGINA_INICIAL = 1;
const TAMANHO_PAGINA = 10;

export default function Equipamentos() {
  const [equipamentos, setEquipamentos] = useState([]);
  const [total, setTotal] = useState(0);
  const [totalPaginas, setTotalPaginas] = useState(1);
  const [pagina, setPagina] = useState(PAGINA_INICIAL);

  // Filtros
  const [busca, setBusca] = useState("");
  const [buscaInput, setBuscaInput] = useState("");
  const [filtroCategoriaId, setFiltroCategoriaId] = useState("");
  const [filtroStatus, setFiltroStatus] = useState("");
  const [categorias, setCategorias] = useState([]);

  // UI
  const [carregando, setCarregando] = useState(false);
  const [erro, setErro] = useState("");
  const [modalAberto, setModalAberto] = useState(false);
  const [equipamentoEditando, setEquipamentoEditando] = useState(null);
  const [confirmacao, setConfirmacao] = useState(null); // { tipo, equipamento }
  const [exportando, setExportando] = useState(false);

  // ── Carrega categorias para o filtro ──────────────────────────
  useEffect(() => {
    const carregar = async () => {
      try {
        const data = await categoriaService.listar();
        setCategorias(data);
      } catch {
        // silencioso — filtro de categoria apenas não aparece
      }
    };
    carregar();
  }, []);

  // ── Carrega equipamentos ───────────────────────────────────────
  const carregarEquipamentos = useCallback(async () => {
    setCarregando(true);
    setErro("");
    try {
      const data = await getEquipamentos({
        busca,
        categoriaId: filtroCategoriaId || null,
        status: filtroStatus !== "" ? filtroStatus : null,
        pagina,
        tamanhoPagina: TAMANHO_PAGINA,
      });
      setEquipamentos(data.dados);
      setTotal(data.total);
      setTotalPaginas(data.totalPaginas);
    } catch {
      setErro("Erro ao carregar equipamentos.");
    } finally {
      setCarregando(false);
    }
  }, [busca, filtroCategoriaId, filtroStatus, pagina]);

  useEffect(() => {
    carregarEquipamentos();
  }, [carregarEquipamentos]);

  // ── Busca com Enter ────────────────────────────────────────────
  const handleBusca = (e) => {
    e.preventDefault();
    setPagina(1);
    setBusca(buscaInput);
  };

  // ── Ações de status ────────────────────────────────────────────
  const handleConfirmar = async () => {
    if (!confirmacao) return;
    const { tipo, equipamento } = confirmacao;
    try {
      if (tipo === "excluir")
        await deletarEquipamento(equipamento.equipamentoId);
      if (tipo === "ativar") await ativarEquipamento(equipamento.equipamentoId);
      if (tipo === "manutencao")
        await manutencaoEquipamento(equipamento.equipamentoId);
      setConfirmacao(null);
      carregarEquipamentos();
    } catch (err) {
      setErro(
        err.response?.data?.mensagem ||
          "Erro ao executar ação. Tente novamente.",
      );
      setConfirmacao(null);
    }
  };

  // ── Modal ──────────────────────────────────────────────────────
  const abrirCriar = () => {
    setEquipamentoEditando(null);
    setModalAberto(true);
  };

  const abrirEditar = (eq) => {
    setEquipamentoEditando(eq);
    setModalAberto(true);
  };

  const fecharModal = () => {
    setModalAberto(false);
    setEquipamentoEditando(null);
  };

  const aoSalvar = () => {
    fecharModal();
    setPagina(1);
    carregarEquipamentos();
  };

  const handleExportarPdf = async () => {
    setExportando(true);
    try {
      await exportarEquipamentosPdf({
        busca,
        categoriaId: filtroCategoriaId || null,
        status: filtroStatus || null,
      });
    } catch {
      setErro("Erro ao exportar PDF. Tente novamente.");
    } finally {
      setExportando(false);
    }
  };
  return (
    <div className="page-container">
      {/* Cabeçalho */}
      <div className="page-header">
        <div>
          <h1 className="page-title">Equipamentos</h1>
          <p className="page-subtitle">
            {total} equipamento{total !== 1 ? "s" : ""} encontrado
            {total !== 1 ? "s" : ""}
          </p>
        </div>

        <div style={{ display: "flex", gap: "0.5rem" }}>
          <button
            className="btn btn-secondary"
            onClick={handleExportarPdf}
            disabled={exportando}
            title="Exportar lista atual como PDF"
          >
            {exportando ? "⏳ Exportando..." : "📄 Exportar PDF"}
          </button>

          <button className="btn btn-primary" onClick={abrirCriar}>
            + Novo Equipamento
          </button>
        </div>
      </div>

      {/* Filtros */}
      <div className="filtros-container">
        <form onSubmit={handleBusca} className="filtro-busca">
          <input
            type="text"
            placeholder="Buscar por nome, tipo ou nº de série..."
            value={buscaInput}
            onChange={(e) => setBuscaInput(e.target.value)}
          />
          <button type="submit" className="btn btn-secondary">
            Buscar
          </button>
        </form>

        <div className="filtro-selects">
          {/* Filtro por categoria */}
          <select
            value={filtroCategoriaId}
            onChange={(e) => {
              setFiltroCategoriaId(e.target.value);
              setPagina(1);
            }}
          >
            <option value="">Todas as categorias</option>
            {categorias.map((c) => (
              <option key={c.categoriaId} value={c.categoriaId}>
                {c.categoriaNome}
              </option>
            ))}
          </select>

          {/* Filtro por status */}
          <select
            value={filtroStatus}
            onChange={(e) => {
              setFiltroStatus(e.target.value);
              setPagina(1);
            }}
          >
            <option value="">Todos os status</option>
            <option value="Ativo">Ativo</option>
            <option value="Inativo">Inativo</option>
            <option value="Manutencao">Manutenção</option>
          </select>
        </div>
      </div>

      {/* Erro */}
      {erro && <div className="alert alert-danger">{erro}</div>}

      {/* Tabela */}
      <div className="table-container">
        {carregando ? (
          <div className="loading">Carregando...</div>
        ) : equipamentos.length === 0 ? (
          <div className="empty-state">Nenhum equipamento encontrado.</div>
        ) : (
          <table className="table">
            <thead>
              <tr>
                <th>Imagem</th>
                <th>Nome</th>
                <th>Tipo</th>
                <th>Nº de Série</th>
                <th>Categoria</th>
                <th>Status</th>
                <th>Aquisição</th>
                <th>Ações</th>
              </tr>
            </thead>
            <tbody>
              {equipamentos.map((eq) => (
                <tr key={eq.equipamentoId}>
                  {/* Imagem */}
                  <td>
                    {eq.equipamentoImagemUrl ? (
                      <img
                        src={eq.equipamentoImagemUrl}
                        alt={eq.equipamentoNome}
                        className="equipamento-thumb"
                        onError={(e) => (e.target.style.display = "none")}
                      />
                    ) : (
                      <div className="equipamento-thumb-placeholder">📦</div>
                    )}
                  </td>

                  <td>{eq.equipamentoNome}</td>
                  <td>{eq.equipamentoTipo}</td>
                  <td>
                    <code>{eq.equipamentoNumeroSerie}</code>
                  </td>
                  <td>{eq.categoriaNome ?? "—"}</td>
                  <td>
                    <StatusBadge status={eq.equipamentoStatus} />
                  </td>
                  <td>
                    {eq.equipamentoDataAquisicao
                      ? new Date(
                          eq.equipamentoDataAquisicao,
                        ).toLocaleDateString("pt-BR")
                      : "—"}
                  </td>

                  {/* Ações */}
                  <td>
                    <div className="acoes">
                      <button
                        className="btn btn-sm btn-secondary"
                        onClick={() => abrirEditar(eq)}
                        title="Editar"
                      >
                        ✏️
                      </button>

                      {eq.equipamentoStatus !== "Ativo" && (
                        <button
                          className="btn btn-sm btn-ativo"
                          onClick={() =>
                            setConfirmacao({ tipo: "ativar", equipamento: eq })
                          }
                          title="Ativar"
                        >
                          ✅
                        </button>
                      )}

                      {eq.equipamentoStatus !== "Manutencao" &&
                        eq.equipamentoStatus !== "Inativo" && (
                          <button
                            className="btn btn-sm btn-warning"
                            onClick={() =>
                              setConfirmacao({
                                tipo: "manutencao",
                                equipamento: eq,
                              })
                            }
                            title="Enviar para manutenção"
                          >
                            🔧
                          </button>
                        )}

                      {eq.equipamentoStatus !== "Inativo" && (
                        <button
                          className="btn btn-sm btn-danger"
                          onClick={() =>
                            setConfirmacao({
                              tipo: "excluir",
                              equipamento: eq,
                            })
                          }
                          title="Excluir"
                        >
                          🗑️
                        </button>
                      )}
                    </div>
                  </td>
                </tr>
              ))}
            </tbody>
          </table>
        )}
      </div>

      {/* Paginação */}
      {totalPaginas > 1 && (
        <div className="paginacao">
          <button
            className="btn btn-secondary"
            onClick={() => setPagina((p) => Math.max(1, p - 1))}
            disabled={pagina === 1}
          >
            ← Anterior
          </button>
          <span>
            Página {pagina} de {totalPaginas}
          </span>
          <button
            className="btn btn-secondary"
            onClick={() => setPagina((p) => Math.min(totalPaginas, p + 1))}
            disabled={pagina === totalPaginas}
          >
            Próxima →
          </button>
        </div>
      )}

      {/* Modal criar/editar */}
      {modalAberto && (
        <EquipamentoModal
          equipamento={equipamentoEditando}
          onClose={fecharModal}
          onSucesso={aoSalvar}
        />
      )}

      {/* Modal de confirmação */}
      {confirmacao && (
        <div className="modal-overlay" onClick={() => setConfirmacao(null)}>
          <div
            className="modal-content modal-sm"
            onClick={(e) => e.stopPropagation()}
          >
            <div className="modal-header">
              <h3>
                {confirmacao.tipo === "excluir" && "Excluir Equipamento"}
                {confirmacao.tipo === "ativar" && "Ativar Equipamento"}
                {confirmacao.tipo === "manutencao" && "Enviar para Manutenção"}
              </h3>
            </div>
            <div className="modal-body">
              <p>
                {confirmacao.tipo === "excluir" &&
                  `Deseja excluir "${confirmacao.equipamento.equipamentoNome}"? Esta ação não pode ser desfeita.`}
                {confirmacao.tipo === "ativar" &&
                  `Deseja ativar "${confirmacao.equipamento.equipamentoNome}"?`}
                {confirmacao.tipo === "manutencao" &&
                  `Deseja enviar "${confirmacao.equipamento.equipamentoNome}" para manutenção?`}
              </p>
            </div>
            <div className="modal-footer">
              <button
                className="btn btn-secondary"
                onClick={() => setConfirmacao(null)}
              >
                Cancelar
              </button>
              <button
                className={`btn ${
                  confirmacao.tipo === "excluir" ? "btn-danger" : "btn-primary"
                }`}
                onClick={handleConfirmar}
              >
                Confirmar
              </button>
            </div>
          </div>
        </div>
      )}
    </div>
  );
}
