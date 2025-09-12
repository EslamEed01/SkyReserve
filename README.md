# ShopEase

A modern e-commerce platform built with .NET 9 and Clean Architecture principles, featuring comprehensive order management, payment processing, and product catalog capabilities.

## Features

- **Product Management**: Complete product catalog with inventory tracking
- **Order Processing**: Full order lifecycle management from creation to fulfillment
- **Payment Integration**: Stripe payment processing with secure transactions
- **Coupon System**: Flexible discount and promotional code management
- **User Authentication & Authorization**: JWT-based authentication with role-based permissions
- **Review System**: Customer product reviews and ratings
- **Email Notifications**: Automated email communication for order updates
- **Background Jobs**: Asynchronous task processing with Hangfire
- **Caching**: Redis-based caching for improved performance
- **Database Transactions**: ACID compliance with Unit of Work pattern
- **API Documentation**: Comprehensive Swagger/OpenAPI documentation
- **Rate Limiting**: API rate limiting for security and performance protection
- **Input Validation**: FluentValidation for comprehensive request validation
- **Object Mapping**: AutoMapper for efficient object-to-object mapping
- **Image Management**: Cloudinary integration for image upload and optimization
- **Containerization**: Docker Compose for multi-service deployment

## Architecture

ShopEase follows **Clean Architecture** principles with clear separation of concerns:

```
├── ShopEase.Domain/          # Business entities and domain logic
├── ShopEase.Application/     # Application services and business rules
├── ShopEase.Infrastructure/  # Data access, external services
└── ShopEase.Web/            # API controllers and presentation layer
```

### Domain Layer
- Core business entities (Order, Product, Customer, etc.)
- Domain interfaces and contracts
- Business logic and domain rules

### Application Layer
- Application services and use cases
- DTOs for data transfer
- Business workflow orchestration
- Interface abstractions

### Infrastructure Layer
- Entity Framework Core data access
- Repository implementations
- External service integrations
- Authentication and authorization

### Presentation Layer
- RESTful API controllers
- Request/response models
- API configuration and middleware

## Database Design

The project includes a comprehensive Entity Relationship Diagram (ERD) that illustrates the database schema and relationships between entities:

![Entity Relationship Diagram](Images/ERD.png)


## Tech Stack

### Backend
- **.NET 9**: Latest .NET framework
- **ASP.NET Core**: Web API framework
- **Entity Framework Core**: ORM with PostgreSQL
- **PostgreSQL**: Primary database
- **Redis**: Distributed caching
- **Hangfire**: Background job processing

### Authentication & Security
- **JWT Tokens**: Stateless authentication
- **Role-based Authorization**: Permission-based access control
- **Rate Limiting**: API protection with configurable policies
- **HTTPS**: Secure communication

### Validation & Mapping
- **FluentValidation**: Comprehensive request validation
- **AutoMapper**: Efficient object-to-object mapping

### Configuration
- **Options Pattern**: Strongly-typed configuration management

### External Services
- **Stripe**: Payment processing
- **Cloudinary**: Image upload and optimization
- **Email Service**: Notification system

### Development Tools
- **Swagger/OpenAPI**: API documentation
- **Docker Compose**: Multi-service containerization and orchestration
- **Visual Studio**: Primary IDE

## Query Optimization

**Load Test:** 500,000 mock records per table

| Endpoint                        | Before (Query Execution Time) | After (Query Execution Time) | Optimization Technique                                   |
|---------------------------------|-------------------------------|------------------------------|----------------------------------------------------------|
| **Cart - Get**                  | 64ms                         | 3ms                          | Split query + manual optimization                        |
| **Cart - Add**                  | 37ms                         | 9ms                          | Improved indexing strategy                               |
| **Cart - Delete**               | 46ms                         | 2ms                          | Bulk operations optimization                             |
| **Product - Delete**            | 174ms                        | 34ms                         | Bulk delete related records first                        |
| **Review - Get (Pagination)**   | 284ms                        | 14ms                         | DTO projection + avoid entity materialization            |
| **Review - Put (Update by Id)** | 70ms                         | 8ms                          | Update only changed fields instead of loading full entity |
| **Review - Post (Add)**         | 454ms                        | 147ms                        | Added composite index                                    |


## API Endpoints

### Authentication
- `POST /auth/Login` - User authentication
- `POST /auth/refresh` - Refresh JWT token
- `POST /auth/revoke-refresh-token` - Revoke refresh token
- `POST /auth/register` - User registration
- `POST /auth/logout` - User logout

