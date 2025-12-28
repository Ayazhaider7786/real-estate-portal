import { Link } from 'react-router-dom';
import { FiHome, FiMail, FiPhone, FiMapPin } from 'react-icons/fi';

const Footer = () => {
  return (
    <footer className="bg-gray-900 text-gray-300">
      <div className="container-custom py-12">
        <div className="grid grid-cols-1 md:grid-cols-4 gap-8">
          {/* Brand */}
          <div className="space-y-4">
            <div className="flex items-center space-x-2">
              <FiHome className="h-8 w-8 text-primary-500" />
              <span className="text-xl font-bold text-white">RealEstate</span>
            </div>
            <p className="text-sm">
              Find your dream home with our comprehensive real estate portal. 
              Browse thousands of properties and save your favorites.
            </p>
          </div>

          {/* Quick Links */}
          <div>
            <h3 className="text-white font-semibold mb-4">Quick Links</h3>
            <ul className="space-y-2">
              <li>
                <Link to="/" className="hover:text-primary-400 transition-colors">
                  Home
                </Link>
              </li>
              <li>
                <Link to="/properties" className="hover:text-primary-400 transition-colors">
                  Properties
                </Link>
              </li>
              <li>
                <Link to="/properties?listingType=0" className="hover:text-primary-400 transition-colors">
                  For Sale
                </Link>
              </li>
              <li>
                <Link to="/properties?listingType=1" className="hover:text-primary-400 transition-colors">
                  For Rent
                </Link>
              </li>
            </ul>
          </div>

          {/* Property Types */}
          <div>
            <h3 className="text-white font-semibold mb-4">Property Types</h3>
            <ul className="space-y-2">
              <li>
                <Link to="/properties?minBedrooms=1" className="hover:text-primary-400 transition-colors">
                  Apartments
                </Link>
              </li>
              <li>
                <Link to="/properties?minBedrooms=3" className="hover:text-primary-400 transition-colors">
                  Houses
                </Link>
              </li>
              <li>
                <Link to="/properties?minBedrooms=4" className="hover:text-primary-400 transition-colors">
                  Luxury Homes
                </Link>
              </li>
              <li>
                <Link to="/properties" className="hover:text-primary-400 transition-colors">
                  Commercial
                </Link>
              </li>
            </ul>
          </div>

          {/* Contact */}
          <div>
            <h3 className="text-white font-semibold mb-4">Contact Us</h3>
            <ul className="space-y-3">
              <li className="flex items-center space-x-2">
                <FiMapPin className="h-5 w-5 text-primary-500" />
                <span>123 Real Estate Ave, Sydney NSW 2000</span>
              </li>
              <li className="flex items-center space-x-2">
                <FiPhone className="h-5 w-5 text-primary-500" />
                <span>+61 2 1234 5678</span>
              </li>
              <li className="flex items-center space-x-2">
                <FiMail className="h-5 w-5 text-primary-500" />
                <span>info@realestate.com</span>
              </li>
            </ul>
          </div>
        </div>

        <div className="border-t border-gray-800 mt-8 pt-8 text-center text-sm">
          <p>&copy; {new Date().getFullYear()} RealEstate Portal. All rights reserved.</p>
        </div>
      </div>
    </footer>
  );
};

export default Footer;
