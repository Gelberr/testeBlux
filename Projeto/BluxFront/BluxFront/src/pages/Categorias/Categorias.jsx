import { useEffect, useState } from "react";
import categoriaService from "../../services/categoriaService";
import { useAuth } from "../../context/AuthContext";
import "./Categorias.css";

export default function Categorias() {
  const { user } = useAuth();
  const isAdmin = user?.role === "Admin";

  // ─── Estados ───────────────────────────────────────────
  const [categorias, setCategorias] = useState([]);
  const [loading, setLoading] = useState(true);
  const [erro, setErro] = useState(null);

  // Estado do modal (criar/editar)
  const [modalAberto, setModalAberto] = useState(false);
  const [categoriaEditando, setCategoriaEditando] = useState(null);
  const [nomeInput, setNomeInput] = useState("");
  const [salvando, setSalvando] = useState(false);
  const [erroModal, setErroModal] = useState(null);

  // Estado dos modais de confirmação
  const [confirmarDesativar, setConfirmarDesativar] = useState(null); // null ou categoria
  const [confirmarAtivar, setConfirmarAtivar] = useState(null); // ✅ novo

  // ─── Busca as categorias ao montar o componente ─────────
  useEffect(() => {
    carregarCategorias();
  }, []);

  const carregarCategorias = async () => {
    try {
      setLoading(true);
      setErro(null);
      const data = await categoriaService.listar();
      setCategorias(data);
    } catch (err) {
      setErro("Erro ao carregar categorias. Tente novamente.");
    } finally {
      setLoading(false);
    }
  };

  // ─── Abre modal para CRIAR ───────────────────────────────
  const abrirModalCriar = () => {
    setCategoriaEditando(null);
    setNomeInput("");
    setErroModal(null);
    setModalAberto(true);
  };

  // ─── Abre modal para EDITAR ──────────────────────────────
  const abrirModalEditar = (categoria) => {
    setCategoriaEditando(categoria);
    setNomeInput(categoria.categoriaNome);
    setErroModal(null);
    setModalAberto(true);
  };

  // ─── Fecha o modal de criar/editar ──────────────────────
  const fecharModal = () => {
    setModalAberto(false);
    setCategoriaEditando(null);
    setNomeInput("");
    setErroModal(null);
  };

  // ─── Salva (criar ou editar) ─────────────────────────────
  const salvar = async () => {
    if (!nomeInput.trim()) {
      setErroModal("O nome da categoria é obrigatório.");
      return;
    }

    try {
      setSalvando(true);
      setErroModal(null);

      if (categoriaEditando) {
        await categoriaService.atualizar(categoriaEditando.categoriaId, {
          CategoriaNome: nomeInput.trim(),
        });
      } else {
        await categoriaService.criar({
          CategoriaNome: nomeInput.trim(),
        });
      }

      fecharModal();
      carregarCategorias();
    } catch (err) {
      const msg = err.response?.data?.mensagem ?? "Erro ao salvar categoria.";
      setErroModal(msg);
    } finally {
      setSalvando(false);
    }
  };

  // ─── Desativa (soft delete) ──────────────────────────────
  const desativar = async () => {
    if (!confirmarDesativar) return;

    try {
      await categoriaService.desativar(confirmarDesativar.categoriaId);
      setConfirmarDesativar(null);
      carregarCategorias();
    } catch (err) {
      const msg =
        err.response?.data?.mensagem ?? "Erro ao desativar categoria.";
      alert(msg);
    }
  };

  // ─── Ativa ───────────────────────────────────────────────
  // ✅ novo
  const ativar = async () => {
    if (!confirmarAtivar) return;

    try {
      await categoriaService.ativar(confirmarAtivar.categoriaId);
      setConfirmarAtivar(null);
      carregarCategorias();
    } catch (err) {
      const msg = err.response?.data?.mensagem ?? "Erro ao ativar categoria.";
      alert(msg);
    }
  };

  // ─── Render ──────────────────────────────────────────────
  return (
    <div className="categorias-container">
      {/* Cabeçalho */}
      <div className="categorias-header">
        <h1>Categorias</h1>
        {isAdmin && (
          <button className="btn-primary" onClick={abrirModalCriar}>
            + Nova Categoria
          </button>
        )}
      </div>

      {/* Feedback de carregamento / erro */}
      {loading && <p className="loading-text">Carregando...</p>}
      {erro && <p className="erro-text">{erro}</p>}

      {/* Tabela */}
      {!loading && !erro && (
        <div className="tabela-wrapper">
          <table className="tabela">
            <thead>
              <tr>
                <th>#</th>
                <th>Nome</th>
                <th>Equipamentos</th>
                <th>Status</th>
                {isAdmin && <th>Ações</th>}
              </tr>
            </thead>
            <tbody>
              {categorias.length === 0 ? (
                <tr>
                  <td colSpan={isAdmin ? 5 : 4} className="tabela-vazia">
                    Nenhuma categoria encontrada.
                  </td>
                </tr>
              ) : (
                categorias.map((cat) => (
                  <tr key={cat.categoriaId}>
                    <td>{cat.categoriaId}</td>
                    <td>{cat.categoriaNome}</td>
                    <td>{cat.totalEquipamentos}</td>
                    <td>
                      <span
                        className={`badge ${
                          cat.categoriaStatus === "Ativo"
                            ? "badge-ativo"
                            : "badge-inativo"
                        }`}
                      >
                        {cat.categoriaStatus}
                      </span>
                    </td>
                    {isAdmin && (
                      <td className="acoes">
                        <button
                          className="btn-editar"
                          onClick={() => abrirModalEditar(cat)}
                        >
                          Editar
                        </button>

                        {/* ✅ Botão Ativar ou Desativar conforme o status */}
                        {cat.categoriaStatus === "Ativo" ? (
                          <button
                            className="btn-desativar"
                            onClick={() => setConfirmarDesativar(cat)}
                          >
                            Desativar
                          </button>
                        ) : (
                          <button
                            className="btn-ativar"
                            onClick={() => setConfirmarAtivar(cat)}
                          >
                            Ativar
                          </button>
                        )}
                      </td>
                    )}
                  </tr>
                ))
              )}
            </tbody>
          </table>
        </div>
      )}

      {/* ── Modal Criar / Editar ── */}
      {modalAberto && (
        <div className="modal-overlay" onClick={fecharModal}>
          <div className="modal" onClick={(e) => e.stopPropagation()}>
            <h2>{categoriaEditando ? "Editar Categoria" : "Nova Categoria"}</h2>

            <label>Nome</label>
            <input
              type="text"
              value={nomeInput}
              onChange={(e) => setNomeInput(e.target.value)}
              onKeyDown={(e) => e.key === "Enter" && salvar()}
              placeholder="Ex: Impressoras"
              autoFocus
            />

            {erroModal && <p className="erro-text">{erroModal}</p>}

            <div className="modal-acoes">
              <button className="btn-cancelar" onClick={fecharModal}>
                Cancelar
              </button>
              <button
                className="btn-primary"
                onClick={salvar}
                disabled={salvando}
              >
                {salvando ? "Salvando..." : "Salvar"}
              </button>
            </div>
          </div>
        </div>
      )}

      {/* ── Modal Confirmar Desativar ── */}
      {confirmarDesativar && (
        <div
          className="modal-overlay"
          onClick={() => setConfirmarDesativar(null)}
        >
          <div className="modal" onClick={(e) => e.stopPropagation()}>
            <h2>Desativar Categoria</h2>
            <p>
              Tem certeza que deseja desativar a categoria{" "}
              <strong>{confirmarDesativar.categoriaNome}</strong>?
            </p>
            <div className="modal-acoes">
              <button
                className="btn-cancelar"
                onClick={() => setConfirmarDesativar(null)}
              >
                Cancelar
              </button>
              <button className="btn-desativar" onClick={desativar}>
                Confirmar
              </button>
            </div>
          </div>
        </div>
      )}

      {/* ── Modal Confirmar Ativar ── */}
      {/* ✅ novo */}
      {confirmarAtivar && (
        <div className="modal-overlay" onClick={() => setConfirmarAtivar(null)}>
          <div className="modal" onClick={(e) => e.stopPropagation()}>
            <h2>Ativar Categoria</h2>
            <p>
              Tem certeza que deseja ativar a categoria{" "}
              <strong>{confirmarAtivar.categoriaNome}</strong>?
            </p>
            <div className="modal-acoes">
              <button
                className="btn-cancelar"
                onClick={() => setConfirmarAtivar(null)}
              >
                Cancelar
              </button>
              <button className="btn-ativar" onClick={ativar}>
                Confirmar
              </button>
            </div>
          </div>
        </div>
      )}
    </div>
  );
}
