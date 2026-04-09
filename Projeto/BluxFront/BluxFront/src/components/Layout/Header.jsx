// src/components/Header/Header.jsx
import { useAuth } from "../../context/AuthContext";
import { useNavigate } from "react-router-dom";
import "./Header.css";

function Header() {
  const { user, logout, isAdmin } = useAuth();
  const navigate = useNavigate();

  const handleLogout = () => {
    logout();
    navigate("/login");
  };

  return (
    <header className="header">
      <div className="header-title">
        Bem-vindo{user?.name && `, ${user.name.split(" ")[0]}`}!
      </div>

      <div className="header-actions">
        {/* Badge de role — visual diferente para Admin */}
        <span className={`header-role ${isAdmin ? "role-admin" : "role-user"}`}>
          {isAdmin ? "⚙️ Admin" : "👤 Usuário"}
        </span>

        <span className="header-user">{user?.email || "Usuário"}</span>

        <button className="btn-logout" onClick={handleLogout}>
          Sair
        </button>
      </div>
    </header>
  );
}

export default Header;
