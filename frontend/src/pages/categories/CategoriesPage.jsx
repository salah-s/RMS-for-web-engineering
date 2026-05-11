import { useState, useEffect } from 'react';
import menuCategoryService from '../../services/menuCategoryService';
import restaurantService from '../../services/restaurantService';
import Loading from '../../components/Loading';

export default function CategoriesPage() {
  const [categories, setCategories] = useState([]);
  const [restaurants, setRestaurants] = useState([]);
  const [loading, setLoading] = useState(true);
  const [saving, setSaving] = useState(false);
  const [editingId, setEditingId] = useState(null);
  const [error, setError] = useState('');
  const [success, setSuccess] = useState('');

  const [form, setForm] = useState({
    name: '',
    description: '',
    restaurantId: ''
  });

  const loadData = async () => {
    setLoading(true);
    try {
      const [categoriesData, restaurantsData] = await Promise.all([
        menuCategoryService.getAll(),
        restaurantService.getAll()
      ]);
      setCategories(categoriesData);
      setRestaurants(restaurantsData);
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
    if (!form.name || !form.restaurantId) {
      setError('Name and Restaurant are required');
      return;
    }

    setSaving(true);
    setError('');
    setSuccess('');

    try {
      if (editingId) {
        await menuCategoryService.update(editingId, {
          name: form.name,
          description: form.description,
          restaurantId: Number(form.restaurantId)
        });
        setSuccess('Category updated successfully.');
      } else {
        await menuCategoryService.create({
          name: form.name,
          description: form.description,
          restaurantId: Number(form.restaurantId)
        });
        setSuccess('Category created successfully.');
      }
      setForm({ name: '', description: '', restaurantId: '' });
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
      name: item.name ?? item.Name ?? '',
      description: item.description ?? item.Description ?? '',
      restaurantId: item.restaurantId ?? item.RestaurantId ?? ''
    });
    setSuccess('');
    setError('');
  };

  const handleDelete = async (item) => {
    const id = item.id ?? item.Id;
    if (!window.confirm('Delete this category?')) return;

    try {
      await menuCategoryService.remove(id);
      setSuccess('Category deleted.');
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
          <h1>Menu Categories</h1>
          <p>Organize menu items by category.</p>
        </div>
      </section>

      <section className="grid two-col">
        <form className="card" onSubmit={handleSubmit}>
          <h2>{editingId ? 'Edit Category' : 'Create Category'}</h2>
          <div className="form-grid">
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
              <span>Name *</span>
              <input name="name" value={form.name} onChange={handleChange} required />
            </label>
            <label className="field">
              <span>Description</span>
              <textarea name="description" value={form.description} onChange={handleChange} rows={3} />
            </label>
          </div>
          <div className="button-row">
            <button className="button" type="submit" disabled={saving || !form.restaurantId || !form.name}>
              {saving ? 'Saving...' : editingId ? 'Update' : 'Create'}
            </button>
            {editingId && (
              <button className="button secondary" type="button" onClick={() => { setEditingId(null); setForm({ name: '', description: '', restaurantId: '' }); }}>
                Cancel
              </button>
            )}
          </div>
          {error && <p className="status error">{error}</p>}
          {success && <p className="status success">{success}</p>}
        </form>

        <div className="card">
          <div className="card-header">
            <h2>Categories</h2>
            <button className="button secondary" onClick={loadData}>Refresh</button>
          </div>
          {loading ? (
            <Loading />
          ) : (
            <div className="table-wrap">
              <table>
                <thead>
                  <tr>
                    <th>Name</th>
                    <th>Restaurant</th>
                    <th>Actions</th>
                  </tr>
                </thead>
                <tbody>
                  {categories.length === 0 ? (
                    <tr><td colSpan="3">No categories found.</td></tr>
                  ) : (
                    categories.map((item) => (
                      <tr key={item.id ?? item.Id}>
                        <td>{item.name ?? item.Name}</td>
                        <td>{restaurants.find(r => (r.id ?? r.Id) == (item.restaurantId ?? item.RestaurantId))?.name ?? restaurants.find(r => (r.id ?? r.Id) == (item.restaurantId ?? item.RestaurantId))?.Name}</td>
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
