import { useState, useEffect } from 'react';
import { useSearchParams } from 'react-router-dom';
import PropertyCard from '../components/PropertyCard';
import PropertyFilters from '../components/PropertyFilters';
import Pagination from '../components/Pagination';
import propertyApi from '../api/propertyApi';

const PropertyListPage = () => {
  const [searchParams, setSearchParams] = useSearchParams();
  const [properties, setProperties] = useState([]);
  const [loading, setLoading] = useState(true);
  const [error, setError] = useState(null);
  const [pagination, setPagination] = useState({
    page: 1,
    pageSize: 12,
    totalCount: 0,
    totalPages: 0
  });

  const [filters, setFilters] = useState({
    searchTerm: searchParams.get('searchTerm') || '',
    minPrice: searchParams.get('minPrice') || '',
    maxPrice: searchParams.get('maxPrice') || '',
    minBedrooms: searchParams.get('minBedrooms') || '',
    maxBedrooms: searchParams.get('maxBedrooms') || '',
    suburb: searchParams.get('suburb') || '',
    city: searchParams.get('city') || '',
    listingType: searchParams.get('listingType') || '',
    sortBy: searchParams.get('sortBy') || 'date',
    sortDescending: searchParams.get('sortDescending') !== 'false',
    page: parseInt(searchParams.get('page')) || 1,
    pageSize: 12
  });

  const fetchProperties = async () => {
    setLoading(true);
    setError(null);
    
    try {
      const result = await propertyApi.getProperties(filters);
      setProperties(result.items);
      setPagination({
        page: result.page,
        pageSize: result.pageSize,
        totalCount: result.totalCount,
        totalPages: result.totalPages
      });
    } catch (err) {
      setError('Failed to load properties. Please try again.');
      console.error('Error fetching properties:', err);
    } finally {
      setLoading(false);
    }
  };

  useEffect(() => {
    fetchProperties();
    
    // Update URL params
    const params = new URLSearchParams();
    Object.entries(filters).forEach(([key, value]) => {
      if (value !== '' && value !== null && value !== undefined) {
        params.set(key, value);
      }
    });
    setSearchParams(params);
  }, [filters]);

  const handleFilterChange = (newFilters) => {
    setFilters(prev => ({ ...prev, ...newFilters, page: 1 }));
  };

  const handlePageChange = (page) => {
    setFilters(prev => ({ ...prev, page }));
    window.scrollTo({ top: 0, behavior: 'smooth' });
  };

  const handleFavoriteToggle = (propertyId, isFavorite) => {
    setProperties(prev => 
      prev.map(p => 
        p.id === propertyId ? { ...p, isFavorite } : p
      )
    );
  };

  return (
    <div className="container-custom py-8">
      <div className="mb-8">
        <h1 className="text-3xl font-bold text-gray-800 mb-2">
          Find Your Perfect Property
        </h1>
        <p className="text-gray-600">
          {pagination.totalCount} properties available
        </p>
      </div>

      <PropertyFilters 
        filters={filters}
        onFilterChange={handleFilterChange}
        onSearch={fetchProperties}
      />

      {loading ? (
        <div className="flex justify-center items-center py-20">
          <div className="animate-spin rounded-full h-12 w-12 border-t-2 border-b-2 border-primary-600"></div>
        </div>
      ) : error ? (
        <div className="text-center py-20">
          <p className="text-red-500 mb-4">{error}</p>
          <button 
            onClick={fetchProperties}
            className="btn-primary"
          >
            Try Again
          </button>
        </div>
      ) : properties.length === 0 ? (
        <div className="text-center py-20">
          <div className="text-6xl mb-4">🏠</div>
          <h3 className="text-xl font-semibold text-gray-800 mb-2">
            No properties found
          </h3>
          <p className="text-gray-600 mb-4">
            Try adjusting your search filters
          </p>
          <button 
            onClick={() => handleFilterChange({
              searchTerm: '',
              minPrice: '',
              maxPrice: '',
              minBedrooms: '',
              suburb: '',
              city: '',
              listingType: ''
            })}
            className="btn-secondary"
          >
            Clear Filters
          </button>
        </div>
      ) : (
        <>
          <div className="grid grid-cols-1 md:grid-cols-2 lg:grid-cols-3 xl:grid-cols-4 gap-6">
            {properties.map(property => (
              <PropertyCard 
                key={property.id} 
                property={property}
                onFavoriteToggle={handleFavoriteToggle}
              />
            ))}
          </div>

          <Pagination
            currentPage={pagination.page}
            totalPages={pagination.totalPages}
            onPageChange={handlePageChange}
          />
        </>
      )}
    </div>
  );
};

export default PropertyListPage;
