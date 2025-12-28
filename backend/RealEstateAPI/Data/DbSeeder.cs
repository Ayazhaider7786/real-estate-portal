using RealEstateAPI.Models;

namespace RealEstateAPI.Data;

public static class DbSeeder
{
    public static async Task SeedAsync(ApplicationDbContext context)
    {
        if (context.Properties.Any())
        {
            return; // Database already seeded
        }
        
        var properties = new List<Property>
        {
            new Property
            {
                Title = "Modern Waterfront Apartment",
                Address = "123 Harbor View Drive, Unit 5A",
                City = "Sydney",
                Suburb = "Darling Harbour",
                PostCode = "2000",
                Price = 1250000,
                ListingType = ListingType.Sale,
                Bedrooms = 3,
                Bathrooms = 2,
                CarSpots = 2,
                Description = "Stunning waterfront apartment with panoramic harbor views. Features include floor-to-ceiling windows, modern kitchen with premium appliances, marble bathrooms, and a private balcony. Building amenities include pool, gym, and 24-hour concierge.",
                ImageUrls = "https://images.unsplash.com/photo-1502672260266-1c1ef2d93688?w=800,https://images.unsplash.com/photo-1560448204-e02f11c3d0e2?w=800,https://images.unsplash.com/photo-1484154218962-a197022b5858?w=800",
                PropertySize = 145,
                LandSize = null
            },
            new Property
            {
                Title = "Charming Victorian Terrace",
                Address = "45 Oxford Street",
                City = "Sydney",
                Suburb = "Paddington",
                PostCode = "2021",
                Price = 2100000,
                ListingType = ListingType.Sale,
                Bedrooms = 4,
                Bathrooms = 2,
                CarSpots = 1,
                Description = "Beautifully restored Victorian terrace house in the heart of Paddington. Original features include high ceilings, ornate fireplaces, and timber floors. Modern additions include a gourmet kitchen and landscaped courtyard garden.",
                ImageUrls = "https://images.unsplash.com/photo-1600596542815-ffad4c1539a9?w=800,https://images.unsplash.com/photo-1600585154340-be6161a56a0c?w=800,https://images.unsplash.com/photo-1600607687939-ce8a6c25118c?w=800",
                PropertySize = 180,
                LandSize = 220
            },
            new Property
            {
                Title = "Luxury Penthouse Suite",
                Address = "1 George Street, Level 45",
                City = "Sydney",
                Suburb = "Sydney CBD",
                PostCode = "2000",
                Price = 4500000,
                ListingType = ListingType.Sale,
                Bedrooms = 4,
                Bathrooms = 3,
                CarSpots = 3,
                Description = "Ultra-luxury penthouse with 360-degree views of Sydney Harbour and the city skyline. Features include private lift access, wine cellar, home theater, and a rooftop terrace with infinity pool.",
                ImageUrls = "https://images.unsplash.com/photo-1613490493576-7fde63acd811?w=800,https://images.unsplash.com/photo-1600047509807-ba8f99d2cdde?w=800",
                PropertySize = 320,
                LandSize = null
            },
            new Property
            {
                Title = "Cozy Studio in Surry Hills",
                Address = "78 Crown Street, Unit 12",
                City = "Sydney",
                Suburb = "Surry Hills",
                PostCode = "2010",
                Price = 550,
                ListingType = ListingType.Rent,
                Bedrooms = 0,
                Bathrooms = 1,
                CarSpots = 0,
                Description = "Stylish studio apartment in trendy Surry Hills. Walking distance to cafes, restaurants, and public transport. Features include built-in wardrobe, modern kitchenette, and shared rooftop terrace.",
                ImageUrls = "https://images.unsplash.com/photo-1522708323590-d24dbb6b0267?w=800",
                PropertySize = 35,
                LandSize = null
            },
            new Property
            {
                Title = "Family Home with Pool",
                Address = "25 Eucalyptus Lane",
                City = "Sydney",
                Suburb = "Mosman",
                PostCode = "2088",
                Price = 3200000,
                ListingType = ListingType.Sale,
                Bedrooms = 5,
                Bathrooms = 3,
                CarSpots = 2,
                Description = "Spacious family home in prestigious Mosman. Features include open-plan living, chef's kitchen, home office, and beautifully landscaped gardens with heated pool and outdoor entertaining area.",
                ImageUrls = "https://images.unsplash.com/photo-1564013799919-ab600027ffc6?w=800,https://images.unsplash.com/photo-1600566753190-17f0baa2a6c3?w=800",
                PropertySize = 280,
                LandSize = 650
            },
            new Property
            {
                Title = "Modern 2BR Apartment",
                Address = "200 Pacific Highway, Unit 803",
                City = "Sydney",
                Suburb = "North Sydney",
                PostCode = "2060",
                Price = 750,
                ListingType = ListingType.Rent,
                Bedrooms = 2,
                Bathrooms = 1,
                CarSpots = 1,
                Description = "Light-filled apartment with city views. Modern finishes, air conditioning, and access to building amenities including gym and pool. Short walk to North Sydney station.",
                ImageUrls = "https://images.unsplash.com/photo-1493809842364-78817add7ffb?w=800,https://images.unsplash.com/photo-1502672260266-1c1ef2d93688?w=800",
                PropertySize = 85,
                LandSize = null
            },
            new Property
            {
                Title = "Beachside Bungalow",
                Address = "15 Ocean Parade",
                City = "Sydney",
                Suburb = "Bondi Beach",
                PostCode = "2026",
                Price = 2800000,
                ListingType = ListingType.Sale,
                Bedrooms = 3,
                Bathrooms = 2,
                CarSpots = 1,
                Description = "Rare find! Original beach bungalow just steps from iconic Bondi Beach. North-facing courtyard, updated kitchen and bathrooms. Potential to renovate or rebuild (STCA).",
                ImageUrls = "https://images.unsplash.com/photo-1512917774080-9991f1c4c750?w=800,https://images.unsplash.com/photo-1600585154526-990dced4db0d?w=800",
                PropertySize = 120,
                LandSize = 350
            },
            new Property
            {
                Title = "Executive Townhouse",
                Address = "8 The Avenue",
                City = "Melbourne",
                Suburb = "South Yarra",
                PostCode = "3141",
                Price = 1850000,
                ListingType = ListingType.Sale,
                Bedrooms = 3,
                Bathrooms = 2,
                CarSpots = 2,
                Description = "Contemporary townhouse in sought-after South Yarra. Three levels of living with private courtyard, double lock-up garage, and rooftop terrace. Walk to Chapel Street shops and restaurants.",
                ImageUrls = "https://images.unsplash.com/photo-1600047509358-9dc75507daeb?w=800,https://images.unsplash.com/photo-1600566753086-00f18fb6b3ea?w=800",
                PropertySize = 165,
                LandSize = 180
            },
            new Property
            {
                Title = "Riverside Apartment",
                Address = "50 Riverside Drive, Unit 1502",
                City = "Brisbane",
                Suburb = "South Brisbane",
                PostCode = "4101",
                Price = 680000,
                ListingType = ListingType.Sale,
                Bedrooms = 2,
                Bathrooms = 2,
                CarSpots = 1,
                Description = "Stunning river views from this modern apartment. Open-plan living with stone benchtops, ducted air conditioning, and floor-to-ceiling windows. Resort-style facilities.",
                ImageUrls = "https://images.unsplash.com/photo-1560448204-e02f11c3d0e2?w=800",
                PropertySize = 95,
                LandSize = null
            },
            new Property
            {
                Title = "Luxury Villa with Views",
                Address = "12 Hilltop Crescent",
                City = "Perth",
                Suburb = "Peppermint Grove",
                PostCode = "6011",
                Price = 5500000,
                ListingType = ListingType.Sale,
                Bedrooms = 6,
                Bathrooms = 4,
                CarSpots = 4,
                Description = "Magnificent residence with panoramic river views. Features include home theater, wine cellar, infinity pool, and manicured gardens. Smart home technology throughout.",
                ImageUrls = "https://images.unsplash.com/photo-1613977257363-707ba9348227?w=800,https://images.unsplash.com/photo-1600607687644-c7171b42498f?w=800",
                PropertySize = 450,
                LandSize = 1200
            },
            new Property
            {
                Title = "Modern City Apartment",
                Address = "88 Collins Street, Unit 2201",
                City = "Melbourne",
                Suburb = "Melbourne CBD",
                PostCode = "3000",
                Price = 850,
                ListingType = ListingType.Rent,
                Bedrooms = 2,
                Bathrooms = 1,
                CarSpots = 1,
                Description = "Sleek apartment in the heart of Melbourne CBD. High-end finishes, building concierge, rooftop pool, and gym. Walking distance to Southern Cross Station.",
                ImageUrls = "https://images.unsplash.com/photo-1502672260266-1c1ef2d93688?w=800",
                PropertySize = 75,
                LandSize = null
            },
            new Property
            {
                Title = "Charming Cottage",
                Address = "34 Willow Street",
                City = "Adelaide",
                Suburb = "Norwood",
                PostCode = "5067",
                Price = 895000,
                ListingType = ListingType.Sale,
                Bedrooms = 3,
                Bathrooms = 1,
                CarSpots = 2,
                Description = "Delightful character cottage on quiet tree-lined street. Features include polished floors, period details, updated kitchen, and private rear garden.",
                ImageUrls = "https://images.unsplash.com/photo-1600585154340-be6161a56a0c?w=800",
                PropertySize = 130,
                LandSize = 400
            },
            new Property
            {
                Title = "Harbour View Apartment",
                Address = "22 Wharf Road, Unit 8",
                City = "Sydney",
                Suburb = "McMahons Point",
                PostCode = "2060",
                Price = 1100,
                ListingType = ListingType.Rent,
                Bedrooms = 2,
                Bathrooms = 1,
                CarSpots = 1,
                Description = "Charming apartment with spectacular harbour views. Quiet location, sunny aspect, and short walk to ferry and North Sydney.",
                ImageUrls = "https://images.unsplash.com/photo-1493809842364-78817add7ffb?w=800",
                PropertySize = 80,
                LandSize = null
            },
            new Property
            {
                Title = "Contemporary Eco Home",
                Address = "5 Greenway Drive",
                City = "Byron Bay",
                Suburb = "Byron Bay",
                PostCode = "2481",
                Price = 1950000,
                ListingType = ListingType.Sale,
                Bedrooms = 4,
                Bathrooms = 2,
                CarSpots = 2,
                Description = "Architecturally designed sustainable home. Solar panels, rainwater tanks, and passive cooling design. Surrounded by lush gardens with mountain views.",
                ImageUrls = "https://images.unsplash.com/photo-1600596542815-ffad4c1539a9?w=800,https://images.unsplash.com/photo-1600585154340-be6161a56a0c?w=800",
                PropertySize = 220,
                LandSize = 800
            },
            new Property
            {
                Title = "Investment Unit",
                Address = "150 Elizabeth Street, Unit 405",
                City = "Sydney",
                Suburb = "Sydney CBD",
                PostCode = "2000",
                Price = 520000,
                ListingType = ListingType.Sale,
                Bedrooms = 1,
                Bathrooms = 1,
                CarSpots = 0,
                Description = "Well-maintained one-bedroom unit ideal for investors. Currently tenanted with excellent rental return. Close to transport and amenities.",
                ImageUrls = "https://images.unsplash.com/photo-1522708323590-d24dbb6b0267?w=800",
                PropertySize = 48,
                LandSize = null
            },
            new Property
            {
                Title = "Renovated Queenslander",
                Address = "28 Jacaranda Avenue",
                City = "Brisbane",
                Suburb = "New Farm",
                PostCode = "4005",
                Price = 1650000,
                ListingType = ListingType.Sale,
                Bedrooms = 4,
                Bathrooms = 2,
                CarSpots = 2,
                Description = "Stunning renovated Queenslander combining period charm with modern luxury. Wraparound verandas, high ceilings, and designer kitchen. Walking distance to New Farm Park.",
                ImageUrls = "https://images.unsplash.com/photo-1600047509807-ba8f99d2cdde?w=800,https://images.unsplash.com/photo-1600566753190-17f0baa2a6c3?w=800",
                PropertySize = 200,
                LandSize = 500
            },
            new Property
            {
                Title = "Ski Lodge Retreat",
                Address = "15 Alpine Way",
                City = "Jindabyne",
                Suburb = "Jindabyne",
                PostCode = "2627",
                Price = 1200000,
                ListingType = ListingType.Sale,
                Bedrooms = 5,
                Bathrooms = 3,
                CarSpots = 2,
                Description = "Ultimate ski retreat with lake and mountain views. Wood fireplace, spacious living areas, and underfloor heating. Close to ski lifts and town center.",
                ImageUrls = "https://images.unsplash.com/photo-1518780664697-55e3ad937233?w=800",
                PropertySize = 240,
                LandSize = 700
            },
            new Property
            {
                Title = "Granny Flat for Rent",
                Address = "10A Garden Street",
                City = "Sydney",
                Suburb = "Marrickville",
                PostCode = "2204",
                Price = 400,
                ListingType = ListingType.Rent,
                Bedrooms = 1,
                Bathrooms = 1,
                CarSpots = 0,
                Description = "Self-contained granny flat in quiet backyard setting. Kitchenette, private entrance, and outdoor area. Bills included. No pets.",
                ImageUrls = "https://images.unsplash.com/photo-1522708323590-d24dbb6b0267?w=800",
                PropertySize = 30,
                LandSize = null
            },
            new Property
            {
                Title = "Warehouse Conversion",
                Address = "42 Factory Lane, Unit 3",
                City = "Melbourne",
                Suburb = "Collingwood",
                PostCode = "3066",
                Price = 980000,
                ListingType = ListingType.Sale,
                Bedrooms = 2,
                Bathrooms = 1,
                CarSpots = 1,
                Description = "Industrial chic warehouse conversion with soaring ceilings and exposed brick. Mezzanine bedroom, polished concrete floors, and north-facing courtyard.",
                ImageUrls = "https://images.unsplash.com/photo-1560448204-e02f11c3d0e2?w=800",
                PropertySize = 110,
                LandSize = null
            },
            new Property
            {
                Title = "Premium Office Space",
                Address = "100 Market Street, Level 15",
                City = "Sydney",
                Suburb = "Sydney CBD",
                PostCode = "2000",
                Price = 15000,
                ListingType = ListingType.Rent,
                Bedrooms = 0,
                Bathrooms = 2,
                CarSpots = 5,
                Description = "Grade A office space with harbour views. Fully fitted out with meeting rooms, open plan area, and kitchen facilities. Available now.",
                ImageUrls = "https://images.unsplash.com/photo-1497366216548-37526070297c?w=800",
                PropertySize = 350,
                LandSize = null
            }
        };
        
        await context.Properties.AddRangeAsync(properties);
        await context.SaveChangesAsync();
    }
}
