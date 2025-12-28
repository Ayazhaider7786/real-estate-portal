import api from './axios';

export const favoritesApi = {
  getFavorites: async () => {
    const response = await api.get('/favorites');
    return response.data;
  },

  toggleFavorite: async (propertyId) => {
    const response = await api.post(`/favorites/${propertyId}`);
    return response.data;
  },

  checkFavorite: async (propertyId) => {
    const response = await api.get(`/favorites/${propertyId}/check`);
    return response.data;
  },
};

export default favoritesApi;
