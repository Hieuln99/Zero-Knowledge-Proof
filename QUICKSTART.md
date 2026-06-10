# Quick Start Guide - ZKP Login System

## 🚀 Getting Started in 5 Minutes

### 1. Prerequisites
- .NET 10 SDK installed
- SQL Server or LocalDB
- Visual Studio Code or Visual Studio

### 2. Clone & Setup

```bash
# Navigate to project directory
cd d:\Source Code\NewProjectZKP

# Restore NuGet packages
dotnet restore

# Build solution
dotnet build
```

### 3. Database Setup

```bash
# Update the connection string in src/ZKPLogin.API/appsettings.json
# Change: Server=(local);Database=ZKPLoginDb;...

# Apply migrations
dotnet ef database update -p src/ZKPLogin.Infrastructure -s src/ZKPLogin.API

# Or use the automatic approach (runs on first API start)
```

### 4. Run the API

```bash
cd src/ZKPLogin.API
dotnet run
```

API will be available at:
- `https://localhost:7000`
- `http://localhost:5000`

### 5. Test the System

**Option A: Using curl**

```bash
# 1. Register a new user
curl -X POST https://localhost:7000/api/auth/register \
  -H "Content-Type: application/json" \
  -d '{"username":"john","email":"john@example.com","password":"MyPassword123!"}'

# 2. Request challenge
curl -X POST https://localhost:7000/api/auth/challenge \
  -H "Content-Type: application/json" \
  -d '{"username":"john"}'

# 3. Verify proof (you need to generate the proof on client-side)
curl -X POST https://localhost:7000/api/auth/verify-proof \
  -H "Content-Type: application/json" \
  -d '{"challengeId":"<guid>","username":"john","proof":"<base64-proof>"}'
```

**Option B: Using tests**

```bash
cd src/ZKPLogin.Tests
dotnet test
```

### 6. Project Structure

```
src/
├── ZKPLogin.Core/
│   ├── Models/              # User, ZKPChallenge, ZKPProof
│   └── Services/            # IZKPService (Zero Knowledge Proof logic)
│
├── ZKPLogin.Infrastructure/
│   ├── Data/                # DbContext
│   ├── Repositories/        # Data access patterns
│   └── Services/            # IAuthenticationService
│
├── ZKPLogin.API/
│   ├── Controllers/         # AuthController
│   ├── DTOs/                # Request/Response models
│   ├── appsettings.json     # Configuration
│   └── Program.cs           # DI setup
│
└── ZKPLogin.Tests/
    └── ZKPServiceTests.cs   # Unit tests for ZKP
```

## 🔑 Key Endpoints

### POST `/api/auth/register`
Create a new user with ZKP commitment
```json
{ "username": "john", "email": "john@example.com", "password": "MyPassword123!" }
```

### POST `/api/auth/challenge`
Request a challenge for authentication
```json
{ "username": "john" }
```

### POST `/api/auth/verify-proof`
Authenticate by submitting ZKP proof
```json
{ "challengeId": "guid", "username": "john", "proof": "base64-proof" }
```

## 📋 Configuration

Edit `src/ZKPLogin.API/appsettings.json`:

```json
{
  "ConnectionStrings": {
    "DefaultConnection": "Server=(local);Database=ZKPLoginDb;..."
  },
  "JwtSettings": {
    "Secret": "your-32-char-min-secret-key",
    "Issuer": "ZKPLogin",
    "Audience": "ZKPLoginAPI"
  }
}
```

⚠️ **Important:** Change the JWT secret in production!

## 🧪 Running Tests

```bash
# Run all tests
dotnet test

# Run specific test file
dotnet test src/ZKPLogin.Tests/ZKPLogin.Tests.csproj

# Run with verbose output
dotnet test -v normal
```

**Current Test Coverage:**
- ✅ Generate commitment
- ✅ Generate challenge
- ✅ Generate & verify proofs
- ✅ Error handling
- ✅ Full auth flow

## 🔍 Understanding ZKP Flow

### User Registration
```
Client                                    Server
  |                                         |
  |-- password ------->                    |
  |                                    Generate salt
  |                                    Compute commitment = SHA256(password || salt)
  |<------ stored as: (username, email, commitment, salt) --|
  |                                         |
```

### User Authentication
```
Client                                    Server
  |-- request challenge -->               |
  |                                    Generate random challenge
  |<-- challenge, challengeId ------------|
  |                                         |
  | Compute proof = SHA256(password || challenge || salt)
  |-- submit proof -->                     |
  |                                    Verify proof structure
  |                                    Mark challenge as used
  |<-- JWT token -------------------------|
  |                                         |
```

## 🛠️ Development Tips

### Common Commands

```bash
# Build
dotnet build

# Clean
dotnet clean

# Run API
dotnet run -p src/ZKPLogin.API

# Run tests
dotnet test

# Create migration
dotnet ef migrations add <MigrationName> -p src/ZKPLogin.Infrastructure -s src/ZKPLogin.API

# Update database
dotnet ef database update -p src/ZKPLogin.Infrastructure -s src/ZKPLogin.API

# Drop database (for development)
dotnet ef database drop -p src/ZKPLogin.Infrastructure -s src/ZKPLogin.API
```

### Debug in VS Code

1. Install C# extension
2. Create `.vscode/launch.json`:
   ```json
   {
     "version": "0.2.0",
     "configurations": [
       {
         "name": ".NET Core Launch (web)",
         "type": "coreclr",
         "request": "launch",
         "preLaunchTask": "build",
         "program": "${workspaceFolder}/src/ZKPLogin.API/bin/Debug/net10.0/ZKPLogin.API.dll",
         "args": [],
         "cwd": "${workspaceFolder}",
         "stopAtEntry": false,
         "serverReadyAction": {
           "pattern": "\\bNow listening on:\\s+(https?://\\S+)"
         },
         "env": {
           "ASPNETCORE_ENVIRONMENT": "Development"
         }
       }
     ]
   }
   ```
3. Press F5 to debug

## 📚 Further Reading

- [Zero Knowledge Proofs](https://en.wikipedia.org/wiki/Zero-knowledge_proof)
- [.NET 10 Docs](https://learn.microsoft.com/dotnet/)
- [Entity Framework Core](https://learn.microsoft.com/en-us/ef/core/)
- [JWT Authentication](https://jwt.io/)
- [OWASP Authentication Cheat Sheet](https://cheatsheetseries.owasp.org/cheatsheets/Authentication_Cheat_Sheet.html)

## ⚠️ Security Notes

1. **Never log passwords** - ZKP system doesn't store passwords
2. **Use HTTPS only** - Always use HTTPS in production
3. **Change JWT secret** - Default secret is for development only
4. **Validate inputs** - All user inputs should be validated
5. **Rate limiting** - Add rate limiting to prevent brute force
6. **Challenge expiration** - Default is 5 minutes, adjust as needed

## 🐛 Troubleshooting

### Database Connection Failed
- Check connection string in `appsettings.json`
- Verify SQL Server/LocalDB is running
- Create database manually: `CREATE DATABASE ZKPLoginDb;`

### Port Already in Use
- Change port in `appsettings.json` or use `--urls` flag:
  ```bash
  dotnet run --urls "https://localhost:8443"
  ```

### Tests Failing
- Clean build: `dotnet clean && dotnet build`
- Check EF migrations are applied
- Verify .NET 10 SDK is installed

## 📞 Support

For issues or questions, check:
1. README.md for detailed documentation
2. Test files for usage examples
3. Controller comments for API details

---

**Happy coding! 🎉**
