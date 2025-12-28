# Real Estate Search Portal

A full-stack real estate portal where buyers can search and explore properties, save their favorites, and return later to view saved listings.

## 🏗️ Architecture

```
real-estate-portal/
├── backend/                    # .NET 9 Web API
│   └── RealEstateAPI/
│       ├── Controllers/        # API endpoints
│       ├── Services/           # Business logic
│       ├── Repositories/       # Data access layer
│       ├── Models/             # Entity models
│       ├── DTOs/               # Data transfer objects
│       ├── Data/               # DbContext & Seeder
│       └── Mappings/           # AutoMapper profiles
│
└── frontend/                   # React + Vite + Tailwind CSS
    └── src/
        ├── api/                # Axios API services
        ├── components/         # Reusable UI components
        ├── context/            # React Context (Auth)
        └── pages/              # Page components
```

## 🚀 Features

### Public Access
- ✅ Property search with advanced filters
- ✅ View property details with image gallery
- ✅ Filter by price, bedrooms, suburb, city, listing type
- ✅ Pagination and sorting

### Buyer Access (after login)
- ✅ User registration and login (JWT authentication)
- ✅ Save/unsave properties to favorites
- ✅ View "My Favorites" list
- ✅ Protected routes

## 🛠️ Tech Stack

### Backend
- .NET 9 Web API
- Entity Framework Core
- SQL Server / PostgreSQL
- JWT Authentication
- AutoMapper
- Swagger/OpenAPI

### Frontend
- React 18
- Vite
- React Router v6
- Axios
- Tailwind CSS
- React Icons
- React Toastify

## 📋 Prerequisites

