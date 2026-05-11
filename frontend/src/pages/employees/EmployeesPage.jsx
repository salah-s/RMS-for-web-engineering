import { useState, useEffect } from 'react';
import employeeService from '../../services/employeeService';
import restaurantService from '../../services/restaurantService';
import userService from '../../services/userService';
import Loading from '../../components/Loading';

export default function EmployeesPage() {
  const [employees, setEmployees] = useState([]);
  const [restaurants, setRestaurants] = useState([]);
  const [users, setUsers] = useState([]);
  const [loading, setLoading] = useState(true);
  const [saving, setSaving] = useState(false);
  const [editingId, setEditingId] = useState(null);
  const [error, setError] = useState('');
  const [success, setSuccess] = useState('');

  const [form, setForm] = useState({
    userId: '',
    restaurantId: '',
    department: '',
    position: '',
    salary: '',
    contactNumber: ''
  });

  const loadData = async () => {
    setLoading(true);
    try {
      const [employeesData, restaurantsData, usersData] = await Promise.all([
        employeeService.getAll(),
        restaurantService.getAll(),
        userService.getAll()
      ]);
      setEmployees(employeesData);
      setRestaurants(restaurantsData);
      setUsers(usersData);
    } catch (e) {
      setError(e?.response?.data?.message || 'Failed to load data');
    } finally {
      setLoading(false);
    }
  };

  useEffect(() => {
    loadData();
  }, []);

  const handleChange = (e) => {
    const { name, value } = e.target;
    setForm((current) => ({ ...current, [name]: value }));
  };

  const handleSubmit = async (e) => {
    e.preventDefault();
    if (!form.userId || !form.restaurantId || !form.department || !form.position || !form.salary) {
      setError('User, Restaurant, Department, Position, and Salary are required');
      return;
    }

    setSaving(true);
    setError('');
    setSuccess('');

    try {
      if (editingId) {
        await employeeService.update(editingId, {
          userId: form.userId,
          restaurantId: Number(form.restaurantId),
          department: form.department,
          position: form.position,
          salary: Number(form.salary),
          contactNumber: form.contactNumber
        });
        setSuccess('Employee updated successfully.');
      } else {
        await employeeService.create({
          userId: form.userId,
          restaurantId: Number(form.restaurantId),
          department: form.department,
          position: form.position,
          salary: Number(form.salary),
          contactNumber: form.contactNumber
        });
        setSuccess('Employee created successfully.');
      }
      setForm({ userId: '', restaurantId: '', department: '', position: '', salary: '', contactNumber: '' });
      setEditingId(null);
      await loadData();
    } catch (e) {
      setError(e?.response?.data?.message || 'Save failed');
    } finally {
      setSaving(false);
    }
  };

  const handleEdit = (item) => {
    setEditingId(item.id ?? item.Id);
    setForm({
      userId: item.userId ?? item.UserId ?? '',
      restaurantId: item.restaurantId ?? item.RestaurantId ?? '',
      department: item.department ?? item.Department ?? '',
      position: item.position ?? item.Position ?? '',
      salary: item.salary ?? item.Salary ?? '',
      contactNumber: item.contactNumber ?? item.ContactNumber ?? ''
    });
    setSuccess('');
    setError('');
  };

  const handleDelete = async (item) => {
    const id = item.id ?? item.Id;
    if (!window.confirm('Delete this employee?')) return;

    try {
      await employeeService.remove(id);
      setSuccess('Employee deleted.');
      await loadData();
    } catch (e) {
      setError(e?.response?.data?.message || 'Delete failed');
    }
  };

  return (
    <div className="page-shell">
      <section className="hero-strip">
        <div>
          <p className="eyebrow">Restaurant Management System</p>
          <h1>Employees</h1>
          <p>Manage employee assignments and information.</p>
        </div>
      </section>

      <section className="grid two-col">
        <form className="card" onSubmit={handleSubmit}>
          <h2>{editingId ? 'Edit Employee' : 'Create Employee'}</h2>
          <div className="form-grid">
            <label className="field">
              <span>User *</span>
              <select name="userId" value={form.userId} onChange={handleChange} required>
                <option value="">-- Select User --</option>
                {users.map((u) => (
                  <option key={u.id ?? u.Id} value={u.id ?? u.Id}>
                    {u.userName ?? u.UserName}
                  </option>
                ))}
              </select>
            </label>
            <label className="field">
              <span>Restaurant *</span>
              <select name="restaurantId" value={form.restaurantId} onChange={handleChange} required>
                <option value="">-- Select Restaurant --</option>
                {restaurants.map((r) => (
                  <option key={r.id ?? r.Id} value={r.id ?? r.Id}>
                    {r.name ?? r.Name}
                  </option>
                ))}
              </select>
            </label>
            <label className="field">
              <span>Department *</span>
              <input name="department" value={form.department} onChange={handleChange} required />
            </label>
            <label className="field">
              <span>Position *</span>
              <input name="position" value={form.position} onChange={handleChange} required />
            </label>
            <label className="field">
              <span>Salary *</span>
              <input name="salary" type="number" step="0.01" min="0.01" value={form.salary} onChange={handleChange} required />
            </label>
            <label className="field">
              <span>Contact Number</span>
              <input name="contactNumber" value={form.contactNumber} onChange={handleChange} />
            </label>
          </div>
          <div className="button-row">
            <button className="button" type="submit" disabled={saving || !form.userId || !form.restaurantId || !form.department || !form.position || !form.salary}>
              {saving ? 'Saving...' : editingId ? 'Update' : 'Create'}
            </button>
            {editingId && (
              <button className="button secondary" type="button" onClick={() => { setEditingId(null); setForm({ userId: '', restaurantId: '', department: '', position: '', salary: '', contactNumber: '' }); }}>
                Cancel
              </button>
            )}
          </div>
          {error && <p className="status error">{error}</p>}
          {success && <p className="status success">{success}</p>}
        </form>

        <div className="card">
          <div className="card-header">
            <h2>Employees</h2>
            <button className="button secondary" onClick={loadData}>Refresh</button>
          </div>
          {loading ? (
            <Loading />
          ) : (
            <div className="table-wrap">
              <table>
                <thead>
                  <tr>
                    <th>User</th>
                    <th>Restaurant</th>
                    <th>Department</th>
                    <th>Position</th>
                    <th>Salary</th>
                    <th>Actions</th>
                  </tr>
                </thead>
                <tbody>
                  {employees.length === 0 ? (
                    <tr><td colSpan="6">No employees found.</td></tr>
                  ) : (
                    employees.map((item) => (
                      <tr key={item.id ?? item.Id}>
                        <td>{users.find(u => (u.id ?? u.Id) == (item.userId ?? item.UserId))?.userName ?? users.find(u => (u.id ?? u.Id) == (item.userId ?? item.UserId))?.UserName}</td>
                        <td>{restaurants.find(r => (r.id ?? r.Id) == (item.restaurantId ?? item.RestaurantId))?.name ?? restaurants.find(r => (r.id ?? r.Id) == (item.restaurantId ?? item.RestaurantId))?.Name}</td>
                        <td>{item.department ?? item.Department}</td>
                        <td>{item.position ?? item.Position}</td>
                        <td>${item.salary ?? item.Salary}</td>
                        <td>
                          <div className="button-row compact">
                            <button className="button secondary" type="button" onClick={() => handleEdit(item)}>Edit</button>
                            <button className="button danger" type="button" onClick={() => handleDelete(item)}>Delete</button>
                          </div>
                        </td>
                      </tr>
                    ))
                  )}
                </tbody>
              </table>
            </div>
          )}
        </div>
      </section>
    </div>
  );
}
