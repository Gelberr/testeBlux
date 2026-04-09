// src/components/Sidebar/Sidebar.jsx
import { NavLink } from "react-router-dom";
import { useAuth } from "../../context/AuthContext";
import "./Sidebar.css";

const menuItems = [
  { path: "/dashboard", label: "Dashboard", icon: "📊" },
  { path: "/equipamentos", label: "Equipamentos", icon: "🖥️" },
  { path: "/categorias", label: "Categorias", icon: "🗂️" },
  { path: "/admin/usuarios", label: "Usuários", icon: "👥", role: "Admin" },
];

function Sidebar() {
  const { user } = useAuth(); // ✅ nome correto

  const itensVisiveis = menuItems.filter(
    (item) => !item.role || item.role === user?.role, // ✅
  );

  return (
    <aside className="sidebar">
      <div className="sidebar-logo">
        <span>🔐 Blux</span>
      </div>

      <nav className="sidebar-nav">
        {itensVisiveis.map((item) => (
          <NavLink
            key={item.path}
            to={item.path}
            title={item.label}
            className={({ isActive }) =>
              isActive ? "nav-item active" : "nav-item"
            }
          >
            <span className="nav-icon">{item.icon}</span>
            <span className="nav-label">{item.label}</span>
          </NavLink>
        ))}
      </nav>
    </aside>
  );
}

export default Sidebar;
