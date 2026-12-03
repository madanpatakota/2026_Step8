var builder = WebApplication.CreateBuilder(args);

// Add services to the container.

builder.Services.AddControllers();
// Discover API endpoint information.
builder.Services.AddEndpointsApiExplorer();


// Register Swagger document generation services.
builder.Services.AddSwaggerGen();

// Learn more about configuring OpenAPI at https://aka.ms/aspnet/openapi
builder.Services.AddOpenApi();

var app = builder.Build();

// Configure the HTTP request pipeline.
app.MapOpenApi();


// Enable Swagger JSON document generation.
app.UseSwagger();

// Enable Swagger UI to view and test APIs.
app.UseSwaggerUI();

app.UseHttpsRedirection();

app.MapControllers();

app.Run();
