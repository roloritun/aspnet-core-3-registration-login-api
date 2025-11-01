# ASP.NET Core Registration & Login API

A modern ASP.NET Core 9.0 API for user management, authentication, and registration with JWT tokens and secure role-based authorization.

## 🚀 Features

- **JWT Authentication** - Stateless token-based authentication with 7-day expiration
- **Secure Role-Based Authorization** - Backend role verification (Admin, User roles)
- **User Management** - Registration, login, CRUD operations with authorization controls
- **Multi-Database Support** - SQLite and SQL Server with dynamic switching
- **Multi-Environment Configuration** - Development, Test, Staging, Production
- **Transparent .env Support** - Automatic environment variable loading like Node.js/Django
- **Secure Configuration** - No secrets in Git, environment-specific overrides
- **Auto Migrations** - Database schema updates on startup
- **API Documentation** - Swagger/OpenAPI with JWT authorization support
- **Enterprise Security** - Backend role lookup prevents client-side manipulation

## 📋 Prerequisites

- [.NET 9.0 SDK](https://dotnet.microsoft.com/download/dotnet/9.0)
- SQL Server (for production) or SQLite (for development)
- [Git](https://git-scm.com/)

## 🛠️ Quick Start

### 1. Clone the Repository

```bash
git clone https://github.com/roloritun/aspnet-core-3-registration-login-api.git
cd aspnet-core-3-registration-login-api
```

### 2. Setup Local Environment

```bash
# Copy environment template
cp .env.example .env

# Edit .env with your local settings (optional - has sensible defaults)
# Default: SQLite for development (no setup required)
# Optional: Configure SQL Server for development if preferred
```

**Choose Your Development Database:**

#### Option A: SQLite (Default - No Setup Required)

```bash
# .env file (or leave empty for defaults)
AppSettings__DatabaseProvider=Sqlite
```

#### Option B: SQL Server (Local Development)

```bash
# .env file for SQL Server development
AppSettings__DatabaseProvider=SqlServer
ConnectionStrings__WebApiDatabase="Server=(localdb)\\MSSQLLocalDB;Database=WebApiDev;Integrated Security=true;TrustServerCertificate=true;"
```

### 3. Run the Application

```bash
# Restore packages and run
dotnet restore
dotnet run

# Or use the build task
dotnet build
dotnet run --project WebApi.csproj
```

The API will be available at: **<http://localhost:4000>**

**📚 API Documentation**: <http://localhost:4000/docs> (Swagger UI with JWT support)

## 📖 Using Swagger API Documentation

### Accessing Swagger UI

Navigate to <http://localhost:4000/docs> to access the interactive API documentation.

### Testing with JWT Authentication

1. **Authenticate**: Use the `POST /users/authenticate` endpoint with valid credentials
2. **Copy Token**: Copy the JWT token from the response
3. **Authorize**: Click the 🔒 **"Authorize"** button in Swagger UI
4. **Enter Token**: Paste `Bearer YOUR_JWT_TOKEN` (include "Bearer " prefix)
5. **Test Endpoints**: Now you can test protected endpoints with proper authorization

### Example Swagger Authentication Flow

```bash
# 1. In Swagger UI, call POST /users/authenticate with:
{
  "username": "admin",
  "password": "admin123"
}

# 2. Copy the token from response, then click "Authorize"
# 3. Enter: Bearer eyJhbGciOiJIUzI1NiIsInR5cCI6IkpXVCJ9...
# 4. Now test protected endpoints like GET /users/{id}
```

## 🌍 Environment Configuration

### Development (Local)

- **Database**: SQLite (default) or SQL Server (configurable)
- **Configuration**: `appsettings.Development.json` + `.env` file
- **Logging**: Debug level
- **Flexibility**: Easy switching between database providers

### Test

- **Database**: SQLite (default) or SQL Server (configurable)
- **Configuration**: `appsettings.Test.json` + environment variables
- **Logging**: Debug level

### Staging

- **Database**: SQL Server (recommended)
- **Configuration**: `appsettings.Staging.json` + environment variables
- **Logging**: Information level

### Production

- **Database**: SQL Server (required)
- **Configuration**: `appsettings.Production.json` + environment variables
- **Logging**: Warning level

## 🔐 Configuration

### Environment Variables

The application supports automatic `.env` file loading (development only) and environment variables:

```bash
# Database Configuration
AppSettings__DatabaseProvider=Sqlite|SqlServer
ConnectionStrings__WebApiDatabase="Your SQL Server connection string"
ConnectionStrings__SqliteDatabase="Data Source=LocalDatabase.db"

# JWT Configuration
AppSettings__Secret="Your JWT signing secret"

# Environment
ASPNETCORE_ENVIRONMENT=Development|Test|Staging|Production
```

### Database Switching

The application supports dynamic database provider switching in **any environment**. Simply update your configuration:

**For SQLite (Recommended for Development/Testing):**

```bash
# In .env file (Development)
AppSettings__DatabaseProvider=Sqlite
ConnectionStrings__SqliteDatabase="Data Source=LocalDatabase.db"
```

**For SQL Server (Development/Staging/Production):**

```bash
# In .env file (Development) or environment variables (Production)
AppSettings__DatabaseProvider=SqlServer
ConnectionStrings__WebApiDatabase="Server=localhost,1433;Database=WebApiDB;User Id=sa;Password=YourPassword;TrustServerCertificate=true;"
```

**Development with SQL Server Example:**

```bash
# .env file for local SQL Server development
AppSettings__DatabaseProvider=SqlServer
ConnectionStrings__WebApiDatabase="Server=(localdb)\\MSSQLLocalDB;Database=WebApiDev;Integrated Security=true;TrustServerCertificate=true;"
AppSettings__Secret="your-development-jwt-secret"
```

**Docker SQL Server for Development:**

```bash
# Start SQL Server in Docker for development
docker run -e "ACCEPT_EULA=Y" -e "SA_PASSWORD=Dev123456!" \
  -p 1433:1433 --name sqlserver-dev \
  -d mcr.microsoft.com/mssql/server:2022-latest

# Then use in .env:
AppSettings__DatabaseProvider=SqlServer
ConnectionStrings__WebApiDatabase="Server=localhost,1433;Database=WebApiDev;User Id=sa;Password=Dev123456!;TrustServerCertificate=true;"
```

### Database Provider Comparison

| Feature | SQLite | SQL Server |
|---------|--------|------------|
| **Setup** | ✅ Zero setup | ⚙️ Requires installation/Docker |
| **Performance** | ✅ Fast for development | ✅ Enterprise performance |
| **File-based** | ✅ Single .db file | ❌ Server-based |
| **Production Parity** | ⚠️ Different from production | ✅ Same as production |
| **Concurrency** | ⚠️ Limited | ✅ High concurrency |
| **Advanced Features** | ⚠️ Basic features | ✅ Full T-SQL support |
| **Deployment** | ✅ Copy file | ⚙️ Server required |

**Recommendation:**

- **SQLite**: Perfect for quick development, demos, and testing
- **SQL Server**: Best for production-like development and team environments

## 🔌 API Endpoints

### 🔓 Public Endpoints (No Authentication Required)

- `POST /users/authenticate` - Login user (returns JWT token + role info)
- `POST /users/register` - Register new user (default role: "User")
- `GET /users` - Get all users (public access for demo)

### 🔐 Protected Endpoints (JWT Authentication Required)

#### User Profile Management

- `GET /users/{id}` - Get user by ID
  - ✅ Users can view their **own profile**
  - ✅ **Admins** can view **any profile**
- `PUT /users/{id}` - Update user
  - ✅ Users can update their **own profile**
  - ✅ **Admins** can update **any profile**

#### Admin-Only Endpoints

- `DELETE /users/{id}` - Delete user (**Admin only**)
- `GET /users/admin/users` - Get all users with admin details (**Admin only**)

### Example Requests

**Register User:**

```bash
curl -X POST http://localhost:4000/users/register \
  -H "Content-Type: application/json" \
  -d '{
    "firstName": "John",
    "lastName": "Doe", 
    "username": "john.doe",
    "password": "password123",
    "role": "User"
  }'
```

**Register Admin User:**

```bash
curl -X POST http://localhost:4000/users/register \
  -H "Content-Type: application/json" \
  -d '{
    "firstName": "Admin",
    "lastName": "User", 
    "username": "admin",
    "password": "admin123",
    "role": "Admin"
  }'
```

**Login (returns JWT + role info):**

```bash
curl -X POST http://localhost:4000/users/authenticate \
  -H "Content-Type: application/json" \
  -d '{
    "username": "john.doe",
    "password": "password123"
  }'

# Response includes role:
# {
#   "id": 1,
#   "username": "john.doe",
#   "firstName": "John",
#   "lastName": "Doe", 
#   "role": "User",
#   "token": "eyJhbGciOiJIUzI1NiIsInR5cCI6IkpXVCJ9..."
# }
```

**Access Protected Endpoint:**

```bash
# Users can only access their own profile (id=1 for user id=1)
curl -H "Authorization: Bearer USER_JWT_TOKEN" \
  http://localhost:4000/users/1

# Admins can access any profile
curl -H "Authorization: Bearer ADMIN_JWT_TOKEN" \
  http://localhost:4000/users/2
```

**Admin-Only Operations:**

```bash
# Delete user (Admin only)
curl -X DELETE http://localhost:4000/users/2 \
  -H "Authorization: Bearer ADMIN_JWT_TOKEN"

# Admin users endpoint
curl -H "Authorization: Bearer ADMIN_JWT_TOKEN" \
  http://localhost:4000/users/admin/users
```

## 🏗️ Project Structure

```txt
├── Controllers/              # API Controllers
│   └── UsersController.cs   # User management with role-based auth
├── Entities/                # Database Models  
│   └── User.cs             # User entity with Role property
├── Extensions/              # Custom Extensions
│   └── ConfigurationExtensions.cs  # .env file support
├── Helpers/                 # Utility Classes
│   ├── AppSettings.cs      # Application configuration
│   ├── DataContext.cs      # Entity Framework context
│   └── SqliteDataContext.cs # SQLite-specific context
├── Migrations/              # Database Migrations
│   ├── SqliteMigrations/   # SQLite migration files
│   └── SqlServerMigrations/ # SQL Server migration files
├── Models/Users/            # Data Transfer Objects
│   ├── AuthenticateModel.cs
│   ├── RegisterModel.cs    # Updated with Role property
│   ├── UpdateModel.cs
│   └── UserModel.cs        # Updated with Role property
├── Services/                # Business Logic & Authorization
│   ├── UserService.cs      # User management logic
│   ├── IUserAuthorizationService.cs  # Authorization interface
│   └── UserAuthorizationService.cs   # Secure role-based authorization
├── Properties/
│   └── launchSettings.json
├── .vscode/                 # VS Code configuration
│   └── settings.json       # OmniSharp language server config
├── appsettings*.json        # Environment-specific configuration
├── .env.example            # Environment template
├── Directory.Build.props   # MSBuild optimization
├── Startup.cs              # Application configuration with Swagger
└── Program.cs              # Application entry point
```

## 🚀 Deployment

### Development

**Flexible Database Options:**

- **SQLite**: Uses `.env` file for configuration, ideal for quick setup
- **SQL Server**: Uses `.env` file with SQL Server connection string, ideal for production-like development

Both options support the same features and can be switched without code changes.

### Production Deployment

Set environment variables directly:

```bash
export ASPNETCORE_ENVIRONMENT=Production
export AppSettings__DatabaseProvider=SqlServer
export AppSettings__Secret="YourProductionJWTSecret"
export ConnectionStrings__WebApiDatabase="YourProductionConnectionString"
```

For cloud deployments, use:

- **Azure**: Azure Key Vault + App Service Configuration
- **AWS**: AWS Secrets Manager + ECS/Lambda environment variables
- **Kubernetes**: Secrets and ConfigMaps

## 🔒 Security

### Authentication & Authorization

- **JWT Tokens**: Secure stateless authentication with 7-day expiration
- **Role-Based Access Control**: Secure backend role verification (Admin/User)
- **Backend Authorization**: Role lookup prevents client-side manipulation
- **Real-time Role Validation**: Role changes take effect immediately
- **Granular Permissions**: Method-level authorization controls

### Security Features

- **Password Hashing**: BCrypt for secure password storage
- **Environment Secrets**: No secrets committed to Git (.env support)
- **HTTPS Ready**: TLS certificate configuration for production
- **CORS**: Configurable cross-origin resource sharing
- **JWT Security**: Unique token IDs (jti) for tracking and revocation
- **Authorization Audit**: All permission checks logged for security monitoring

### Authorization Matrix

| Role | Own Profile | Other Profiles | Delete Users | Admin Endpoints |
|------|-------------|----------------|--------------|-----------------|
| **User** | ✅ Read/Write | ❌ No Access | ❌ No Access | ❌ No Access |
| **Admin** | ✅ Read/Write | ✅ Read/Write | ✅ Delete Any | ✅ Full Access |

### Security Best Practices Implemented

- ✅ **No role claims in JWT** - Prevents client-side role manipulation
- ✅ **Database role lookup** - Always uses current user state
- ✅ **Fail-secure design** - Defaults to denying access
- ✅ **Audit logging** - All authorization decisions tracked
- ✅ **Input validation** - Model validation on all endpoints

## 👥 Role Management

### Available Roles

- **User** (Default): Standard user with access to own profile only
- **Admin**: Full administrative access to all users and operations

### Creating Admin Users

**Option 1: Registration (if permitted):**

```bash
curl -X POST http://localhost:4000/users/register \
  -H "Content-Type: application/json" \
  -d '{"firstName":"Admin","lastName":"User","username":"admin","password":"admin123","role":"Admin"}'
```

**Option 2: Database Update (for first admin):**

```sql
UPDATE Users SET Role = 'Admin' WHERE Username = 'your_username';
```

### Role Switching

Roles can be updated in real-time and take effect immediately:

```sql
-- Promote user to admin
UPDATE Users SET Role = 'Admin' WHERE Id = 1;

-- Demote admin to user  
UPDATE Users SET Role = 'User' WHERE Id = 1;
```

### Role Verification

The system performs backend role verification on every request:

```csharp
// Example authorization flow
public bool CanAccessUser(int currentUserId, int targetUserId)
{
    return IsAdmin(currentUserId) || currentUserId == targetUserId;
}
```

## 🧪 Testing

### Unit Tests

```bash
# Run tests
dotnet test

# Run with coverage
dotnet test --collect:"XPlat Code Coverage"
```

### Manual API Testing

**Test Authorization Scenarios:**

```bash
# 1. Create regular user and admin user
# 2. Login as regular user
USER_TOKEN=$(curl -s -X POST http://localhost:4000/users/authenticate \
  -H "Content-Type: application/json" \
  -d '{"username":"user","password":"password"}' | jq -r '.token')

# 3. Test user can access own profile (should work)
curl -H "Authorization: Bearer $USER_TOKEN" http://localhost:4000/users/1

# 4. Test user cannot access other profiles (should fail)
curl -H "Authorization: Bearer $USER_TOKEN" http://localhost:4000/users/2

# 5. Test user cannot delete (should fail)
curl -X DELETE -H "Authorization: Bearer $USER_TOKEN" http://localhost:4000/users/2

# 6. Login as admin and test admin privileges
ADMIN_TOKEN=$(curl -s -X POST http://localhost:4000/users/authenticate \
  -H "Content-Type: application/json" \
  -d '{"username":"admin","password":"admin"}' | jq -r '.token')

# 7. Test admin can delete users (should work)
curl -X DELETE -H "Authorization: Bearer $ADMIN_TOKEN" http://localhost:4000/users/2
```

## 🔧 Troubleshooting

### Common Issues

#### 1. 401 Unauthorized in Swagger

- Make sure to authenticate first using POST /users/authenticate
- Copy the token and click "Authorize" button in Swagger UI
- Enter: `Bearer YOUR_JWT_TOKEN` (with "Bearer " prefix)

#### 2. Database Migration Issues

```bash
# Reset database if needed
rm LocalDatabase.db
dotnet run  # Auto-migration will recreate
```

#### 3. Role Not Working

- Verify user has correct role in database
- Check that IUserAuthorizationService is properly injected
- Roles are case-sensitive: "Admin" not "admin"

#### 4. Port Already in Use

```bash
# Kill processes on port 4000
lsof -ti:4000 | xargs kill -9
```

### 5. JWT Token Issues

- Tokens expire after 7 days
- Verify AppSettings__Secret is properly configured
- Check token format: should start with "eyJ"

### Development Setup Issues

**VS Code Language Server:**
If you encounter circular dependency errors, the project includes `.vscode/settings.json` configured to use OmniSharp language server for better .NET 9.0 compatibility.

**Package Warnings:**
The duplicate package warnings in build output are non-critical and don't affect functionality.

## 📝 License

This project is licensed under the MIT License - see the [LICENSE](LICENSE) file for details.

## 🤝 Contributing

1. Fork the repository
2. Create a feature branch
3. Make your changes
4. Add tests if applicable
5. Submit a pull request

## 📚 Additional Resources

- [ASP.NET Core Documentation](https://docs.microsoft.com/en-us/aspnet/core/)
- [JWT.io](https://jwt.io/) - JWT token debugger
- [Entity Framework Core](https://docs.microsoft.com/en-us/ef/core/)

---

## 📈 Version History

### v2.0.0 (Current) - .NET 9.0 with Role-Based Authorization

- ✅ Upgraded to .NET 9.0
- ✅ Secure role-based authorization system
- ✅ Backend role verification (prevents client manipulation)
- ✅ Swagger UI with JWT authorization support
- ✅ Multi-environment configuration with .env support
- ✅ Enterprise-grade security practices
- ✅ Real-time role validation
- ✅ VS Code development optimizations

### v1.0.0 - Original ASP.NET Core 3.1

- Basic JWT authentication
- Simple user CRUD operations
- SQLite database support

**Note**: This project demonstrates enterprise-grade security with secure role-based authorization, modern .NET 9.0 patterns, and production-ready configuration management.
