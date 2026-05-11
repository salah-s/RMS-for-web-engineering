import { useState, useEffect } from 'react';
import menuItemService from '../../services/menuItemService';
import restaurantService from '../../services/restaurantService';
import menuCategoryService from '../../services/menuCategoryService';
import Loading from '../../components/Loading';

export default function MenuItemsPage() {
  const [items, setItems] = useState([]);
  const [restaurants, setRestaurants] = useState([]);
  const [categories, setCategories] = useState([]);
  const [loading, setLoading] = useState(true);
  const [saving, setSaving] = useState(false);
  const [editingId, setEditingId] = useState(null);
  const [error, setError] = useState('');
  const [success, setSuccess] = useState('');

  const [form, setForm] = useState({
    name: '',
    description: '',
    price: '',
    isAvailable: true,
    imageUrl: '',
    restaurantId: '',
    categoryId: ''
  });

  const loadData = async () => {
    setLoading(true);
    try {
      const [itemsData, restaurantsData, categoriesData] = await Promise.all([
        menuItemService.getAll(),
        restaurantService.getAll(),
        menuCategoryService.getAll()
      ]);
      setItems(itemsData);
      setRestaurants(restaurantsData);
      setCategories(categoriesData);
      console.log('=== DATA LOADED ===');
      console.log('Restaurants:', restaurantsData);
      console.log('Categories:', categoriesData);
    } catch (e) {
      setError(e?.response?.data?.message || 'Failed to load data');
    } finally {
      setLoading(false);
    }
  };

  useEffect(() => {
    loadData();
  }, []);

  useEffect(() => {
    if (categories.length > 0) {
      console.log('=== CATEGORIES DATA ===');
      categories.forEach((c, idx) => {
        console.log(`[${idx}]`, {
          id: c.id ?? c.Id,
          name: c.name ?? c.Name,
          restaurantId: c.restaurantId ?? c.RestaurantId,
          allKeys: Object.keys(c)
        });
      });
    }
  }, [categories]);

  const handleChange = (e) => {
    const { name, value, type, checked } = e.target;
    setForm((current) => ({
      ...current,
      [name]: type === 'checkbox' ? checked : value
    }));
    if (name === 'restaurantId') {
      console.log('Selected restaurant ID:', value);
      console.log('All categories:', categories);
      const filtered = categories.filter(c => {
        const catRestId = c.restaurantId ?? c.RestaurantId;
        const selectedRestId = Number(value);
        console.log(`Category "${c.name ?? c.Name}" has restaurantId: ${catRestId}, selected: ${selectedRestId}, match: ${Number(catRestId) === selectedRestId}`);
        return Number(catRestId) === selectedRestId;
      });
      console.log('Filtered categories:', filtered);
    }
  };

  const handleSubmit = async (e) => {
    e.preventDefault();
    if (!form.name || !form.restaurantId || !form.categoryId || !form.price) {
      setError('Name, Restaurant, Category, and Price are required');
      return;
    }

    setSaving(true);
    setError('');
    setSuccess('');

    try {
      if (editingId) {
        await menuItemService.update(editingId, {
          name: form.name,
          description: form.description,
          price: Number(form.price),
          isAvailable: form.isAvailable,
          imageUrl: form.imageUrl,
          restaurantId: Number(form.restaurantId),
          categoryId: Number(form.categoryId)
        });
        setSuccess('Menu item updated successfully.');
      } else {
        await menuItemService.create({
          name: form.name,
          description: form.description,
          price: Number(form.price),
          isAvailable: form.isAvailable,
          imageUrl: form.imageUrl,
          restaurantId: Number(form.restaurantId),
          categoryId: Number(form.categoryId)
        });
        setSuccess('Menu item created successfully.');
      }
      setForm({ name: '', description: '', price: '', isAvailable: true, imageUrl: '', restaurantId: '', categoryId: '' });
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
      price: item.price ?? item.Price ?? '',
      isAvailable: Boolean(item.isAvailable ?? item.IsAvailable),
      imageUrl: item.imageUrl ?? item.ImageUrl ?? '',
      restaurantId: item.restaurantId ?? item.RestaurantId ?? '',
      categoryId: item.categoryId ?? item.CategoryId ?? ''
    });
    setSuccess('');
    setError('');
  };

  const handleDelete = async (item) => {
    const id = item.id ?? item.Id;
    if (!window.confirm('Delete this menu item?')) return;

    try {
      await menuItemService.remove(id);
      setSuccess('Menu item deleted.');
      await loadData();
    } catch (e) {
      setError(e?.response?.data?.message || 'Delete failed');
    }
  };

  const filteredCategories = form.restaurantId ? categories.filter(c => {
    const catRestId = c.restaurantId ?? c.RestaurantId;
    const selectedRestId = Number(form.restaurantId);
    return Number(catRestId) === selectedRestId;
  }) : [];

  return (
    <div className="page-shell">
      <section className="hero-strip">
        <div>
          <p className="eyebrow">Restaurant Management System</p>
          <h1>Menu Items</h1>
          <p>Create and manage menu items for each restaurant.</p>
        </div>
      </section>

      <section className="grid two-col">
        <form className="card" onSubmit={handleSubmit}>
          <h2>{editingId ? 'Edit Menu Item' : 'Create Menu Item'}</h2>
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
              <span>Category *</span>
              <select name="categoryId" value={form.categoryId} onChange={handleChange} required disabled={!form.restaurantId}>
                <option value="">-- Select Category --</option>
                {filteredCategories.map((c) => (
                  <option key={c.id ?? c.Id} value={c.id ?? c.Id}>
                    {c.name ?? c.Name}
                  </option>
                ))}
              </select>
            </label>
            <label className="field">
              <span>Name *</span>
              <input name="name" value={form.name} onChange={handleChange} required />
            </label>
            <label className="field">
              <span>Price *</span>
              <input name="price" type="number" step="0.01" min="0.01" value={form.price} onChange={handleChange} required />
            </label>
            <label className="field">
              <span>Description</span>
              <textarea name="description" value={form.description} onChange={handleChange} rows={3} />
            </label>
            <label className="field">
              <span>Image URL</span>
              <input name="imageUrl" value={form.imageUrl} onChange={handleChange} />
            </label>
            <label className="field">
              <span>Available</span>
              <input name="isAvailable" type="checkbox" checked={form.isAvailable} onChange={handleChange} />
            </label>
          </div>
          <div className="button-row">
            <button className="button" type="submit" disabled={saving || !form.name || !form.restaurantId || !form.categoryId || !form.price}>
              {saving ? 'Saving...' : editingId ? 'Update' : 'Create'}
            </button>
            {editingId && (
              <button className="button secondary" type="button" onClick={() => { setEditingId(null); setForm({ name: '', description: '', price: '', isAvailable: true, imageUrl: '', restaurantId: '', categoryId: '' }); }}>
                Cancel
              </button>
            )}
          </div>
          {error && <p className="status error">{error}</p>}
          {success && <p className="status success">{success}</p>}
        </form>

        <div className="card">
          <div className="card-header">
            <h2>Menu Items</h2>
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
                    <th>Price</th>
                    <th>Restaurant</th>
                    <th>Category</th>
                    <th>Available</th>
                    <th>Actions</th>
                  </tr>
                </thead>
                <tbody>
                  {items.length === 0 ? (
                    <tr><td colSpan="6">No menu items found.</td></tr>
                  ) : (
                    items.map((item) => (
                      <tr key={item.id ?? item.Id}>
                        <td>{item.name ?? item.Name}</td>
                        <td>${item.price ?? item.Price}</td>
                        <td>{restaurants.find(r => (r.id ?? r.Id) == (item.restaurantId ?? item.RestaurantId))?.name ?? restaurants.find(r => (r.id ?? r.Id) == (item.restaurantId ?? item.RestaurantId))?.Name}</td>
                        <td>{categories.find(c => (c.id ?? c.Id) == (item.categoryId ?? item.CategoryId))?.name ?? categories.find(c => (c.id ?? c.Id) == (item.categoryId ?? item.CategoryId))?.Name}</td>
                        <td>{(item.isAvailable ?? item.IsAvailable) ? '✓' : '✗'}</td>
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
