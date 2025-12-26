# Product Management API

A RESTful API for managing products and categories using ASP.NET Core Web API. The API supports full CRUD operations with Redis caching, MongoDB storage, JWT authentication, and comprehensive API documentation.

## Features

- **Clean Architecture**: Organized into Core, Application, Infrastructure, and API layers
- **CRUD Operations**: Full support for products and categories (Create, Read, Update, Delete)
- **MongoDB Integration**: Data persistence using MongoDB
- **Redis Caching**: Efficient caching for improved performance
- **JWT Authentication**: Secure API endpoints with JWT-based authentication
- **Swagger/OpenAPI**: Interactive API documentation
- **Global Exception Handling**: Consistent error responses
- **Serilog Logging**: Structured logging with console output
- **FluentValidation**: Model validation with comprehensive rules
- **Mapster**: Object mapping between entities and DTOs
- **MediatR**: Command and Query pattern implementation
- **API Versioning**: URL-based API versioning (v1)

## Prerequisites

- .NET 9 SDK or later
- MongoDB (local or cloud instance)
- Redis (local or cloud instance)
- Visual Studio 2022 or VS Code
- Postman (for API testing)

## Project Structure

```
ProductManagementAPI/
├── ProductManagementAPI.Core/          # Domain/Entities layer
│   ├── Entities/                       # Domain models
│   └── Interfaces/                     # Repository and service interfaces
├── ProductManagementAPI.Application/   # Business logic layer
│   ├── DTOs/                          # Data transfer objects
│   ├── Features/                      # MediatR commands and queries
│   ├── Mappings/                      # Mapster configuration
│   └── Validations/                   # FluentValidation rules
├── ProductManagementAPI.Infrastructure/# Data access and external services
│   ├── Authentication/                # JWT token service
│   ├── Caching/                       # Redis cache implementation
│   └── Persistence/                   # MongoDB repository
└── ProductManagementAPI.API/           # Web API layer
    ├── Controllers/                   # API endpoints
    ├── Middleware/                    # Exception handling middleware
    └── Config/                        # Service configuration
```

## Installation & Setup

### 1. Prerequisites Setup

#### MongoDB
```bash
# Using Docker
docker run -d -p 27017:27017 --name mongodb mongo:latest

# Or use MongoDB Atlas (cloud)
```

#### Redis
```bash
# Using Docker
docker run -d -p 6379:6379 --name redis redis:latest

# Or use Redis Cloud
```

### 2. Clone and Restore Dependencies

```bash
cd ProductManagementAPI
dotnet restore
```

### 3. Configure Settings

Update `appsettings.json` with your connection strings:

```json
{
  "MongoDB": {
    "ConnectionString": "mongodb://localhost:27017",
    "DatabaseName": "ProductManagementDB"
  },
  "Redis": {
    "ConnectionString": "localhost:6379"
  },
  "Jwt": {
    "SecretKey": "your-secret-key-must-be-at-least-32-characters-long-for-hmacsha256",
    "Issuer": "ProductManagementAPI",
    "Audience": "ProductManagementAPI",
    "ExpirationMinutes": 60
  }
}
```

### 4. Build the Project

```bash
dotnet build
```

### 5. Run the API

```bash
cd ProductManagementAPI.API
dotnet run
```

The API will be available at `https://localhost:7020`

Access Swagger UI: `https://localhost:7020`

## API Endpoints

### Authentication
- `POST /api/v1/auth/register` - Register a new user
- `POST /api/v1/auth/login` - Login and get JWT token

### Categories
- `GET /api/v1/categories` - Get all categories
- `GET /api/v1/categories/{id}` - Get category by ID
- `POST /api/v1/categories` - Create new category
- `PUT /api/v1/categories/{id}` - Update category
- `DELETE /api/v1/categories/{id}` - Delete category

### Products
- `GET /api/v1/products` - Get all products
- `GET /api/v1/products/{id}` - Get product by ID
- `POST /api/v1/products` - Create new product
- `PUT /api/v1/products/{id}` - Update product
- `DELETE /api/v1/products/{id}` - Delete product

## Testing with Postman

1. Import `ProductManagementAPI.postman_collection.json` into Postman
2. Set the `baseUrl` variable to your API URL
3. Execute the requests in the following order:
   - Register User
   - Login User (saves token automatically)
   - Create Category
   - Create Product
   - Get All Products
   - Update Product
   - Delete Product

## Deployment to IIS

### Prerequisites
- Windows Server with IIS installed
- .NET Hosting Bundle installed

### Steps

1. **Publish the Application**
```bash
cd ProductManagementAPI.API
dotnet publish -c Release -o "C:\deploy\ProductManagementAPI"
```

2. **Create IIS Application Pool**
- Open IIS Manager
- Create new Application Pool with .NET CLR version: "No Managed Code"

3. **Create IIS Website**
- Create new Website pointing to `C:\deploy\ProductManagementAPI`
- Assign the application pool created above

4. **Update Web Configuration**
- Ensure `appsettings.json` is correctly configured for production
- Set appropriate permissions for the application folder

5. **Start the Application**
- Start the Application Pool and Website in IIS Manager

6. **Test the Deployment**
- Access the API through your IIS binding URL
- Verify Swagger documentation is accessible

## Configuration

### Environment-Specific Settings

#### Development (`appsettings.Development.json`)
```json
{
  "Logging": {
    "LogLevel": {
      "Default": "Debug",
      "Microsoft.AspNetCore": "Debug"
    }
  }
}
```

#### Production (`appsettings.Production.json`)
```json
{
  "Logging": {
    "LogLevel": {
      "Default": "Information",
      "Microsoft.AspNetCore": "Warning"
    }
  }
}
```

## Model Validation Examples

### Create Category DTO
```json
{
  "name": "Electronics",
  "description": "Electronic devices and accessories"
}
```
- Name: Required, 2-100 characters
- Description: Required, 5-500 characters

### Create Product DTO
```json
{
  "name": "Laptop",
  "description": "High-performance laptop",
  "price": 999.99,
  "stockQuantity": 50,
  "categoryId": "category-id",
  "sku": "LAPTOP001"
}
```
- Name: Required, 2-100 characters
- Price: Must be greater than 0
- Stock: Must be >= 0
- SKU: Required, 2-50 characters

## Error Handling

The API returns consistent error responses:

```json
{
  "statusCode": 404,
  "message": "Category with ID xyz not found"
}
```

Common Status Codes:
- `200` - Success
- `201` - Created
- `204` - No Content (Delete)
- `400` - Bad Request (Validation)
- `401` - Unauthorized
- `404` - Not Found
- `500` - Internal Server Error

## Security Features

- **JWT Authentication**: Secure token-based authentication
- **Password Hashing**: SHA256 hashing with base64 encoding
- **CORS Policy**: Configurable cross-origin resource sharing
- **Exception Handling**: Sanitized error messages
- **Input Validation**: FluentValidation rules for all inputs

## Performance Optimization

- **Redis Caching**: 10-minute cache expiration for products and categories
- **Lazy Loading**: Cache invalidation on create/update/delete
- **Database Indexing**: MongoDB indexes for fast queries

## Logging

Structured logging with Serilog:
- Console output for development
- File output can be configured for production
- MongoDB logging available (configure in Program.cs)

## Contributing

1. Follow clean architecture principles
2. Maintain separation of concerns
3. Use meaningful names for classes and methods
4. Add XML documentation for public methods
5. Test all changes with Postman

## Support

For issues or questions, please contact the development team.

## License

This project is licensed under the MIT License.
