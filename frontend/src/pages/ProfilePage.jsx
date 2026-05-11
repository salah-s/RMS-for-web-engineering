import { useState, useEffect } from 'react';
import useAuth from '../context/useAuth';
import authService from '../services/authService';

export default function ProfilePage() {
  const { user, setUser } = useAuth();
  const [form, setForm] = useState({ firstName: '', lastName: '', phoneNumber: '', address: '' });
  const [loading, setLoading] = useState(false);
  const [saving, setSaving] = useState(false);
  const [error, setError] = useState('');
  const [success, setSuccess] = useState('');
  const [requestedRole, setRequestedRole] = useState('');
  const [requesting, setRequesting] = useState(false);

  useEffect(() => {
    if (user) {
      setForm({
        firstName: user.firstName ?? '',
        lastName: user.lastName ?? '',
        phoneNumber: user.phoneNumber ?? '',
        address: user.address ?? ''
      });
    }
  }, [user]);

  const handleChange = (event) => {
    const { name, value } = event.target;
    setForm((current) => ({ ...current, [name]: value }));
  };

  const handleUpdateProfile = async (event) => {
    event.preventDefault();
    setSaving(true);
    setError('');
    setSuccess('');
    try {
      const result = await authService.updateProfile(form);
      setUser(result?.user ?? result);
      setSuccess('Profile updated successfully.');
    } catch (e) {
      setError(e?.response?.data?.message || 'Failed to update profile');
    } finally {
      setSaving(false);
    }
  };

  const handleRequestRole = async () => {
    if (!requestedRole) {
      setError('Please select a role to request');
      return;
    }
    setRequesting(true);
    setError('');
    setSuccess('');
    try {
      await authService.requestRole(requestedRole);
      setSuccess(`Role request for "${requestedRole}" submitted. An admin will review your request.`);
      setRequestedRole('');
    } catch (e) {
      setError(e?.response?.data?.message || 'Failed to request role');
    } finally {
      setRequesting(false);
    }
  };

  const roles = user?.roles ?? [];
  const primaryRole = roles[0] ?? 'User';

  return (
    <div className="page-shell">
      <section className="hero-strip">
        <div>
          <p className="eyebrow">Restaurant Management System</p>
          <h1>My Profile</h1>
          <p>Manage your profile and request role promotions.</p>
        </div>
      </section>

      <section className="grid two-col">
        <div className="card">
          <h2>Profile Information</h2>
          <form onSubmit={handleUpdateProfile}>
            <div className="form-grid">
              <label className="field">
                <span>First name</span>
                <input name="firstName" value={form.firstName} onChange={handleChange} />
              </label>
              <label className="field">
                <span>Last name</span>
                <input name="lastName" value={form.lastName} onChange={handleChange} />
              </label>
              <label className="field">
                <span>Email</span>
                <input type="email" disabled value={user?.email ?? ''} />
              </label>
              <label className="field">
                <span>Phone number</span>
                <input name="phoneNumber" value={form.phoneNumber} onChange={handleChange} />
              </label>
              <label className="field">
                <span>Address</span>
                <input name="address" value={form.address} onChange={handleChange} />
              </label>
              <label className="field">
                <span>Current role</span>
                <input type="text" disabled value={primaryRole} />
              </label>
            </div>
            <div className="button-row">
              <button className="button" type="submit" disabled={saving}>
                {saving ? 'Saving...' : 'Update profile'}
              </button>
            </div>
            {error && <p className="status error">{error}</p>}
            {success && <p className="status success">{success}</p>}
          </form>
        </div>

        <div className="card">
          <h2>Request Role Promotion</h2>
          {primaryRole === 'Admin' ? (
            <p className="muted">You already have Admin access. No further role requests available.</p>
          ) : (
            <>
              <p>Request a promotion to an elevated role. Your request will be reviewed by an administrator.</p>
              <div className="form-grid">
                <label className="field">
                  <span>Request role</span>
                  <select value={requestedRole} onChange={(e) => setRequestedRole(e.target.value)}>
                    <option value="">-- Select a role --</option>
                    {primaryRole === 'User' && <option value="Employee">Employee</option>}
                  </select>
                </label>
              </div>
              <div className="button-row">
                <button
                  className="button"
                  onClick={handleRequestRole}
                  disabled={requesting || !requestedRole}
                >
                  {requesting ? 'Submitting...' : 'Submit request'}
                </button>
              </div>
              {error && <p className="status error">{error}</p>}
              {success && <p className="status success">{success}</p>}
            </>
          )}
        </div>
      </section>
    </div>
  );
}