### Products
- `GET /api/products` - Get all products with pagination
- `GET /api/products/{id}` - Get product by ID
- `POST /api/products` - Create new product (Admin only)
- `PUT /api/products/{id}` - Update product (Admin only)
- `DELETE /api/products/{id}` - Delete product (Admin only)

### Categories
- `GET /api/categories` - Get all categories with pagination
- `GET /api/categories/{id}` - Get category by ID
- `POST /api/categories` - Create new category (Admin only)
- `PUT /api/categories/{id}` - Update category (Admin only)
- `DELETE /api/categories/{id}` - Delete category (Admin only)

### Orders
- `GET /api/order/{orderId}` - Get order by ID
- `POST /api/order` - Create new order
- `GET /api/order/user` - Get current user's orders
- `PUT /api/order/{orderId}/cancel` - Cancel order
- `GET /api/order/admin` - Get all orders (Admin only)

### Shopping Cart
- `GET /api/cart` - Get current user's cart
- `POST /api/cart/items` - Add item to cart
- `PUT /api/cart/items/{cartItemId}` - Update cart item quantity
- `DELETE /api/cart/items/{cartItemId}` - Remove item from cart
- `DELETE /api/cart/clear` - Clear entire cart

### Payments
- `POST /api/payments/create-payment-intent` - Create Stripe payment intent
- `POST /api/payments/webhook` - Stripe webhook endpoint (Public)
- `POST /api/payments/confirm-payment` - Confirm payment
- `GET /api/payments/{paymentId}` - Get payment details

### Reviews
- `GET /api/reviews` - Get product reviews with pagination (Admin only)
- `GET /api/reviews/{reviewId}` - Get specific review by ID
- `POST /api/reviews` - Create product review
- `PUT /api/reviews/{reviewId}` - Update review
- `DELETE /api/reviews/{reviewId}` - Delete review

### Users & Roles
- `GET /api/users` - Get all users (Admin only)
- `GET /api/users/{id}` - Get user by ID (Admin only)
- `POST /api/users` - Create new user (Admin only)
- `PUT /api/users/{id}` - Update user (Admin only)
- `DELETE /api/users/{id}` - Delete user (Admin only)
- `GET /api/roles` - Get all roles (Admin only)
- `POST /api/roles` - Create new role (Admin only)

*For complete API documentation with request/response schemas, run the application and visit `/swagger`*

## Design Patterns Used

### Architectural Patterns
- **Clean Architecture**: Separation of concerns across layers
- **Repository Pattern**: Data access abstraction
- **Unit of Work Pattern**: Transaction management
- **Strategy Pattern**: Payment methods strategies
- **Dependency Injection**: Loose coupling and testability

## Unit Testing

The project includes comprehensive unit tests covering:

- **Domain Logic**: Business rule validation
- **Application Services**: Use case testing
- **Repository Layer**: Data access testing
- **API Controllers**: Endpoint behavior testing

### Test Structure
```
tests/
├── Domain.Tests/       # Domain logic tests
├── Application.Tests/  # Service layer tests
├── Infrastructure.Tests/ # Data access tests
└── Web.Tests/         # API controller tests
```

### Running Tests
```bash
dotnet test
```

## Installation

### Prerequisites
- .NET 9 SDK
- PostgreSQL 12+
- Redis Server
- Docker (optional)

### Local Development Setup

1. **Clone the repository**
```bash
git clone https://github.com/yourusername/ShopEase.git
cd ShopEase
```

4. **Run the application**
```bash
dotnet run --project ShopEase.Web
```

5. **Access the API**
- API: `https://localhost:5001`
- Swagger UI: `https://localhost:5001/swagger`

### Docker Setup

```bash
# Build and run with Docker Compose
docker-compose up --build
```

## Contributing

We welcome contributions! Please follow these steps:

1. **Fork the repository**
2. **Create a feature branch**
```bash
git checkout -b feature/your-feature-name
```

4. **Run tests**
```bash
dotnet test
```

### Reporting Issues
Please use GitHub Issues to report bugs or request features. Include:
- Clear description of the issue
- Steps to reproduce
- Expected vs actual behavior
- Environment details

## License

This project is licensed under the MIT License - see the [LICENSE.txt](LICENSE.txt) file for details.

---

## Support

For questions or support, please:
- Open an issue on GitHub
- Check existing documentation
- Review the Swagger API documentation
