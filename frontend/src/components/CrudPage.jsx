import { useEffect, useState } from 'react';
import useAuth from '../context/useAuth';
import Loading from './Loading';

export default function CrudPage({
  title,
  description,
  columns,
  loadAll,
  createItem,
  updateItem,
  deleteItem,
  initialForm,
  formFields,
  mapItemToForm,
  renderRowActions,
  createRoles,
  updateRoles,
  deleteRoles
}) {
  const [items, setItems] = useState([]);
  const [loading, setLoading] = useState(true);
  const [saving, setSaving] = useState(false);
  const [error, setError] = useState('');
  const [success, setSuccess] = useState('');
  const [form, setForm] = useState(initialForm);
  const [editingId, setEditingId] = useState(null);
  const { user } = useAuth();

  const roles = user?.roles ?? [];
  const canCreate = !createRoles || createRoles.length === 0 || roles.some((r) => createRoles.includes(r));
  const canUpdate = !updateRoles || updateRoles.length === 0 || roles.some((r) => updateRoles.includes(r));
  const canDelete = !deleteRoles || deleteRoles.length === 0 || roles.some((r) => deleteRoles.includes(r));

  const refresh = async () => {
    setLoading(true);
    setError('');
    try {
      const data = await loadAll();
      setItems(data);
    } catch (e) {
      setError(e?.response?.data?.message || e.message || 'Failed to load data');
    } finally {
      setLoading(false);
    }
  };

  useEffect(() => {
    refresh();
  }, []);

  const handleChange = (event) => {
    const { name, value, type, checked } = event.target;
    setForm((current) => ({
      ...current,
      [name]: type === 'checkbox' ? checked : value
    }));
  };

  const handleSubmit = async (event) => {
    event.preventDefault();
    setSaving(true);
    setError('');
    setSuccess('');

    try {
      if (editingId) {
        await updateItem(editingId, form);
        setSuccess('Record updated successfully.');
      } else {
        await createItem(form);
        setSuccess('Record created successfully.');
      }
      setForm(initialForm);
      setEditingId(null);
      await refresh();
    } catch (e) {
      setError(e?.response?.data?.message || e.message || 'Save failed');
    } finally {
      setSaving(false);
    }
  };

  const handleEdit = (item) => {
    setEditingId(item.id ?? item.Id);
    setForm(mapItemToForm(item));
    setSuccess('');
    setError('');
  };

  const handleDelete = async (item) => {
    const id = item.id ?? item.Id;
    if (!window.confirm('Delete this record?')) return;

    try {
      await deleteItem(id, item);
      setSuccess('Record deleted.');
      await refresh();
    } catch (e) {
      setError(e?.response?.data?.message || e.message || 'Delete failed');
    }
  };

  return (
    <div className="page-shell">
      <section className="hero-strip">
        <div>
          <p className="eyebrow">Restaurant Management System</p>
          <h1>{title}</h1>
          <p>{description}</p>
        </div>
      </section>

      <section className="grid two-col">
        <form className="card" onSubmit={handleSubmit}>
          <h2>{editingId ? 'Edit Record' : 'Create Record'}</h2>
          {!canCreate && !editingId && (
            <p className="status info">⚠️ You don't have permission to create records. Contact an admin to request access.</p>
          )}
          {editingId && !canUpdate && (
            <p className="status info">⚠️ You don't have permission to update records. Contact an admin to request access.</p>
          )}
          <div className="form-grid">
            {formFields.map((field) => (
              <label key={field.name} className="field">
                <span>{field.label}</span>
                {field.type === 'textarea' ? (
                  <textarea name={field.name} value={form[field.name]} onChange={handleChange} rows={field.rows || 4} disabled={!canCreate} />
                ) : field.type === 'checkbox' ? (
                  <input name={field.name} type="checkbox" checked={Boolean(form[field.name])} onChange={handleChange} disabled={!canCreate} />
                ) : field.type === 'select' ? (
                  <select name={field.name} value={form[field.name]} onChange={handleChange} disabled={!canCreate}>
                    {field.options.map((option) => (
                      <option key={option.value} value={option.value}>{option.label}</option>
                    ))}
                  </select>
                ) : (
                  <input name={field.name} type={field.type || 'text'} value={form[field.name]} onChange={handleChange} disabled={!canCreate} />
                )}
              </label>
            ))}
          </div>
          <div className="button-row">
            <button className="button" type="submit" disabled={saving || (!editingId && !canCreate) || (editingId && !canUpdate)}>{saving ? 'Saving...' : editingId ? 'Update' : 'Create'}</button>
            {editingId && (
              <button className="button secondary" type="button" onClick={() => { setEditingId(null); setForm(initialForm); }}>
                Cancel
              </button>
            )}
          </div>
          {error && <p className="status error">{error}</p>}
          {success && <p className="status success">{success}</p>}
        </form>

        <div className="card">
          <div className="card-header">
            <h2>Current Records</h2>
            <button className="button secondary" onClick={refresh}>Refresh</button>
          </div>
          {loading ? (
            <Loading />
          ) : (
            <div className="table-wrap">
              <table>
                <thead>
                  <tr>
                    {columns.map((column) => (
                      <th key={column.key}>{column.label}</th>
                    ))}
                    <th>Actions</th>
                  </tr>
                </thead>
                <tbody>
                  {items.length === 0 ? (
                    <tr><td colSpan={columns.length + 1}>No records found.</td></tr>
                  ) : (
                    items.map((item) => (
                      <tr key={item.id ?? item.Id}>
                        {columns.map((column) => (
                          <td key={column.key}>{column.render ? column.render(item) : item[column.key] ?? item[column.key[0].toUpperCase() + column.key.slice(1)]}</td>
                        ))}
                        <td>
                          <div className="button-row compact">
                            {canUpdate ? (
                              <button className="button secondary" type="button" onClick={() => handleEdit(item)}>Edit</button>
                            ) : (
                              <button className="button secondary" type="button" disabled title="You don't have permission to edit">Edit</button>
                            )}
                            {canDelete ? (
                              <button className="button danger" type="button" onClick={() => handleDelete(item)}>Delete</button>
                            ) : (
                              <button className="button danger" type="button" disabled title="You don't have permission to delete">Delete</button>
                            )}
                            {renderRowActions?.(item)}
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
