// src/pages/Admin/AdminUsuarios/components/ModalCriarUsuario.jsx
import { useState } from "react";
import { cadastrar, cadastrarAdmin } from "../../../services/usuarioService"; // ✅ imports corretos
import "./Modal.css";

function ModalCriarUsuario({ onClose, onSucesso }) {
  const [form, setForm] = useState({
    nome: "",
    email: "",
    senha: "",
    role: "User",
  });
  const [erro, setErro] = useState("");
  const [salvando, setSalvando] = useState(false);

  const handleChange = (e) =>
    setForm((f) => ({ ...f, [e.target.name]: e.target.value }));

  const handleSubmit = async (e) => {
    e.preventDefault();
    setErro("");
    setSalvando(true);
    try {
      // ✅ Usa cadastrarAdmin se role for "Admin", senão cadastrar normal
      if (form.role === "Admin") {
        await cadastrarAdmin(form);
      } else {
        await cadastrar(form);
      }
      onSucesso();
    } catch (err) {
      setErro(err.response?.data?.message ?? "Erro ao criar usuário.");
    } finally {
      setSalvando(false);
    }
  };

  return (
    <div className="modal-overlay" onClick={onClose}>
      <div className="modal-box" onClick={(e) => e.stopPropagation()}>
        <div className="modal-header">
          <h2 className="modal-titulo">Novo Usuário</h2>
          <button className="modal-fechar" onClick={onClose}>
            ✕
          </button>
        </div>

        <form onSubmit={handleSubmit} className="modal-form">
          <div className="modal-campo">
            <label>Nome</label>
            <input
              name="nome"
              placeholder="Nome completo"
              value={form.nome}
              onChange={handleChange}
              required
            />
          </div>

          <div className="modal-campo">
            <label>Email</label>
            <input
              name="email"
              type="email"
              placeholder="email@exemplo.com"
              value={form.email}
              onChange={handleChange}
              required
            />
          </div>

          <div className="modal-campo">
            <label>Senha</label>
            <input
              name="senha"
              type="password"
              placeholder="••••••••"
              value={form.senha}
              onChange={handleChange}
              required
            />
          </div>

          <div className="modal-campo">
            <label>Perfil</label>
            <select name="role" value={form.role} onChange={handleChange}>
              <option value="User">User</option>
              <option value="Admin">Admin</option>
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
              {salvando ? "Salvando..." : "Criar"}
            </button>
          </div>
        </form>
      </div>
    </div>
  );
}

export default ModalCriarUsuario;
