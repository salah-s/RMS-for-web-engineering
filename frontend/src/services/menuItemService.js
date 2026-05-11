import api from './api';

const menuItemService = {
  getAll: async () => (await api.get('/menu-items')).data,
  create: async (payload) => (await api.post('/menu-items', payload)).data,
  update: async (id, payload) => (await api.put(`/menu-items/${id}`, payload)).data,
  remove: async (id) => (await api.delete(`/menu-items/${id}`)).data
};

export default menuItemService;
