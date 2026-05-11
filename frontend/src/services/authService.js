import api from './api';

function normalizeUser(u) {
  if (!u) return u;
  // handle both PascalCase and camelCase coming from backend
  return {
    id: u.id ?? u.Id,
    email: u.email ?? u.Email,
    firstName: u.firstName ?? u.FirstName ?? '',
    lastName: u.lastName ?? u.LastName ?? '',
    phoneNumber: u.phoneNumber ?? u.PhoneNumber ?? null,
    address: u.address ?? u.Address ?? null,
    roles: u.roles ?? u.Roles ?? []
  };
}

async function unwrap(response) {
  const data = response.data;
  // If response contains a `user` property, normalize it
  if (data && typeof data === 'object' && data.user) {
    return { ...data, user: normalizeUser(data.user) };
  }
  // If API returned a user object directly (e.g. /auth/me), normalize it
  if (data && typeof data === 'object' && (data.email || data.FirstName || data.firstName)) {
    return normalizeUser(data);
  }
  return data;
}

const authService = {
  async register(payload) {
    const response = await api.post('/auth/register', payload);
    return unwrap(response);
  },

  async login(payload) {
    const response = await api.post('/auth/login', payload);
    return unwrap(response);
  },

  async me() {
    const response = await api.get('/auth/me');
    return unwrap(response);
  },

  async logout() {
    const response = await api.post('/auth/logout');
    return unwrap(response);
  },

  async updateProfile(payload) {
    const response = await api.put('/auth/me', payload);
    return unwrap(response);
  },

  async requestRole(requestedRole) {
    const response = await api.post('/auth/me/request-role', { role: requestedRole });
    return unwrap(response);
  }
};

export default authService;
