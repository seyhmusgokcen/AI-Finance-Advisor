using Microsoft.EntityFrameworkCore;
using FinanceAdvisor.Infrastructure.Data;
using FinanceAdvisor.Infrastructure.Repositories;
using FinanceAdvisor.Domain.Interfaces;
using FinanceAdvisor.Application.Services;
using FinanceAdvisor.ML.Services;

var builder = WebApplication.CreateBuilder(args);

// Add services to the container
builder.Services.AddControllers();
builder.Services.AddEndpointsApiExplorer();
builder.Services.AddSwaggerGen(c =>
{
    c.SwaggerDoc("v1", new Microsoft.OpenApi.Models.OpenApiInfo
    {
        Title = "Finance Advisor API",
        Version = "v1",
        Description = "AI-Driven Personal Finance Advisor with ML.NET"
    });
});

// Database Configuration
builder.Services.AddDbContext<ApplicationDbContext>(options =>
    options.UseSqlServer(
        builder.Configuration.GetConnectionString("DefaultConnection"),
        b => b.MigrationsAssembly("FinanceAdvisor.Infrastructure")
    )
);

// Repository Registration
builder.Services.AddScoped<ITransactionRepository, TransactionRepository>();
builder.Services.AddScoped<IUserRepository, UserRepository>();
builder.Services.AddScoped<IBudgetRepository, BudgetRepository>();
builder.Services.AddScoped<IRecommendationRepository, RecommendationRepository>();
builder.Services.AddScoped<IRiskAnalysisRepository, RiskAnalysisRepository>();

// Service Registration
builder.Services.AddScoped<IFinancialAnalysisService, FinancialAnalysisService>();

// ML Model Service (Singleton for performance)
builder.Services.AddSingleton<IMLModelService>(sp =>
{
    var modelPath = Path.Combine(Directory.GetCurrentDirectory(), "MLModels");
    return new MLModelService(modelPath);
});

// CORS Configuration
builder.Services.AddCors(options =>
{
    options.AddPolicy("AllowReact", policy =>
    {
        policy.WithOrigins("http://localhost:3000", "http://localhost:5173")
              .AllowAnyHeader()
              .AllowAnyMethod()
              .AllowCredentials();
    });
});

var app = builder.Build();

// Configure the HTTP request pipeline
if (app.Environment.IsDevelopment())
{
    app.UseSwagger();
    app.UseSwaggerUI(c =>
    {
        c.SwaggerEndpoint("/swagger/v1/swagger.json", "Finance Advisor API v1");
        c.RoutePrefix = string.Empty; // Swagger at root
    });
}

app.UseHttpsRedirection();
app.UseCors("AllowReact");
app.UseAuthorization();
app.MapControllers();

app.Run();