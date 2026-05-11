import api from './api';

const reviewService = {
  getAllForRestaurant: async (restaurantId) => (await api.get(`/reviews/restaurant/${restaurantId}`)).data,
  create: async (payload) => (await api.post('/reviews', payload)).data,
  update: async (id, payload) => (await api.put(`/reviews/${id}`, payload)).data,
  remove: async (id) => (await api.delete(`/reviews/${id}`)).data
};

export default reviewService;
