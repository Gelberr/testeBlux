// src/pages/Admin/AdminUsuarios/components/TabelaUsuarios.jsx

import "./TabelaUsuarios.css";

function TabelaUsuarios({ usuarios, loading, onEditar, onDeletar }) {
  if (loading) return <p className="tu-mensagem">Carregando...</p>;

  if (!usuarios.length)
    return <p className="tu-mensagem">Nenhum usuário encontrado.</p>;

  return (
    <div className="tu-wrapper">
      <table className="tu-tabela">
        <thead>
          <tr>
            <th>Nome</th>
            <th>Email</th>
            <th>Role</th>
            <th>Status</th>
            <th>Cadastro</th>
            <th className="tu-th-center">Ações</th>
          </tr>
        </thead>

        <tbody>
          {usuarios.map((u) => (
            <tr key={u.usuarioId}>
              <td>{u.usuarioNome}</td>
              <td>{u.usuarioEmail}</td>
              <td>
                <span
                  className={`tu-badge ${
                    u.usuarioRole === "Admin"
                      ? "tu-badge--ativo"
                      : "tu-badge--inativo"
                  }`}
                >
                  {u.usuarioRole}
                </span>
              </td>
              <td>
                <span
                  className={`tu-badge ${
                    u.usuarioStatus === "Ativo"
                      ? "tu-badge--ativo"
                      : "tu-badge--inativo"
                  }`}
                >
                  {u.usuarioStatus}
                </span>
              </td>
              <td className="tu-data">
                {new Date(u.usuarioDataCadastro).toLocaleDateString("pt-BR")}
              </td>
              <td>
                <div className="tu-acoes">
                  <button
                    onClick={() => onEditar(u)}
                    className="tu-btn tu-btn--editar"
                  >
                    Editar
                  </button>
                  <button
                    onClick={() => onDeletar(u.usuarioId)}
                    className="tu-btn tu-btn--excluir"
                  >
                    Excluir
                  </button>
                </div>
              </td>
            </tr>
          ))}
        </tbody>
      </table>
    </div>
  );
}

export default TabelaUsuarios;
