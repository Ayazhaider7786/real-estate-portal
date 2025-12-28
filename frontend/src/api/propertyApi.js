import api from './axios';

export const propertyApi = {
  getProperties: async (filters = {}) => {
    const params = new URLSearchParams();
    
    Object.entries(filters).forEach(([key, value]) => {
      if (value !== null && value !== undefined && value !== '') {
        params.append(key, value);
      }
    });
    
    const response = await api.get(`/properties?${params.toString()}`);
    return response.data;
  },

  getPropertyById: async (id) => {
    const response = await api.get(`/properties/${id}`);
    return response.data;
  },

  getSuburbs: async () => {
    const response = await api.get('/properties/suburbs');
    return response.data;
  },

  getCities: async () => {
    const response = await api.get('/properties/cities');
    return response.data;
  },
};

export default propertyApi;
