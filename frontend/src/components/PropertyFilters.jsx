import { useState, useEffect } from 'react';
import { FiSearch, FiFilter, FiX } from 'react-icons/fi';
import propertyApi from '../api/propertyApi';

const PropertyFilters = ({ filters, onFilterChange, onSearch }) => {
  const [suburbs, setSuburbs] = useState([]);
  const [cities, setCities] = useState([]);
  const [isFilterOpen, setIsFilterOpen] = useState(false);
  const [localFilters, setLocalFilters] = useState(filters);

  useEffect(() => {
    const fetchFilterData = async () => {
      try {
        const [suburbsData, citiesData] = await Promise.all([
          propertyApi.getSuburbs(),
          propertyApi.getCities()
        ]);
        setSuburbs(suburbsData);
        setCities(citiesData);
      } catch (error) {
        console.error('Failed to fetch filter data:', error);
      }
    };
    fetchFilterData();
  }, []);

  useEffect(() => {
    setLocalFilters(filters);
  }, [filters]);

  const handleInputChange = (e) => {
    const { name, value } = e.target;
    setLocalFilters(prev => ({ ...prev, [name]: value }));
  };

  const handleSubmit = (e) => {
    e.preventDefault();
    onFilterChange(localFilters);
    onSearch();
    setIsFilterOpen(false);
  };

  const handleClearFilters = () => {
    const clearedFilters = {
      searchTerm: '',
      minPrice: '',
      maxPrice: '',
      minBedrooms: '',
      maxBedrooms: '',
      suburb: '',
      city: '',
      listingType: '',
      sortBy: 'date',
      sortDescending: true,
      page: 1,
      pageSize: 12
    };
    setLocalFilters(clearedFilters);
    onFilterChange(clearedFilters);
    onSearch();
  };

  const hasActiveFilters = () => {
    return localFilters.minPrice || localFilters.maxPrice || 
           localFilters.minBedrooms || localFilters.suburb || 
           localFilters.city || localFilters.listingType;
  };

  return (
    <div className="bg-white rounded-xl shadow-md p-4 mb-8">
      {/* Search Bar */}
      <form onSubmit={handleSubmit} className="flex flex-col md:flex-row gap-4">
        <div className="flex-1 relative">
          <FiSearch className="absolute left-3 top-1/2 transform -translate-y-1/2 text-gray-400 h-5 w-5" />
          <input
            type="text"
            name="searchTerm"
            value={localFilters.searchTerm || ''}
            onChange={handleInputChange}
            placeholder="Search by location, property name..."
            className="input-field pl-10"
          />
        </div>
        
        <button
          type="button"
          onClick={() => setIsFilterOpen(!isFilterOpen)}
          className={`btn-secondary flex items-center justify-center space-x-2 ${
            hasActiveFilters() ? 'ring-2 ring-primary-500' : ''
          }`}
        >
          <FiFilter className="h-5 w-5" />
          <span>Filters</span>
          {hasActiveFilters() && (
            <span className="bg-primary-500 text-white text-xs px-2 py-0.5 rounded-full">
              Active
            </span>
          )}
        </button>
        
        <button type="submit" className="btn-primary">
          Search
        </button>
      </form>

      {/* Expanded Filters */}
      {isFilterOpen && (
        <div className="mt-6 pt-6 border-t">
          <div className="flex justify-between items-center mb-4">
            <h3 className="font-semibold text-gray-800">Advanced Filters</h3>
            <button
              type="button"
              onClick={handleClearFilters}
              className="text-sm text-primary-600 hover:text-primary-700 flex items-center space-x-1"
            >
              <FiX className="h-4 w-4" />
              <span>Clear all</span>
            </button>
          </div>
          
          <div className="grid grid-cols-1 md:grid-cols-2 lg:grid-cols-4 gap-4">
            {/* Listing Type */}
            <div>
              <label className="block text-sm font-medium text-gray-700 mb-1">
                Listing Type
              </label>
              <select
                name="listingType"
                value={localFilters.listingType || ''}
                onChange={handleInputChange}
                className="input-field"
              >
                <option value="">All Types</option>
                <option value="0">For Sale</option>
                <option value="1">For Rent</option>
              </select>
            </div>

            {/* City */}
            <div>
              <label className="block text-sm font-medium text-gray-700 mb-1">
                City
              </label>
              <select
                name="city"
                value={localFilters.city || ''}
                onChange={handleInputChange}
                className="input-field"
              >
                <option value="">All Cities</option>
                {cities.map(city => (
                  <option key={city} value={city}>{city}</option>
                ))}
              </select>
            </div>

            {/* Suburb */}
            <div>
              <label className="block text-sm font-medium text-gray-700 mb-1">
                Suburb
              </label>
              <select
                name="suburb"
                value={localFilters.suburb || ''}
                onChange={handleInputChange}
                className="input-field"
              >
                <option value="">All Suburbs</option>
                {suburbs.map(suburb => (
                  <option key={suburb} value={suburb}>{suburb}</option>
                ))}
              </select>
            </div>

            {/* Bedrooms */}
            <div>
              <label className="block text-sm font-medium text-gray-700 mb-1">
                Bedrooms
              </label>
              <select
                name="minBedrooms"
                value={localFilters.minBedrooms || ''}
                onChange={handleInputChange}
                className="input-field"
              >
                <option value="">Any</option>
                <option value="1">1+</option>
                <option value="2">2+</option>
                <option value="3">3+</option>
                <option value="4">4+</option>
                <option value="5">5+</option>
              </select>
            </div>

            {/* Min Price */}
            <div>
              <label className="block text-sm font-medium text-gray-700 mb-1">
                Min Price
              </label>
              <input
                type="number"
                name="minPrice"
                value={localFilters.minPrice || ''}
                onChange={handleInputChange}
                placeholder="No min"
                className="input-field"
              />
            </div>

            {/* Max Price */}
            <div>
              <label className="block text-sm font-medium text-gray-700 mb-1">
                Max Price
              </label>
              <input
                type="number"
                name="maxPrice"
                value={localFilters.maxPrice || ''}
                onChange={handleInputChange}
                placeholder="No max"
                className="input-field"
              />
            </div>

            {/* Sort By */}
            <div>
              <label className="block text-sm font-medium text-gray-700 mb-1">
                Sort By
              </label>
              <select
                name="sortBy"
                value={localFilters.sortBy || 'date'}
                onChange={handleInputChange}
                className="input-field"
              >
                <option value="date">Newest First</option>
                <option value="price">Price: Low to High</option>
                <option value="bedrooms">Bedrooms</option>
              </select>
            </div>
          </div>
          
          <div className="mt-4 flex justify-end">
            <button
              type="button"
              onClick={handleSubmit}
              className="btn-primary"
            >
              Apply Filters
            </button>
          </div>
        </div>
      )}
    </div>
  );
};

export default PropertyFilters;
