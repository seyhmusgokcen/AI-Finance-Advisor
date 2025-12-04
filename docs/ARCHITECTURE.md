# 🏛️ Architecture Documentation

## Overview

This project follows **Clean Architecture** (also known as Onion Architecture or Hexagonal Architecture) principles to ensure maintainability, testability, and flexibility.

## Core Principles

### 1. Dependency Rule

> **Dependencies point inward**. Inner layers know nothing about outer layers.

```
Domain (Core) ← Application ← Infrastructure ← API (Presentation)
```

### 2. Separation of Concerns

Each layer has a specific responsibility:
- **Domain**: Business entities and rules
- **Application**: Use cases and business logic
- **Infrastructure**: External concerns (database, file system)
- **Presentation**: UI and API controllers

### 3. Independence

- **Framework Independent**: Business logic doesn't depend on frameworks
- **Testable**: Business rules can be tested without UI, database, or external services
- **UI Independent**: Can change UI without changing the rest
- **Database Independent**: Can swap databases without affecting business logic

## Layer Details

## 1 - Domain Layer

**Location**: `FinanceAdvisor.Domain/`  
**Dependencies**: None (Pure C#)

### Purpose
Contains enterprise business rules and entities that are independent of any external concerns.

### Components

#### Entities
```csharp
// Core business objects
- User
- Transaction
- Budget
- FinancialRecommendation
- RiskAnalysis
```

#### Interfaces
```csharp
// Contracts for repositories (implemented in Infrastructure)
- IRepository<T>
- ITransactionRepository
- IUserRepository
- IBudgetRepository
```

#### Business Rules
- Domain validation
- Entity relationships
- Enums (TransactionType, RiskLevel, etc.)

### Example

```csharp
public class Budget
{
    public Guid Id { get; set; }
    public decimal AllocatedAmount { get; set; }
    public decimal SpentAmount { get; set; }
    
    // Business logic in entity
    public decimal RemainingAmount => AllocatedAmount - SpentAmount;
    public decimal UtilizationPercentage => 
        AllocatedAmount > 0 ? (SpentAmount / AllocatedAmount) * 100 : 0;
}
```

---

## 2️ - Application Layer

**Location**: `FinanceAdvisor.Application/`  
**Dependencies**: Domain

### Purpose
Contains application-specific business logic and use cases. Orchestrates the flow of data between Domain and Infrastructure.

### Components

#### Services
```csharp
- IFinancialAnalysisService
- FinancialAnalysisService (implementation)
```

#### DTOs (Data Transfer Objects)
```csharp
- TransactionDto
- BudgetDto
- FinancialAnalysisDto
- RiskAnalysisDto
```

#### Use Cases
- Generate financial analysis
- Predict spending
- Classify transactions
- Assess risk
- Create recommendations

### Example

```csharp
public class FinancialAnalysisService : IFinancialAnalysisService
{
    private readonly ITransactionRepository _transactionRepo;
    private readonly IMLModelService _mlService;
    
    public async Task<FinancialAnalysisDto> GetFinancialAnalysisAsync(Guid userId)
    {
        // 1. Fetch data from repository
        var transactions = await _transactionRepo.GetByUserIdAsync(userId);
        
        // 2. Apply business logic
        var analysis = CalculateAnalysis(transactions);
        
        // 3. Use ML models
        var risk = await _mlService.ClassifyRiskAsync(analysis);
        
        // 4. Return DTO
        return new FinancialAnalysisDto { ... };
    }
}
```

---

## 3️ - Infrastructure Layer

**Location**: `FinanceAdvisor.Infrastructure/`  
**Dependencies**: Domain, Application

### Purpose
Handles external concerns like database access, file systems, and external services.

### Components

#### Database Context
```csharp
- ApplicationDbContext (EF Core)
```

#### Repositories
```csharp
- Repository<T> (generic implementation)
- TransactionRepository
- UserRepository
- BudgetRepository
```

#### Configuration
- Entity configurations
- Database migrations
- Connection management

### Example

```csharp
public class TransactionRepository : Repository<Transaction>, ITransactionRepository
{
    public async Task<IEnumerable<Transaction>> GetByUserIdAsync(Guid userId)
    {
        return await _dbSet
            .Where(t => t.UserId == userId)
            .OrderByDescending(t => t.Date)
            .ToListAsync();
    }
}
```

---

## 4️ - ML.NET Layer

**Location**: `FinanceAdvisor.ML/`  
**Dependencies**: None (can be used independently)

### Purpose
Handles all machine learning concerns including model training, inference, and data preparation.

### Components

#### Models
```csharp
- SpendingPredictionInput/Output
- CategoryClassificationInput/Output
- RiskClassificationInput/Output
```

#### Services
```csharp
- IMLModelService
- MLModelService (implementation)
```

#### Algorithms
- **FastTree Regression** - Spending prediction
- **SDCA Maximum Entropy** - Classification tasks

### Example

```csharp
public class MLModelService : IMLModelService
{
    private readonly MLContext _mlContext;
    private ITransformer? _spendingModel;
    
    public async Task<SpendingPredictionOutput> PredictSpendingAsync(
        SpendingPredictionInput input)
    {
        var engine = _mlContext.Model
            .CreatePredictionEngine<SpendingPredictionInput, SpendingPredictionOutput>(_spendingModel);
        
        return await Task.Run(() => engine.Predict(input));
    }
}
```

---

## 5️ - API Layer (Presentation)

**Location**: `FinanceAdvisor.API/`  
**Dependencies**: Application, Infrastructure, ML

### Purpose
Exposes application functionality through RESTful HTTP endpoints.

### Components

#### Controllers
```csharp
- AnalysisController
- TransactionsController
- BudgetsController
```

#### Configuration
- Dependency injection
- CORS policies
- Swagger/OpenAPI
- Middleware

### Example

```csharp
[ApiController]
[Route("api/[controller]")]
public class AnalysisController : ControllerBase
{
    private readonly IFinancialAnalysisService _analysisService;
    
    [HttpGet("{userId}")]
    public async Task<ActionResult<FinancialAnalysisDto>> GetAnalysis(Guid userId)
    {
        var analysis = await _analysisService.GetFinancialAnalysisAsync(userId);
        return Ok(analysis);
    }
}
```

---

## 6️ - Presentation Layer (Frontend)

**Location**: `FinanceAdvisor.WebApp/`  
**Dependencies**: API (via HTTP)

### Purpose
User interface for interacting with the application.

### Components
- React components
- API client (Axios)
- State management
- Routing

---

## Data Flow Example

### Scenario: User views financial analysis

```
1. User clicks "Dashboard"
   ↓
2. React Component calls API
   GET /api/analysis/{userId}
   ↓
3. AnalysisController receives request
   ↓
4. Controller calls FinancialAnalysisService
   ↓
5. Service calls multiple repositories
   - TransactionRepository.GetByUserIdAsync()
   - BudgetRepository.GetActiveByUserIdAsync()
   ↓
6. Service calls ML.NET service
   - MLModelService.PredictSpendingAsync()
   - MLModelService.ClassifyRiskAsync()
   ↓
7. Service aggregates data into FinancialAnalysisDto
   ↓
8. Controller returns JSON response
   ↓
9. React component renders data
```

---

## Design Patterns Used

### 1. Repository Pattern
**Purpose**: Abstracts data access logic

```csharp
public interface ITransactionRepository : IRepository<Transaction>
{
    Task<IEnumerable<Transaction>> GetByUserIdAsync(Guid userId);
}
```

### 2. Dependency Injection
**Purpose**: Loose coupling between components

```csharp
builder.Services.AddScoped<IFinancialAnalysisService, FinancialAnalysisService>();
```

### 3. DTO Pattern
**Purpose**: Decouple internal models from API contracts

```csharp
public class TransactionDto
{
    public Guid Id { get; set; }
    public decimal Amount { get; set; }
    // ... no navigation properties
}
```

### 4. Service Layer Pattern
**Purpose**: Encapsulate business logic

```csharp
public class FinancialAnalysisService : IFinancialAnalysisService
{
    // Orchestrates multiple operations
}
```

---

## Testing Strategy

### Unit Tests
- **Domain**: Entity business rules
- **Application**: Service logic (mocked repositories)
- **ML**: Model accuracy and performance

### Integration Tests
- **Infrastructure**: Repository operations with InMemory database
- **API**: Controller endpoints with TestServer

### Example

```csharp
[Fact]
public async Task GetFinancialAnalysisAsync_ValidUser_ReturnsAnalysis()
{
    // Arrange
    var mockRepo = new Mock<ITransactionRepository>();
    mockRepo.Setup(x => x.GetByUserIdAsync(It.IsAny<Guid>()))
            .ReturnsAsync(GetTestTransactions());
    
    var service = new FinancialAnalysisService(mockRepo.Object, ...);
    
    // Act
    var result = await service.GetFinancialAnalysisAsync(userId);
    
    // Assert
    Assert.NotNull(result);
    Assert.True(result.TotalIncome > 0);
}
```

---

## Benefits of This Architecture

### ✅ Testability
- Easy to unit test business logic
- Can mock dependencies
- Fast test execution

### ✅ Maintainability
- Changes isolated to specific layers
- Clear responsibility boundaries
- Easy to locate code

### ✅ Flexibility
- Can swap implementations
- Framework independence
- Technology agnostic

### ✅ Scalability
- Easy to add new features
- Can scale layers independently
- Microservices ready

---

## Common Questions

### Q: Why separate DTOs from Entities?
**A**: Entities contain business logic and database concerns. DTOs are optimized for data transfer and API contracts. This separation prevents exposing internal implementation details.

### Q: Why is ML.NET in a separate layer?
**A**: ML models can be trained and deployed independently. This allows for:
- Model versioning
- A/B testing
- Separate deployment pipeline
- Reuse in other projects

### Q: Can I use this architecture for microservices?
**A**: Yes! Each layer can become a microservice:
- API Gateway → API Layer
- Business Service → Application Layer
- Data Service → Infrastructure Layer
- ML Service → ML.NET Layer

---

## References

- [Clean Architecture by Robert C. Martin](https://blog.cleancoder.com/uncle-bob/2012/08/13/the-clean-architecture.html)
- [Microsoft Architecture Guide](https://docs.microsoft.com/en-us/dotnet/architecture/)
- [Domain-Driven Design by Eric Evans](https://domainlanguage.com/ddd/)

---

[← Back to README](../README.md) | [API Documentation →](API.md)