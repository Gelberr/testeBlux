// src/pages/Admin/AdminUsuarios/components/ModalEditarUsuario.jsx
import { useState } from "react";
import {
  alterarNome,
  alterarRole,
  alterarStatus,
} from "../../../services/usuarioService"; // ✅ imports corretos
import "./Modal.css";

function ModalEditarUsuario({ usuario, onClose, onSucesso }) {
  const [nome, setNome] = useState(usuario.usuarioNome);
  const [role, setRole] = useState(usuario.usuarioRole);
  const [status, setStatus] = useState(usuario.usuarioStatus);
  const [erro, setErro] = useState("");
  const [salvando, setSalvando] = useState(false);

  const handleSubmit = async (e) => {
    e.preventDefault();
    setErro("");
    setSalvando(true);
    try {
      const promises = [];

      if (nome !== usuario.usuarioNome)
        promises.push(alterarNome(usuario.usuarioId, nome)); // ✅
      if (role !== usuario.usuarioRole)
        promises.push(alterarRole(usuario.usuarioId, role)); // ✅
      if (status !== usuario.usuarioStatus)
        promises.push(alterarStatus(usuario.usuarioId, status)); // ✅

      await Promise.all(promises);
      onSucesso();
    } catch (err) {
      setErro(err.response?.data?.message ?? "Erro ao salvar alterações.");
    } finally {
      setSalvando(false);
    }
  };

  return (
    <div className="modal-overlay" onClick={onClose}>
      <div className="modal-box" onClick={(e) => e.stopPropagation()}>
        <div className="modal-header">
          <h2 className="modal-titulo">
            Editar Usuário{" "}
            <span className="modal-subtitulo">#{usuario.usuarioId}</span>
          </h2>
          <button className="modal-fechar" onClick={onClose}>
            ✕
          </button>
        </div>

        <form onSubmit={handleSubmit} className="modal-form">
          <div className="modal-campo">
            <label>Nome</label>
            <input
              placeholder="Nome completo"
              value={nome}
              onChange={(e) => setNome(e.target.value)}
              required
            />
          </div>

          <div className="modal-campo">
            <label>Email</label>
            <input
              value={usuario.usuarioEmail}
              disabled
              className="modal-input--disabled"
            />
          </div>

          <div className="modal-campo">
            <label>Perfil</label>
            <select value={role} onChange={(e) => setRole(e.target.value)}>
              <option value="User">User</option>
              <option value="Admin">Admin</option>
            </select>
          </div>

          <div className="modal-campo">
            <label>Status</label>
            <select value={status} onChange={(e) => setStatus(e.target.value)}>
              <option value="Ativo">Ativo</option>
              <option value="Inativo">Inativo</option>
            </select>
          </div>

          {erro && <p className="modal-erro">{erro}</p>}

          <div className="modal-acoes">
            <button
              type="button"
              className="modal-btn modal-btn--cancelar"
              onClick={onClose}
            >
              Cancelar
            </button>
            <button
              type="submit"
              className="modal-btn modal-btn--salvar"
              disabled={salvando}
            >
              {salvando ? "Salvando..." : "Salvar"}
            </button>
          </div>
        </form>
      </div>
    </div>
  );
}

export default ModalEditarUsuario;
