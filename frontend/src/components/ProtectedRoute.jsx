import { Navigate, useLocation } from 'react-router-dom';
import Loading from './Loading';
import useAuth from '../context/useAuth';

export default function ProtectedRoute({ children, allowedRoles }) {
  const { user, loading } = useAuth();
  const location = useLocation();

  if (loading) {
    return <Loading />;
  }

  if (!user) {
    return <Navigate to="/login" replace state={{ from: location }} />;
  }

  if (allowedRoles && Array.isArray(allowedRoles) && allowedRoles.length > 0) {
    const roles = user?.roles ?? [];
    const allowed = roles.some((r) => allowedRoles.includes(r));
    if (!allowed) {
      return <Navigate to="/" replace />;
    }
  }

  return children;
}
