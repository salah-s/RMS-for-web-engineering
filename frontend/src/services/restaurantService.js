import api from './api';

const restaurantService = {
  getAll: async () => (await api.get('/restaurants')).data,
  getById: async (id) => (await api.get(`/restaurants/${id}`)).data,
  create: async (payload) => (await api.post('/restaurants', payload)).data,
  update: async (id, payload) => (await api.put(`/restaurants/${id}`, payload)).data,
  remove: async (id) => (await api.delete(`/restaurants/${id}`)).data
};

export default restaurantService;
