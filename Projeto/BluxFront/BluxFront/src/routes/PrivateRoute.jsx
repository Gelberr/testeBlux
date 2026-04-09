// src/routes/PrivateRoute.jsx
import { Navigate, Outlet } from "react-router-dom";
import { useAuth } from "../context/AuthContext";

// allowedRoles → array de roles permitidas, ex: ["Admin"] ou ["Admin", "User"]
// Se não passar allowedRoles, qualquer usuário autenticado passa
function PrivateRoute({ allowedRoles }) {
  const { user, loading } = useAuth();

  if (loading) return null; // AuthContext ainda carregando

  // Não autenticado → redireciona para login
  if (!user) return <Navigate to="/login" replace />;

  // Role não permitida → redireciona para 403
  if (allowedRoles && !allowedRoles.includes(user.role))
    return <Navigate to="/403" replace />;

  return <Outlet />;
}

export default PrivateRoute;
