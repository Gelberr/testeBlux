// src/pages/Admin/AdminUsuarios/index.jsx
import { useEffect, useState } from "react";
import { listarUsuarios, deletarUsuario } from "../../services/usuarioService"; // ✅
import TabelaUsuarios from "./components/TabelaUsuarios";
import ModalCriarUsuario from "./components/ModalCriarUsuario";
import ModalEditarUsuario from "./components/ModalEditarUsuario";
import "./AdminUsuarios.css";

function AdminUsuarios() {
  const [usuarios, setUsuarios] = useState([]);
  const [pagina, setPagina] = useState(1);
  const [totalPaginas, setTotalPaginas] = useState(1);
  const [loading, setLoading] = useState(false);
  const [modalCriarAberto, setModalCriarAberto] = useState(false);
  const [usuarioEditar, setUsuarioEditar] = useState(null);

  const carregarUsuarios = async (paginaAtual = pagina) => {
    setLoading(true);
    try {
      const data = await listarUsuarios(paginaAtual, 10); // ✅
      setUsuarios(data.dados);
      setTotalPaginas(data.totalPaginas);
    } catch (err) {
      console.error("Erro ao carregar usuários:", err);
    } finally {
      setLoading(false);
    }
  };

  useEffect(() => {
    carregarUsuarios(pagina);
  }, [pagina]);

  const handleDeletar = async (id) => {
    if (!window.confirm("Deseja realmente excluir este usuário?")) return;
    try {
      await deletarUsuario(id); // ✅
      carregarUsuarios(pagina);
    } catch (err) {
      console.error("Erro ao deletar:", err);
    }
  };

  return (
    <div className="au-container">
      <div className="au-header">
        <h1 className="au-titulo">Gerenciar Usuários</h1>
        <button
          className="au-btn-novo"
          onClick={() => setModalCriarAberto(true)}
        >
          + Novo Usuário
        </button>
      </div>

      <TabelaUsuarios
        usuarios={usuarios}
        loading={loading}
        onEditar={(u) => setUsuarioEditar(u)}
        onDeletar={handleDeletar}
      />

      <div className="au-paginacao">
        <button
          className="au-btn-pagina"
          disabled={pagina === 1}
          onClick={() => setPagina((p) => p - 1)}
        >
          ← Anterior
        </button>

        <span className="au-pagina-info">
          {pagina} / {totalPaginas}
        </span>

        <button
          className="au-btn-pagina"
          disabled={pagina === totalPaginas}
          onClick={() => setPagina((p) => p + 1)}
        >
          Próxima →
        </button>
      </div>

      {modalCriarAberto && (
        <ModalCriarUsuario
          onClose={() => setModalCriarAberto(false)}
          onSucesso={() => {
            setModalCriarAberto(false);
            carregarUsuarios(pagina);
          }}
        />
      )}

      {usuarioEditar && (
        <ModalEditarUsuario
          usuario={usuarioEditar}
          onClose={() => setUsuarioEditar(null)}
          onSucesso={() => {
            setUsuarioEditar(null);
            carregarUsuarios(pagina);
          }}
        />
      )}
    </div>
  );
}

export default AdminUsuarios;
