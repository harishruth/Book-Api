using BookApi.Data;                     // ✅ Namespace for BookDb
using FastEndpoints;
using FastEndpoints.Swagger;
using Microsoft.EntityFrameworkCore;
using BookApi.Endpoints.Books;
var builder = WebApplication.CreateBuilder(args);

// --- 1. CONFIGURE SERVICES ---
// ✅ Get connection string from appsettings.json
var connectionString = builder.Configuration.GetConnectionString("DefaultConnection");

// ✅ Register your DbContext for EF Core
builder.Services.AddDbContext<BookDb>(opt =>
    opt.UseSqlServer(connectionString));

// ✅ Register FastEndpoints
builder.Services.AddFastEndpoints();

// ✅ Register Swagger support
builder.Services.AddSwaggerDocument();

// ✅ (Optional but Safe): Add authorization if using app.UseAuthorization()
builder.Services.AddAuthorization(); // <-- Only if you're using [Authorize] anywhere

var app = builder.Build();

// --- 2. CONFIGURE PIPELINE ---
// ✅ Use Swagger (only in dev)
if (app.Environment.IsDevelopment())
{
    app.UseSwaggerGen();
}

// ✅ Use FastEndpoints with prefix "api"
app.UseFastEndpoints(c =>
{
    c.Endpoints.RoutePrefix = "api";
});

// ✅ (Optional) UseAuthorization() only if needed
// app.UseAuthorization();

app.Run();
