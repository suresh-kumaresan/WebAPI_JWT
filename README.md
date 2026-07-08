# WebAPI_JWT

A sample ASP.NET Core 8 Web API demonstrating **JWT (JSON Web Token) Authentication and Authorization** using Bearer Tokens.

This project is created to understand the end-to-end implementation of JWT authentication, secure API endpoints, and prepare for Azure API Management (APIM) integration.

---

## Technologies Used

- ASP.NET Core 8 Web API
- C#
- JWT Bearer Authentication
- Swagger (OpenAPI)
- Dependency Injection
- Microsoft.IdentityModel.Tokens
- Visual Studio 2022

---

## Project Structure

```
WebAPI_JWT
│
├── Controllers
│   ├── AuthController.cs
│   └── HealthController.cs
│
├── Models
│   └── LoginModel.cs
│
├── Services
│   └── JwtService.cs
│
├── Program.cs
├── appsettings.json
└── README.md
```

---

## Features

- JWT Token Generation
- JWT Bearer Authentication
- Protected API using `[Authorize]`
- Swagger UI Integration with JWT
- Secure Health Check Endpoint
- Dependency Injection
- Token Validation
- Custom Claims Support

## Swagger Authentication

1. Run the application.
2. Open Swagger.
3. Execute **POST /api/auth/login**.
4. Copy the generated JWT token.
5. Click **Authorize** in Swagger.
6. Enter:

```
Bearer <JWT Token>
```

7. Call the protected **GET /api/health** endpoint.

---

## Token Validation

JWT validation is performed by the ASP.NET Core JWT Bearer Authentication Middleware.

The middleware validates:

- Token Signature
- Issuer
- Audience
- Expiration Time
- Signing Key

No manual validation code is required inside `JwtService`.


## Technology

- C#
- .NET Core Console Application
