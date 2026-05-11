import api from './api';

const employeeService = {
  getAll: async () => (await api.get('/employees')).data,
  create: async (payload) => (await api.post('/employees', payload)).data,
  update: async (id, payload) => (await api.put(`/employees/${id}`, payload)).data,
  remove: async (id) => (await api.delete(`/employees/${id}`)).data
};

export default employeeService;
