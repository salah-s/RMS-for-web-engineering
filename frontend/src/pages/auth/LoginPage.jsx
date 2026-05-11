import { useState } from 'react';
import { Link, useLocation, useNavigate } from 'react-router-dom';
import useAuth from '../../context/useAuth';

export default function LoginPage() {
  const { login } = useAuth();
  const navigate = useNavigate();
  const location = useLocation();
  const [form, setForm] = useState({ email: '', password: '' });
  const [error, setError] = useState('');
  const [loading, setLoading] = useState(false);

  const handleChange = (event) => {
    setForm((current) => ({ ...current, [event.target.name]: event.target.value }));
  };

  const handleSubmit = async (event) => {
    event.preventDefault();
    setLoading(true);
    setError('');
    try {
      await login(form);
      navigate(location.state?.from?.pathname || '/dashboard', { replace: true });
    } catch (e) {
      setError(e?.response?.data?.message || 'Login failed');
    } finally {
      setLoading(false);
    }
  };

  return (
    <div className="page-shell center-shell">
      <form className="card auth-card" onSubmit={handleSubmit}>
        <h1>Login</h1>
        <label className="field"><span>Email</span><input name="email" type="email" value={form.email} onChange={handleChange} /></label>
        <label className="field"><span>Password</span><input name="password" type="password" value={form.password} onChange={handleChange} /></label>
        <button className="button" type="submit" disabled={loading}>{loading ? 'Signing in...' : 'Login'}</button>
        {error && <p className="status error">{error}</p>}
        <p className="muted">No account yet? <Link to="/register">Register here</Link></p>
      </form>
    </div>
  );
}
