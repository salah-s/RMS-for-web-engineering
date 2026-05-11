import api from './api';

const menuCategoryService = {
  getAll: async () => (await api.get('/categories')).data,
  create: async (payload) => (await api.post('/categories', payload)).data,
  update: async (id, payload) => (await api.put(`/categories/${id}`, payload)).data,
  remove: async (id) => (await api.delete(`/categories/${id}`)).data
};

export default menuCategoryService;
