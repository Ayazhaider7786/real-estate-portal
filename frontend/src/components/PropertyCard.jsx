import { Link } from 'react-router-dom';
import { FiHeart, FiMapPin } from 'react-icons/fi';
import { IoBedOutline, IoWaterOutline, IoCarOutline } from 'react-icons/io5';
import { useAuth } from '../context/AuthContext';
import { toast } from 'react-toastify';
import favoritesApi from '../api/favoritesApi';

const PropertyCard = ({ property, onFavoriteToggle }) => {
  const { isAuthenticated } = useAuth();
  
  const formatPrice = (price, listingType) => {
    if (listingType === 'Rent') {
      return `$${price.toLocaleString()}/week`;
    }
    return `$${price.toLocaleString()}`;
  };

  const handleFavoriteClick = async (e) => {
    e.preventDefault();
    e.stopPropagation();
    
    if (!isAuthenticated) {
      toast.info('Please login to save favorites');
      return;
    }

    try {
      const response = await favoritesApi.toggleFavorite(property.id);
      if (response.success) {
        toast.success(response.message);
        if (onFavoriteToggle) {
          onFavoriteToggle(property.id, response.isFavorite);
        }
      }
    } catch (error) {
      toast.error('Failed to update favorite');
    }
  };

  return (
    <Link to={`/properties/${property.id}`} className="card group">
      <div className="relative">
        <img
          src={property.thumbnailUrl || 'https://images.unsplash.com/photo-1564013799919-ab600027ffc6?w=800'}
          alt={property.title}
          className="w-full h-48 object-cover group-hover:scale-105 transition-transform duration-300"
        />
        <div className="absolute top-3 left-3">
          <span className={`px-3 py-1 rounded-full text-sm font-medium ${
            property.listingType === 'Rent' 
              ? 'bg-green-500 text-white' 
              : 'bg-blue-500 text-white'
          }`}>
            {property.listingType === 'Rent' ? 'For Rent' : 'For Sale'}
          </span>
        </div>
        <button
          onClick={handleFavoriteClick}
          className={`absolute top-3 right-3 p-2 rounded-full transition-colors ${
            property.isFavorite 
              ? 'bg-red-500 text-white' 
              : 'bg-white text-gray-600 hover:bg-red-50 hover:text-red-500'
          }`}
        >
          <FiHeart className={`h-5 w-5 ${property.isFavorite ? 'fill-current' : ''}`} />
        </button>
      </div>
      
      <div className="p-4">
        <div className="text-2xl font-bold text-primary-600 mb-2">
          {formatPrice(property.price, property.listingType)}
        </div>
        
        <h3 className="text-lg font-semibold text-gray-800 mb-2 line-clamp-1">
          {property.title}
        </h3>
        
        <div className="flex items-center text-gray-500 text-sm mb-4">
          <FiMapPin className="h-4 w-4 mr-1" />
          <span className="line-clamp-1">{property.address}, {property.suburb}</span>
        </div>
        
        <div className="flex items-center justify-between text-gray-600 border-t pt-4">
          <div className="flex items-center space-x-1">
            <IoBedOutline className="h-5 w-5" />
            <span>{property.bedrooms}</span>
          </div>
          <div className="flex items-center space-x-1">
            <IoWaterOutline className="h-5 w-5" />
            <span>{property.bathrooms}</span>
          </div>
          <div className="flex items-center space-x-1">
            <IoCarOutline className="h-5 w-5" />
            <span>{property.carSpots}</span>
          </div>
        </div>
      </div>
    </Link>
  );
};

export default PropertyCard;
