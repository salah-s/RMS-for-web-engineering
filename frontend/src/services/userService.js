import api from './api';

const userService = {
  getAll: async () => (await api.get('/auth/users')).data,
  updateRole: async (userId, roleDto) => (await api.put(`/auth/users/${userId}/role`, roleDto)).data
};

export default userService;
