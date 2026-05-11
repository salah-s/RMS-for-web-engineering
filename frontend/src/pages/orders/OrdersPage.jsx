import { useState, useEffect } from 'react';
import orderService from '../../services/orderService';
import restaurantService from '../../services/restaurantService';
import menuItemService from '../../services/menuItemService';
import Loading from '../../components/Loading';

export default function OrdersPage() {
  const [orders, setOrders] = useState([]);
  const [restaurants, setRestaurants] = useState([]);
  const [menuItems, setMenuItems] = useState([]);
  const [loading, setLoading] = useState(true);
  const [saving, setSaving] = useState(false);
  const [error, setError] = useState('');
  const [success, setSuccess] = useState('');

  const [form, setForm] = useState({
    restaurantId: '',
    deliveryAddress: '',
    specialNotes: ''
  });

  const [selectedMenuItem, setSelectedMenuItem] = useState('');
  const [selectedQuantity, setSelectedQuantity] = useState(1);
  const [selectedInstructions, setSelectedInstructions] = useState('');
  const [orderItems, setOrderItems] = useState([]);

  const loadData = async () => {
    setLoading(true);
    try {
      const [ordersData, restaurantsData, itemsData] = await Promise.all([
        orderService.getAll(),
        restaurantService.getAll(),
        menuItemService.getAll()
      ]);
      setOrders(ordersData);
      setRestaurants(restaurantsData);
      setMenuItems(itemsData);
    } catch (e) {
      setError(e?.response?.data?.message || 'Failed to load data');
    } finally {
      setLoading(false);
    }
  };

  useEffect(() => {
    loadData();
  }, []);

  const handleRestaurantChange = (e) => {
    setForm({ ...form, restaurantId: e.target.value });
    setOrderItems([]);
    setSelectedMenuItem('');
  };

  const handleAddItem = () => {
    if (!selectedMenuItem) {
      setError('Please select a menu item');
      return;
    }

    const menuItem = menuItems.find(m => (m.id ?? m.Id) == selectedMenuItem);
    if (!menuItem) return;

    const newItem = {
      menuItemId: menuItem.id ?? menuItem.Id,
      menuItemName: menuItem.name ?? menuItem.Name,
      menuItemPrice: menuItem.price ?? menuItem.Price,
      quantity: Number(selectedQuantity),
      specialInstructions: selectedInstructions || null
    };

    setOrderItems([...orderItems, newItem]);
    setSelectedMenuItem('');
    setSelectedQuantity(1);
    setSelectedInstructions('');
    setError('');
  };

  const handleRemoveItem = (index) => {
    setOrderItems(orderItems.filter((_, i) => i !== index));
  };

  const handleSubmit = async (e) => {
    e.preventDefault();
    if (!form.restaurantId) {
      setError('Please select a restaurant');
      return;
    }
    if (orderItems.length === 0) {
      setError('Please add at least one item to the order');
      return;
    }

    setSaving(true);
    setError('');
    setSuccess('');

    try {
      await orderService.create({
        restaurantId: Number(form.restaurantId),
        deliveryAddress: form.deliveryAddress,
        specialNotes: form.specialNotes,
        orderItems: orderItems.map(item => ({
          menuItemId: item.menuItemId,
          quantity: item.quantity,
          specialInstructions: item.specialInstructions
        }))
      });
      setSuccess('Order created successfully.');
      setForm({ restaurantId: '', deliveryAddress: '', specialNotes: '' });
      setOrderItems([]);
      await loadData();
    } catch (e) {
      setError(e?.response?.data?.message || 'Failed to create order');
    } finally {
      setSaving(false);
    }
  };

  const restaurantName = restaurants.find(r => (r.id ?? r.Id) == form.restaurantId)?.name ?? restaurants.find(r => (r.id ?? r.Id) == form.restaurantId)?.Name;
  const filteredMenuItems = form.restaurantId ? menuItems.filter(m => (m.restaurantId ?? m.RestaurantId) == form.restaurantId) : [];
  const orderTotal = orderItems.reduce((sum, item) => sum + (item.menuItemPrice * item.quantity), 0).toFixed(2);

  return (
    <div className="page-shell">
      <section className="hero-strip">
        <div>
          <p className="eyebrow">Restaurant Management System</p>
          <h1>Orders</h1>
          <p>Create new orders and manage existing ones.</p>
        </div>
      </section>

      <section className="grid two-col">
        <form className="card" onSubmit={handleSubmit}>
          <h2>Create Order</h2>

          <div className="form-grid">
            <label className="field">
              <span>Restaurant *</span>
              <select value={form.restaurantId} onChange={handleRestaurantChange} required>
                <option value="">-- Select Restaurant --</option>
                {restaurants.map((r) => (
                  <option key={r.id ?? r.Id} value={r.id ?? r.Id}>
                    {r.name ?? r.Name}
                  </option>
                ))}
              </select>
            </label>

            {form.restaurantId && (
              <>
                <label className="field">
                  <span>Menu Item</span>
                  <select value={selectedMenuItem} onChange={(e) => setSelectedMenuItem(e.target.value)}>
                    <option value="">-- Select Item --</option>
                    {filteredMenuItems.map((m) => (
                      <option key={m.id ?? m.Id} value={m.id ?? m.Id}>
                        {m.name ?? m.Name} - ${m.price ?? m.Price}
                      </option>
                    ))}
                  </select>
                </label>

                <label className="field">
                  <span>Quantity</span>
                  <input
                    type="number"
                    min="1"
                    max="999"
                    value={selectedQuantity}
                    onChange={(e) => setSelectedQuantity(e.target.value)}
                  />
                </label>

                <label className="field">
                  <span>Special Instructions</span>
                  <input
                    type="text"
                    value={selectedInstructions}
                    onChange={(e) => setSelectedInstructions(e.target.value)}
                    placeholder="e.g., No onions, Extra spicy"
                  />
                </label>

                <div style={{ gridColumn: '1 / -1' }}>
                  <button
                    type="button"
                    className="button secondary"
                    onClick={handleAddItem}
                  >
                    + Add Item
                  </button>
                </div>
              </>
            )}

            <label className="field">
              <span>Delivery Address</span>
              <input
                value={form.deliveryAddress}
                onChange={(e) => setForm({ ...form, deliveryAddress: e.target.value })}
                placeholder="123 Main St"
              />
            </label>

            <label className="field">
              <span>Special Notes</span>
              <textarea
                value={form.specialNotes}
                onChange={(e) => setForm({ ...form, specialNotes: e.target.value })}
                rows={3}
                placeholder="Leave at door, etc."
              />
            </label>
          </div>

          {orderItems.length > 0 && (
            <div style={{ marginTop: '1.5rem' }}>
              <h3>Order Items</h3>
              <div className="table-wrap">
                <table>
                  <thead>
                    <tr>
                      <th>Item</th>
                      <th>Qty</th>
                      <th>Price</th>
                      <th>Subtotal</th>
                      <th>Instructions</th>
                      <th>Action</th>
                    </tr>
                  </thead>
                  <tbody>
                    {orderItems.map((item, idx) => (
                      <tr key={idx}>
                        <td>{item.menuItemName}</td>
                        <td>{item.quantity}</td>
                        <td>${item.menuItemPrice}</td>
                        <td>${(item.menuItemPrice * item.quantity).toFixed(2)}</td>
                        <td>{item.specialInstructions || '-'}</td>
                        <td>
                          <button
                            type="button"
                            className="button danger"
                            onClick={() => handleRemoveItem(idx)}
                            style={{ fontSize: '0.8rem', padding: '0.3rem 0.6rem' }}
                          >
                            Remove
                          </button>
                        </td>
                      </tr>
                    ))}
                  </tbody>
                </table>
              </div>
              <div style={{ marginTop: '1rem', fontSize: '1.2rem', fontWeight: 'bold' }}>
                Order Total: ${orderTotal}
              </div>
            </div>
          )}

          <div className="button-row" style={{ marginTop: '1.5rem' }}>
            <button className="button" type="submit" disabled={saving || orderItems.length === 0}>
              {saving ? 'Creating...' : 'Create Order'}
            </button>
          </div>
          {error && <p className="status error">{error}</p>}
          {success && <p className="status success">{success}</p>}
        </form>

        <div className="card">
          <div className="card-header">
            <h2>Current Orders</h2>
            <button className="button secondary" onClick={loadData}>Refresh</button>
          </div>
          {loading ? (
            <Loading />
          ) : (
            <div className="table-wrap">
              <table>
                <thead>
                  <tr>
                    <th>Restaurant</th>
                    <th>Status</th>
                    <th>Total</th>
                    <th>Date</th>
                  </tr>
                </thead>
                <tbody>
                  {orders.length === 0 ? (
                    <tr><td colSpan="4">No orders found.</td></tr>
                  ) : (
                    orders.map((order) => (
                      <tr key={order.id ?? order.Id}>
                        <td>{order.restaurantName ?? order.RestaurantName}</td>
                        <td>{order.status ?? order.Status}</td>
                        <td>${order.totalAmount ?? order.TotalAmount}</td>
                        <td>{new Date(order.orderDate ?? order.OrderDate).toLocaleString()}</td>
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
