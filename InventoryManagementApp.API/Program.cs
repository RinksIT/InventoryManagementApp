var builder = WebApplication.CreateBuilder(args);

// ============================
// SERVICES
// ============================

// Add Controllers
builder.Services.AddControllers();

// Swagger / OpenAPI
builder.Services.AddEndpointsApiExplorer();
builder.Services.AddSwaggerGen();

// CORS (required for Blazor WebAssembly)
builder.Services.AddCors(options =>
{
    options.AddDefaultPolicy(policy =>
    {
        policy
            .AllowAnyOrigin()
            .AllowAnyMethod()
            .AllowAnyHeader();
    });
});

var app = builder.Build();

// ============================
// MIDDLEWARE PIPELINE
// ============================

// Enable CORS FIRST
app.UseCors();

// Swagger only in Development
if (app.Environment.IsDevelopment())
{
    app.UseSwagger();
    app.UseSwaggerUI();
}

// HTTPS
app.UseHttpsRedirection();

// Authorization (even if you don't use it yet)
app.UseAuthorization();

// Map Controllers
app.MapControllers();

// Run App
app.Run();
