import { useState } from 'react';
import { useNavigate } from 'react-router-dom';
import { FiSearch, FiHome, FiHeart, FiShield } from 'react-icons/fi';

const HomePage = () => {
  const navigate = useNavigate();
  const [searchTerm, setSearchTerm] = useState('');

  const handleSearch = (e) => {
    e.preventDefault();
    navigate(`/properties?searchTerm=${encodeURIComponent(searchTerm)}`);
  };

  const features = [
    {
      icon: <FiSearch className="h-8 w-8" />,
      title: 'Easy Search',
      description: 'Find your perfect property with our powerful search filters.'
    },
    {
      icon: <FiHeart className="h-8 w-8" />,
      title: 'Save Favorites',
      description: 'Create an account to save and compare your favorite properties.'
    },
    {
      icon: <FiHome className="h-8 w-8" />,
      title: 'Wide Selection',
      description: 'Browse thousands of properties for sale and rent.'
    },
    {
      icon: <FiShield className="h-8 w-8" />,
      title: 'Trusted Listings',
      description: 'All properties are verified for your peace of mind.'
    }
  ];

  return (
    <div>
      {/* Hero Section */}
      <section 
        className="relative bg-cover bg-center py-32"
        style={{
          backgroundImage: 'linear-gradient(rgba(0, 0, 0, 0.5), rgba(0, 0, 0, 0.5)), url(https://images.unsplash.com/photo-1600596542815-ffad4c1539a9?w=1920)'
        }}
      >
        <div className="container-custom text-center text-white">
          <h1 className="text-4xl md:text-6xl font-bold mb-6">
            Find Your Dream Home
          </h1>
          <p className="text-xl md:text-2xl mb-8 text-gray-200">
            Discover the perfect property from our extensive listings
          </p>
          
          {/* Search Box */}
          <form onSubmit={handleSearch} className="max-w-3xl mx-auto">
            <div className="flex flex-col md:flex-row gap-4 bg-white p-4 rounded-xl shadow-lg">
              <div className="flex-1 relative">
                <FiSearch className="absolute left-3 top-1/2 transform -translate-y-1/2 text-gray-400 h-5 w-5" />
                <input
                  type="text"
                  value={searchTerm}
                  onChange={(e) => setSearchTerm(e.target.value)}
                  placeholder="Enter suburb, city, or property type..."
                  className="w-full pl-10 pr-4 py-3 border border-gray-300 rounded-lg focus:outline-none focus:ring-2 focus:ring-primary-500 text-gray-800"
                />
              </div>
              <button type="submit" className="btn-primary py-3 px-8">
                Search Properties
              </button>
            </div>
          </form>
          
          {/* Quick Links */}
          <div className="mt-8 flex flex-wrap justify-center gap-4">
            <button 
              onClick={() => navigate('/properties?listingType=0')}
              className="bg-white/20 hover:bg-white/30 text-white px-6 py-2 rounded-full transition-colors"
            >
              Properties for Sale
            </button>
            <button 
              onClick={() => navigate('/properties?listingType=1')}
              className="bg-white/20 hover:bg-white/30 text-white px-6 py-2 rounded-full transition-colors"
            >
              Properties for Rent
            </button>
          </div>
        </div>
      </section>

      {/* Features Section */}
      <section className="py-16 bg-white">
        <div className="container-custom">
          <h2 className="text-3xl font-bold text-center text-gray-800 mb-12">
            Why Choose Us
          </h2>
          <div className="grid grid-cols-1 md:grid-cols-2 lg:grid-cols-4 gap-8">
            {features.map((feature, index) => (
              <div 
                key={index} 
                className="text-center p-6 rounded-xl hover:shadow-lg transition-shadow"
              >
                <div className="inline-flex items-center justify-center w-16 h-16 bg-primary-100 text-primary-600 rounded-full mb-4">
                  {feature.icon}
                </div>
                <h3 className="text-xl font-semibold text-gray-800 mb-2">
                  {feature.title}
                </h3>
                <p className="text-gray-600">
                  {feature.description}
                </p>
              </div>
            ))}
          </div>
        </div>
      </section>

      {/* CTA Section */}
      <section className="py-16 bg-primary-600">
        <div className="container-custom text-center text-white">
          <h2 className="text-3xl font-bold mb-4">
            Ready to Find Your Perfect Home?
          </h2>
          <p className="text-xl mb-8 text-primary-100">
            Start browsing our extensive collection of properties today
          </p>
          <button 
            onClick={() => navigate('/properties')}
            className="bg-white text-primary-600 px-8 py-3 rounded-lg font-semibold hover:bg-gray-100 transition-colors"
          >
            Browse All Properties
          </button>
        </div>
      </section>

      {/* Stats Section */}
      <section className="py-16 bg-gray-50">
        <div className="container-custom">
          <div className="grid grid-cols-2 md:grid-cols-4 gap-8 text-center">
            <div>
              <div className="text-4xl font-bold text-primary-600 mb-2">500+</div>
              <div className="text-gray-600">Properties Listed</div>
            </div>
            <div>
              <div className="text-4xl font-bold text-primary-600 mb-2">50+</div>
              <div className="text-gray-600">Suburbs Covered</div>
            </div>
            <div>
              <div className="text-4xl font-bold text-primary-600 mb-2">1000+</div>
              <div className="text-gray-600">Happy Customers</div>
            </div>
            <div>
              <div className="text-4xl font-bold text-primary-600 mb-2">24/7</div>
              <div className="text-gray-600">Customer Support</div>
            </div>
          </div>
        </div>
      </section>
    </div>
  );
};

export default HomePage;
