import { useState } from 'react';
import { Link, useNavigate } from 'react-router-dom';
import useAuth from '../../context/useAuth';

export default function RegisterPage() {
  const { register } = useAuth();
  const navigate = useNavigate();
  const [form, setForm] = useState({ firstName: '', lastName: '', email: '', phoneNumber: '', address: '', password: '' });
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
      await register({ ...form, role: 'User' });
      navigate('/dashboard', { replace: true });
    } catch (e) {
      setError(e?.response?.data?.message || 'Registration failed');
    } finally {
      setLoading(false);
    }
  };

  return (
    <div className="page-shell center-shell">
      <form className="card auth-card" onSubmit={handleSubmit}>
        <h1>Register</h1>
        <div className="form-grid">
          <label className="field"><span>First name</span><input name="firstName" value={form.firstName} onChange={handleChange} required /></label>
          <label className="field"><span>Last name</span><input name="lastName" value={form.lastName} onChange={handleChange} required /></label>
          <label className="field"><span>Email</span><input name="email" type="email" value={form.email} onChange={handleChange} required /></label>
          <label className="field"><span>Phone number</span><input name="phoneNumber" value={form.phoneNumber} onChange={handleChange} /></label>
          <label className="field"><span>Address</span><input name="address" value={form.address} onChange={handleChange} /></label>
          <label className="field"><span>Password</span><input name="password" type="password" value={form.password} onChange={handleChange} required /></label>
        </div>
        <button className="button" type="submit" disabled={loading}>{loading ? 'Creating...' : 'Create account'}</button>
        {error && <p className="status error">{error}</p>}
        <p className="muted">Already have an account? <Link to="/login">Login</Link></p>
      </form>
    </div>
  );
}
