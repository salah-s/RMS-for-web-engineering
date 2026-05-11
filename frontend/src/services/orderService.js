import api from './api';

const orderService = {
  getAll: async () => (await api.get('/orders')).data,
  getMine: async (userId) => (await api.get(`/orders/user/${userId}`)).data,
  create: async (payload) => (await api.post('/orders', payload)).data,
  updateStatus: async (id, status) => (await api.put(`/orders/${id}/status`, { orderId: id, status })).data,
  cancel: async (id) => (await api.delete(`/orders/${id}/cancel`)).data
};

export default orderService;
