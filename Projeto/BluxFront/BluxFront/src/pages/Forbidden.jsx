// src/pages/Forbidden.jsx
import { useNavigate } from "react-router-dom";

function Forbidden() {
  const navigate = useNavigate();

  return (
    <div style={{ textAlign: "center", marginTop: "10vh" }}>
      <h1 style={{ fontSize: "5rem", margin: 0 }}>403</h1>
      <h2>Acesso negado</h2>
      <p>Você não tem permissão para acessar esta página.</p>
      <button onClick={() => navigate("/dashboard")}>
        Voltar ao Dashboard
      </button>
    </div>
  );
}

export default Forbidden;