- [.NET 9 SDK](https://dotnet.microsoft.com/download/dotnet/9.0)
- [Node.js](https://nodejs.org/) (v18 or later)
- [SQL Server](https://www.microsoft.com/sql-server) or [PostgreSQL](https://www.postgresql.org/)

## 🏃‍♂️ Getting Started

### Backend Setup

1. **Navigate to the backend directory:**
   ```bash
   cd backend/RealEstateAPI
   ```

2. **Update the connection string in `appsettings.json`:**
   
   For SQL Server:
   ```json
   "ConnectionStrings": {
     "DefaultConnection": "Server=(localdb)\\mssqllocaldb;Database=RealEstateDB;Trusted_Connection=True;"
   }
   ```
   
   For PostgreSQL (update Program.cs to use `UseNpgsql`):
   ```json
   "ConnectionStrings": {
     "PostgresConnection": "Host=localhost;Port=5432;Database=RealEstateDB;Username=postgres;Password=yourpassword"
   }
   ```

3. **Restore packages:**
   ```bash
   dotnet restore
   ```

4. **Create database migrations:**
   ```bash
   Add-Migration InitialCreate
   ```

5. **Apply migrations:**
   ```bash
   Update-Database
   ```

6. **Run the API:**
   ```bash
   dotnet run
   ```
   
   The API will start at `http://localhost:5000` (Swagger UI available at `/swagger`)

### Frontend Setup

1. **Navigate to the frontend directory:**
   ```bash
   cd frontend
   ```

2. **Install dependencies:**
   ```bash
   npm install
   ```

3. **Create `.env` file (optional):**
   ```env
   VITE_API_URL=http://localhost:5000/api
   ```

4. **Start the development server:**
   ```bash
   npm run dev
   ```
   
   The app will start at `http://localhost:3000`

## 📡 API Endpoints

### Authentication
| Method | Endpoint | Description |
|--------|----------|-------------|
| POST | `/api/auth/register` | Register a new user |
| POST | `/api/auth/login` | Login and get JWT token |
| GET | `/api/auth/me` | Get current user info |

### Properties
| Method | Endpoint | Description |
|--------|----------|-------------|
| GET | `/api/properties` | Get properties with filters |
| GET | `/api/properties/{id}` | Get property by ID |
| GET | `/api/properties/suburbs` | Get distinct suburbs |
| GET | `/api/properties/cities` | Get distinct cities |

### Favorites (Requires Authentication)
| Method | Endpoint | Description |
|--------|----------|-------------|
| GET | `/api/favorites` | Get user's favorites |
| POST | `/api/favorites/{propertyId}` | Toggle favorite |
| GET | `/api/favorites/{propertyId}/check` | Check if property is favorited |

## 🔍 Property Filter Parameters

| Parameter | Type | Description |
|-----------|------|-------------|
| searchTerm | string | Search in title, address, description |
| minPrice | decimal | Minimum price |
| maxPrice | decimal | Maximum price |
| minBedrooms | int | Minimum bedrooms |
| maxBedrooms | int | Maximum bedrooms |
| suburb | string | Filter by suburb |
| city | string | Filter by city |
| listingType | int | 0 = Sale, 1 = Rent |
| page | int | Page number (default: 1) |
| pageSize | int | Items per page (default: 12) |
| sortBy | string | Sort field (price, bedrooms, date) |
| sortDescending | bool | Sort direction |

## 🗄️ Database Schema

### Users
| Column | Type | Description |
|--------|------|-------------|
| Id | int | Primary key |
| Email | string | Unique email |
| PasswordHash | string | BCrypt hashed password |
| FirstName | string | Optional |
| LastName | string | Optional |
| CreatedAt | DateTime | Created timestamp |

### Properties
| Column | Type | Description |
|--------|------|-------------|
| Id | int | Primary key |
| Title | string | Property title |
| Address | string | Full address |
| City | string | City name |
| Suburb | string | Suburb name |
| PostCode | string | Postal code |
| Price | decimal | Property price |
| ListingType | enum | Sale or Rent |
| Bedrooms | int | Number of bedrooms |
| Bathrooms | int | Number of bathrooms |
| CarSpots | int | Parking spaces |
| Description | string | Property description |
| ImageUrls | string | Comma-separated URLs |
| PropertySize | int | Size in sqm |
| LandSize | int | Land size in sqm |
| IsActive | bool | Listing status |
| CreatedAt | DateTime | Created timestamp |

### Favorites
| Column | Type | Description |
|--------|------|-------------|
| Id | int | Primary key |
| UserId | int | Foreign key to Users |
| PropertyId | int | Foreign key to Properties |
| CreatedAt | DateTime | When favorited |

## 🔐 JWT Authentication

The API uses JWT Bearer authentication. After login, include the token in requests:

```
Authorization: Bearer <your-jwt-token>
```

Token settings can be configured in `appsettings.json`:
```json
"JwtSettings": {
  "SecretKey": "YourSuperSecretKeyThatIsAtLeast32CharactersLong!",
  "Issuer": "RealEstateAPI",
  "Audience": "RealEstateClient",
  "ExpirationInMinutes": 60
}
```

## 📸 Screenshots

### Home Page
- Hero section with search
- Feature highlights
- Call-to-action sections

### Property List
- Grid layout with property cards
- Advanced filter panel
- Pagination

### Property Detail
- Image gallery with navigation
- Property specifications
- Save to favorites button
- Share functionality

### Favorites Page
- List of saved properties
- Quick remove from favorites

## 🧪 Testing the API

1. Open Swagger UI at `http://localhost:5000/swagger`
2. Register a new user via POST `/api/auth/register`
3. Login via POST `/api/auth/login` to get JWT token
4. Click "Authorize" and enter: `Bearer <your-token>`
5. Test protected endpoints

## 📝 Sample API Requests

### Register
```bash
curl -X POST http://localhost:5000/api/auth/register \
  -H "Content-Type: application/json" \
  -d '{"email":"user@example.com","password":"password123","firstName":"John","lastName":"Doe"}'
```

### Login
```bash
curl -X POST http://localhost:5000/api/auth/login \
  -H "Content-Type: application/json" \
  -d '{"email":"user@example.com","password":"password123"}'
```

### Get Properties
```bash
curl "http://localhost:5000/api/properties?minBedrooms=2&maxPrice=1000000&listingType=0"
```

### Add to Favorites
```bash
curl -X POST http://localhost:5000/api/favorites/1 \
  -H "Authorization: Bearer <your-token>"
```

## 🐛 Troubleshooting

### Common Issues

1. **CORS errors**: Ensure the frontend URL is in the CORS policy in `Program.cs`

2. **Database connection fails**: Check connection string and ensure SQL Server/PostgreSQL is running

3. **JWT token invalid**: Ensure the secret key is at least 32 characters

4. **Migrations fail**: Delete the Migrations folder and recreate:
   ```bash
   Add-Migration InitialCreate
   Update-Database
   ```

## 📄 License

This project is for educational purposes.

## 👤 Author

Created as a full-stack coding challenge demonstration.
