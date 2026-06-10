# ZKP Login System - .NET 10

Zero Knowledge Proof based authentication system for secure login without password transmission.

## Project Overview

This is a **Web API** project that implements Zero Knowledge Proof (ZKP) authentication using non-interactive ZKP (commitment-based scheme). The system allows users to prove knowledge of their password without ever sending the actual password to the server.

### Key Features

✅ **Zero Knowledge Proof Authentication** - Non-interactive commitment-based scheme  
✅ **.NET 10** - Latest framework version  
✅ **SQL Server** - Secure database storage  
✅ **JWT Tokens** - Stateless authentication  
✅ **Entity Framework Core** - ORM for data access  
✅ **Clean Architecture** - Layered project structure  

## Architecture

```
├── ZKPLogin.Core            # Business logic & ZKP algorithms
│   ├── Models/              # Domain models (User, ZKPChallenge, ZKPProof)
│   └── Services/            # IZKPService - Core cryptography
│
├── ZKPLogin.Infrastructure  # Data access & external services
│   ├── Data/                # DbContext
│   ├── Repositories/        # Data access patterns
│   └── Services/            # IAuthenticationService
│
├── ZKPLogin.API             # REST API endpoints
│   ├── Controllers/         # AuthController
│   ├── DTOs/                # Request/Response models
│   └── Program.cs           # Dependency injection setup
│
└── ZKPLogin.Tests           # Unit tests (xUnit)
```

## How ZKP Login Works

### Phase 1: Registration
1. User provides: `username`, `email`, `password`
2. Server generates: `salt` (random 256-bit value)
3. Server computes: `commitment = SHA256(password || salt)`
4. Server stores: `username`, `email`, `commitment`, `salt`
5. **Password is NEVER stored**

### Phase 2: Authentication (2-step)

**Step 1: Request Challenge**
- Client sends: `username`
- Server finds user and generates: `challenge` (random 256-bit value)
- Server sends back: `challengeId`, `challenge`, `expiresAt`

**Step 2: Submit Proof**
- Client computes: `proof = SHA256(password || challenge || salt)`
- Client sends: `challengeId`, `proof`
- Server verifies: Does proof match expected value using commitment?
- If valid: Server issues JWT token

## API Endpoints

### 1. Register User
```
POST /api/auth/register
Content-Type: application/json

{
  "username": "john_doe",
  "email": "john@example.com",
  "password": "MySecurePassword123!"
}

Response 200:
{
  "userId": "guid",
  "username": "john_doe",
  "message": "Registration successful"
}
```

### 2. Request Challenge
```
POST /api/auth/challenge
Content-Type: application/json

{
  "username": "john_doe"
}

Response 200:
{
  "challengeId": "guid",
  "challenge": "base64-encoded-challenge",
  "expiresAt": "2026-06-07T18:22:33Z"
}
```

### 3. Verify Proof & Get Token
```
POST /api/auth/verify-proof
Content-Type: application/json

{
  "challengeId": "guid",
  "username": "john_doe",
  "proof": "base64-encoded-proof"
}

Response 200:
{
  "success": true,
  "token": "eyJhbGci...",
  "message": "Authentication successful"
}
```

## Setup & Installation

### Prerequisites
- .NET 10 SDK
- SQL Server (LocalDB or full)
- Visual Studio or VS Code

### Configuration

1. **Update Connection String** in `appsettings.json`:
```json
"ConnectionStrings": {
  "DefaultConnection": "Server=(local);Database=ZKPLoginDb;Trusted_Connection=true;TrustServerCertificate=true;"
}
```

2. **Update JWT Secret** (change in production!):
```json
"JwtSettings": {
  "Secret": "your-super-secret-key-change-this-in-production-min-32-chars-1234567890",
  "Issuer": "ZKPLogin",
  "Audience": "ZKPLoginAPI"
}
```

### Database Migration

```bash
# Create database
dotnet ef database update -p src/ZKPLogin.Infrastructure -s src/ZKPLogin.API

# Or manually
dotnet ef database update
```

### Run the API

```bash
cd src/ZKPLogin.API
dotnet run
```

The API will start on `https://localhost:7000` and `http://localhost:5000`

## Security Considerations

⚠️ **Important Notes:**

1. **Password Commitment** - Uses SHA256(password || salt)
   - In production, consider stronger schemes like Argon2
   - Current implementation is suitable for demonstration

2. **Challenge Expiration** - 5 minutes by default
   - Configure as needed in `ZKPChallengeRepository`

3. **JWT Secret** - Change the default secret in production!
   - Use at least 32 characters
   - Store in secure environment variables

