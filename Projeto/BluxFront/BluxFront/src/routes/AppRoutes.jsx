// src/routes/AppRoutes.jsx
import { Routes, Route, Navigate } from "react-router-dom";
import { useAuth } from "../context/AuthContext";
import PrivateRoute from "./PrivateRoute";
import Layout from "../components/Layout/Layout";
import Login from "../pages/Login";
import Dashboard from "../pages/Dashboard/Dashboard";
import Equipamentos from "../pages/Equipamentos/Equipamentos";
import Categorias from "../pages/Categorias/Categorias";
import AdminUsuarios from "../pages/AdminUsuarios/index"; // 🆕 página admin
import NotFound from "../pages/NotFound";
import Forbidden from "../pages/Forbidden"; // 🆕 página 403

function AppRoutes() {
  const { loading } = useAuth();

  if (loading) return <div className="loading-screen">Carregando...</div>;

  return (
    <Routes>
      {/* ── Pública ─────────────────────────────────────────── */}
      <Route path="/login" element={<Login />} />

      {/* ── Privadas: Admin + User (qualquer autenticado) ────── */}
      <Route element={<PrivateRoute />}>
        <Route element={<Layout />}>
          <Route path="/" element={<Navigate to="/dashboard" replace />} />
          <Route path="/dashboard" element={<Dashboard />} />
          <Route path="/equipamentos" element={<Equipamentos />} />
          <Route path="/categorias" element={<Categorias />} />
        </Route>
      </Route>

      {/* ── Privadas: somente Admin ───────────────────────────── */}
      <Route element={<PrivateRoute allowedRoles={["Admin"]} />}>
        <Route element={<Layout />}>
          <Route path="/admin/usuarios" element={<AdminUsuarios />} />
        </Route>
      </Route>

      {/* ── Erros ────────────────────────────────────────────── */}
      <Route path="/403" element={<Forbidden />} />
      <Route path="*" element={<NotFound />} />
    </Routes>
  );
}

export default AppRoutes;
