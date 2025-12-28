import { useState, useEffect } from 'react';
import { useParams, useNavigate } from 'react-router-dom';
import { FiHeart, FiMapPin, FiShare2, FiArrowLeft, FiChevronLeft, FiChevronRight } from 'react-icons/fi';
import { IoBedOutline, IoWaterOutline, IoCarOutline, IoResizeOutline } from 'react-icons/io5';
import { useAuth } from '../context/AuthContext';
import { toast } from 'react-toastify';
import propertyApi from '../api/propertyApi';
import favoritesApi from '../api/favoritesApi';

const PropertyDetailPage = () => {
  const { id } = useParams();
  const navigate = useNavigate();
  const { isAuthenticated } = useAuth();
  
  const [property, setProperty] = useState(null);
  const [loading, setLoading] = useState(true);
  const [error, setError] = useState(null);
  const [currentImageIndex, setCurrentImageIndex] = useState(0);

  useEffect(() => {
    const fetchProperty = async () => {
      setLoading(true);
      try {
        const data = await propertyApi.getPropertyById(id);
        setProperty(data);
      } catch (err) {
        setError('Failed to load property details');
        console.error('Error fetching property:', err);
      } finally {
        setLoading(false);
      }
    };
    fetchProperty();
  }, [id]);

  const handleFavoriteToggle = async () => {
    if (!isAuthenticated) {
      toast.info('Please login to save favorites');
      navigate('/login');
      return;
    }

    try {
      const response = await favoritesApi.toggleFavorite(property.id);
      if (response.success) {
        setProperty(prev => ({ ...prev, isFavorite: response.isFavorite }));
        toast.success(response.message);
      }
    } catch (err) {
      toast.error('Failed to update favorite');
    }
  };

  const handleShare = () => {
    if (navigator.share) {
      navigator.share({
        title: property.title,
        text: `Check out this property: ${property.title}`,
        url: window.location.href
      });
    } else {
      navigator.clipboard.writeText(window.location.href);
      toast.success('Link copied to clipboard!');
    }
  };

  const formatPrice = (price, listingType) => {
    if (listingType === 'Rent') {
      return `$${price.toLocaleString()}/week`;
    }
    return `$${price.toLocaleString()}`;
  };

  const nextImage = () => {
    if (property?.imageUrls?.length > 1) {
      setCurrentImageIndex((prev) => 
        prev === property.imageUrls.length - 1 ? 0 : prev + 1
      );
    }
  };

  const prevImage = () => {
    if (property?.imageUrls?.length > 1) {
      setCurrentImageIndex((prev) => 
        prev === 0 ? property.imageUrls.length - 1 : prev - 1
      );
    }
  };

  if (loading) {
    return (
      <div className="min-h-screen flex items-center justify-center">
        <div className="animate-spin rounded-full h-12 w-12 border-t-2 border-b-2 border-primary-600"></div>
      </div>
    );
  }

  if (error || !property) {
    return (
      <div className="min-h-screen flex flex-col items-center justify-center">
        <p className="text-red-500 mb-4">{error || 'Property not found'}</p>
        <button onClick={() => navigate('/properties')} className="btn-primary">
          Back to Properties
        </button>
      </div>
    );
  }

  const images = property.imageUrls?.length > 0 
    ? property.imageUrls 
    : ['https://images.unsplash.com/photo-1564013799919-ab600027ffc6?w=1200'];

  return (
    <div className="min-h-screen bg-gray-50">
      {/* Back Button */}
      <div className="container-custom py-4">
        <button 
          onClick={() => navigate(-1)}
          className="flex items-center text-gray-600 hover:text-primary-600 transition-colors"
        >
          <FiArrowLeft className="mr-2" />
          Back to listings
        </button>
      </div>

      {/* Image Gallery */}
      <div className="relative bg-gray-900">
        <div className="container-custom">
          <div className="relative h-[400px] md:h-[500px]">
            <img
              src={images[currentImageIndex]}
              alt={`${property.title} - Image ${currentImageIndex + 1}`}
              className="w-full h-full object-cover"
            />
            
            {images.length > 1 && (
              <>
                <button
                  onClick={prevImage}
                  className="absolute left-4 top-1/2 transform -translate-y-1/2 bg-white/80 hover:bg-white p-2 rounded-full shadow-lg transition-colors"
                >
                  <FiChevronLeft className="h-6 w-6" />
                </button>
                <button
                  onClick={nextImage}
                  className="absolute right-4 top-1/2 transform -translate-y-1/2 bg-white/80 hover:bg-white p-2 rounded-full shadow-lg transition-colors"
                >
                  <FiChevronRight className="h-6 w-6" />
                </button>
                
                {/* Image Counter */}
                <div className="absolute bottom-4 left-1/2 transform -translate-x-1/2 bg-black/60 text-white px-4 py-2 rounded-full text-sm">
                  {currentImageIndex + 1} / {images.length}
                </div>
              </>
            )}
          </div>
        </div>
      </div>

      {/* Property Details */}
      <div className="container-custom py-8">
        <div className="grid grid-cols-1 lg:grid-cols-3 gap-8">
          {/* Main Content */}
          <div className="lg:col-span-2">
            {/* Header */}
            <div className="bg-white rounded-xl shadow-md p-6 mb-6">
              <div className="flex flex-wrap justify-between items-start gap-4 mb-4">
                <div>
                  <span className={`inline-block px-3 py-1 rounded-full text-sm font-medium mb-2 ${
                    property.listingType === 'Rent' 
                      ? 'bg-green-100 text-green-700' 
                      : 'bg-blue-100 text-blue-700'
                  }`}>
                    {property.listingType === 'Rent' ? 'For Rent' : 'For Sale'}
                  </span>
                  <h1 className="text-2xl md:text-3xl font-bold text-gray-800">
                    {property.title}
                  </h1>
                </div>
                <div className="text-right">
                  <p className="text-3xl font-bold text-primary-600">
                    {formatPrice(property.price, property.listingType)}
                  </p>
                </div>
              </div>

              <div className="flex items-center text-gray-600 mb-6">
                <FiMapPin className="h-5 w-5 mr-2" />
                <span>{property.address}, {property.suburb}, {property.city} {property.postCode}</span>
              </div>

              {/* Key Features */}
              <div className="grid grid-cols-2 md:grid-cols-4 gap-4">
                <div className="flex items-center space-x-2 p-3 bg-gray-50 rounded-lg">
                  <IoBedOutline className="h-6 w-6 text-primary-600" />
                  <div>
                    <p className="font-semibold">{property.bedrooms}</p>
                    <p className="text-sm text-gray-500">Bedrooms</p>
                  </div>
                </div>
                <div className="flex items-center space-x-2 p-3 bg-gray-50 rounded-lg">
                  <IoWaterOutline className="h-6 w-6 text-primary-600" />
                  <div>
                    <p className="font-semibold">{property.bathrooms}</p>
                    <p className="text-sm text-gray-500">Bathrooms</p>
                  </div>
                </div>
                <div className="flex items-center space-x-2 p-3 bg-gray-50 rounded-lg">
                  <IoCarOutline className="h-6 w-6 text-primary-600" />
                  <div>
                    <p className="font-semibold">{property.carSpots}</p>
                    <p className="text-sm text-gray-500">Parking</p>
                  </div>
                </div>
                {property.propertySize && (
                  <div className="flex items-center space-x-2 p-3 bg-gray-50 rounded-lg">
                    <IoResizeOutline className="h-6 w-6 text-primary-600" />
                    <div>
                      <p className="font-semibold">{property.propertySize}m²</p>
                      <p className="text-sm text-gray-500">Size</p>
                    </div>
                  </div>
                )}
              </div>
            </div>

            {/* Description */}
            <div className="bg-white rounded-xl shadow-md p-6 mb-6">
              <h2 className="text-xl font-bold text-gray-800 mb-4">Description</h2>
              <p className="text-gray-600 whitespace-pre-line leading-relaxed">
                {property.description}
              </p>
            </div>

            {/* Property Details */}
            <div className="bg-white rounded-xl shadow-md p-6">
              <h2 className="text-xl font-bold text-gray-800 mb-4">Property Details</h2>
              <div className="grid grid-cols-2 gap-4">
                <div className="flex justify-between py-2 border-b">
                  <span className="text-gray-600">Property Type</span>
                  <span className="font-medium">{property.listingType === 'Rent' ? 'Rental' : 'For Sale'}</span>
                </div>
                <div className="flex justify-between py-2 border-b">
                  <span className="text-gray-600">City</span>
                  <span className="font-medium">{property.city}</span>
                </div>
                <div className="flex justify-between py-2 border-b">
                  <span className="text-gray-600">Suburb</span>
                  <span className="font-medium">{property.suburb}</span>
                </div>
                {property.postCode && (
                  <div className="flex justify-between py-2 border-b">
                    <span className="text-gray-600">Post Code</span>
                    <span className="font-medium">{property.postCode}</span>
                  </div>
                )}
                {property.propertySize && (
                  <div className="flex justify-between py-2 border-b">
                    <span className="text-gray-600">Property Size</span>
                    <span className="font-medium">{property.propertySize} m²</span>
                  </div>
                )}
                {property.landSize && (
                  <div className="flex justify-between py-2 border-b">
                    <span className="text-gray-600">Land Size</span>
                    <span className="font-medium">{property.landSize} m²</span>
                  </div>
                )}
              </div>
            </div>
          </div>

          {/* Sidebar */}
          <div className="lg:col-span-1">
            <div className="bg-white rounded-xl shadow-md p-6 sticky top-24">
              <div className="space-y-4">
                <button
                  onClick={handleFavoriteToggle}
                  className={`w-full flex items-center justify-center space-x-2 py-3 px-4 rounded-lg font-medium transition-colors ${
                    property.isFavorite
                      ? 'bg-red-50 text-red-600 border-2 border-red-600'
                      : 'bg-gray-50 text-gray-700 border-2 border-gray-200 hover:border-red-600 hover:text-red-600'
                  }`}
                >
                  <FiHeart className={`h-5 w-5 ${property.isFavorite ? 'fill-current' : ''}`} />
                  <span>{property.isFavorite ? 'Saved to Favorites' : 'Save to Favorites'}</span>
                </button>

                <button
                  onClick={handleShare}
                  className="w-full flex items-center justify-center space-x-2 py-3 px-4 rounded-lg font-medium bg-gray-50 text-gray-700 border-2 border-gray-200 hover:border-primary-600 hover:text-primary-600 transition-colors"
                >
                  <FiShare2 className="h-5 w-5" />
                  <span>Share Property</span>
                </button>

                <div className="pt-4 border-t">
                  <h3 className="font-semibold text-gray-800 mb-2">Interested in this property?</h3>
                  <p className="text-sm text-gray-600 mb-4">
                    Contact us for more information or to schedule a viewing.
                  </p>
                  <button className="w-full btn-primary">
                    Contact Agent
                  </button>
                </div>

                <div className="pt-4 border-t text-sm text-gray-500">
                  <p>Listed on: {new Date(property.createdAt).toLocaleDateString()}</p>
                  <p>Property ID: #{property.id}</p>
                </div>
              </div>
            </div>
          </div>
        </div>
      </div>
    </div>
  );
};

export default PropertyDetailPage;