4. **HTTPS Only** - Always use HTTPS in production

5. **Challenge Replay** - Each challenge can only be used once
   - `IsUsed` flag prevents replay attacks

## Testing

Run tests with:
```bash
dotnet test
```

## Models

### User
```csharp
- Id: Guid
- Username: string (unique)
- Email: string (unique)
- PasswordCommitment: string (SHA256 hash)
- Salt: string (random bytes, Base64)
- CreatedAt: DateTime
- LastLoginAt: DateTime?
- IsActive: bool
```

### ZKPChallenge
```csharp
- Id: Guid
- UserId: Guid
- ChallengeValue: string (random bytes, Base64)
- CreatedAt: DateTime
- ExpiresAt: DateTime
- IsUsed: bool
```

### ZKPProof
```csharp
- Id: Guid
- UserId: Guid
- ChallengeId: Guid
- ProofValue: string (SHA256 hash, Base64)
- IsValid: bool
- CreatedAt: DateTime
```

## Client Implementation Example

```javascript
// Pseudocode for JavaScript client

// Step 1: Register
async function register(username, email, password) {
  const response = await fetch('/api/auth/register', {
    method: 'POST',
    headers: { 'Content-Type': 'application/json' },
    body: JSON.stringify({ username, email, password })
  });
  return response.json();
}

// Step 2: Request challenge
async function requestChallenge(username) {
  const response = await fetch('/api/auth/challenge', {
    method: 'POST',
    headers: { 'Content-Type': 'application/json' },
    body: JSON.stringify({ username })
  });
  return response.json();
}

// Step 3: Generate proof (client-side)
function generateProof(password, salt, challenge) {
  // Combine: password || challenge || salt
  const combined = password + challenge + salt;
  // Compute SHA256
  return SHA256(combined);
}

// Step 4: Verify proof
async function login(username, password) {
  // Get challenge
  const { challengeId, challenge, salt } = await requestChallenge(username);
  
  // Generate proof locally (password never sent to server)
  const proof = generateProof(password, salt, challenge);
  
  // Submit proof
  const response = await fetch('/api/auth/verify-proof', {
    method: 'POST',
    headers: { 'Content-Type': 'application/json' },
    body: JSON.stringify({ challengeId, username, proof })
  });
  
  const result = response.json();
  if (result.success) {
    localStorage.setItem('token', result.token);
  }
  return result;
}
```

## Key Cryptographic Functions

### IZKPService Interface
```csharp
// Generate commitment during registration
(string commitment, string salt) GenerateCommitment(string password)

// Generate random challenge for login
string GenerateChallenge()

// Verify proof without knowing password
bool VerifyProof(string commitment, string challenge, string proof)

// Generate proof (client-side)
string GenerateProof(string password, string salt, string challenge)
```

## Database Schema

Automatically created by Entity Framework Core migrations.

**Users Table**
- Id (PK)
- Username (unique index)
- Email (unique index)
- PasswordCommitment
- Salt
- CreatedAt
- LastLoginAt
- IsActive

**ZKPChallenges Table**
- Id (PK)
- UserId (FK, index)
- ChallengeValue
- CreatedAt
- ExpiresAt
- IsUsed

**ZKPProofs Table**
- Id (PK)
- UserId (FK, index)
- ChallengeId (FK, index)
- ProofValue
- IsValid
- CreatedAt

## Development Notes

- **Build**: `dotnet build`
- **Run**: `dotnet run --project src/ZKPLogin.API`
- **Test**: `dotnet test`
- **Add Migration**: `dotnet ef migrations add MigrationName -p src/ZKPLogin.Infrastructure -s src/ZKPLogin.API`
- **Update DB**: `dotnet ef database update -p src/ZKPLogin.Infrastructure -s src/ZKPLogin.API`

## Future Enhancements

- [ ] Multi-factor authentication (MFA)
- [ ] Rate limiting on login attempts
- [ ] OAuth2/OpenID Connect integration
- [ ] Support for biometric authentication
- [ ] Advanced ZKP schemes (zk-SNARKs, zk-STARKs)
- [ ] Audit logging for security events
- [ ] Two-step verification email confirmation

## License

This project is provided as-is for educational and demonstration purposes.

## References

- [Zero Knowledge Proofs - Wikipedia](https://en.wikipedia.org/wiki/Zero-knowledge_proof)
- [.NET 10 Documentation](https://learn.microsoft.com/en-us/dotnet/)
- [Entity Framework Core](https://learn.microsoft.com/en-us/ef/core/)
- [JWT (JSON Web Tokens)](https://jwt.io/)
