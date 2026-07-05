# Unit Converter API

A RESTful ASP.NET Core Web API for converting numerical values between different units of measurement.

## Features

- Convert values between different units
- Supports the following conversion categories:
  - Length
  - Weight/Mass
  - Temperature
- Built using ASP.NET Core (.NET 10)
- Strategy Pattern for extensible conversion logic
- Factory Pattern for resolving converters
- Global exception handling middleware
- Dependency Injection
- Swagger/OpenAPI documentation
- Logging using ILogger

---

# Project Structure

```
UnitConverter
│
├── Constants
├── Controllers
├── Exceptions
├── Extensions
├── Factory
├── Helpers
├── Middleware
├── Models
│   ├── Requests
│   └── Responses
├── Services
│   ├── Interfaces
│   └── Implementations
├── Strategies
│   ├── Interfaces
│   └── Implementations
├── Program.cs
└── README.md
```

---

# Prerequisites

Install the following before running the project:

- .NET 10 SDK
- Visual Studio 2022 / Visual Studio Code

Verify installation:

```bash
dotnet --version
```

---

# Clone Repository

```bash
git clone <repository-url>
```

Navigate to the project folder.

```bash
cd UnitConverter
```

---

# Install Required Packages

Restore all NuGet packages.

```bash
dotnet restore
```

If Swagger is not already installed, install it using:

```bash
dotnet add package Swashbuckle.AspNetCore
```

---

# Build the Project

```bash
dotnet build
```

---

# Run the Project

```bash
dotnet run
```

The application will start and display the listening URLs, for example:

```
https://localhost:7102
http://localhost:5131
```

---

# Open Swagger

Navigate to:

```
https://localhost:7102/swagger
```

or

```
http://localhost:5131/swagger
```

Swagger provides an interactive UI to test the API.

---

# API Endpoint

## Convert Units

**POST**

```
/api/conversion
```

### Sample Request

```json
{
  "category": "Length",
  "fromUnit": "Meter",
  "toUnit": "Foot",
  "value": 25
}
```

### Sample Response

```json
{
  "category": "Length",
  "fromUnit": "Meter",
  "toUnit": "Foot",
  "inputValue": 25,
  "convertedValue": 82.021
}
```

---

# Supported Categories

## Length

- Meter
- Kilometer
- Centimeter
- Foot
- Inch

## Weight

- Kilogram
- Gram
- Pound

## Temperature

- Celsius
- Fahrenheit
- Kelvin

---

# Design Decisions

The application follows common software engineering principles to make the solution maintainable and extensible.

### Strategy Pattern

Each conversion category is implemented in its own converter class.

Examples:

- LengthConverter
- WeightConverter
- TemperatureConverter

Adding a new conversion category only requires implementing a new strategy without modifying existing ones.

---

### Factory Pattern

A factory is responsible for resolving the correct converter implementation based on the requested category.

This removes conditional logic such as large switch or if-else statements.

---

### Dependency Injection

All services and converters are registered using ASP.NET Core's built-in Dependency Injection container.

---

### Global Exception Handling

Unhandled exceptions are processed through middleware to provide consistent API responses.

---

### Logging

The application uses `ILogger` for logging requests and unexpected errors.

---

# Error Responses

Example:

```json
{
    "message": "Unsupported category: Area"
}
```

or

```json
{
    "message": "Unsupported length unit: Yard"
}
```

---

# Future Improvements

The current implementation stores conversion factors in memory.

Future enhancements may include:

- Database-backed unit configuration
- Caching
- Unit Tests
- FluentValidation
- API Versioning
- Authentication & Authorization
- Docker Support
- CI/CD Pipeline
- Health Checks
- Rate Limiting

---

# Technologies Used

- ASP.NET Core (.NET 10)
- C#
- Swagger (Swashbuckle)
- Dependency Injection
- Middleware
- Strategy Pattern
- Factory Pattern
- REST API

---

# Author

Developed as part of a technical assessment demonstrating clean architecture, design patterns, and RESTful API development using ASP.NET Core.