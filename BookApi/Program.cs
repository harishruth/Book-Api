using BookApi.Data;                     // ✅ Namespace for BookDb
using FastEndpoints;
using FastEndpoints.Swagger;
using Microsoft.EntityFrameworkCore;
using BookApi.Endpoints.Books;
var builder = WebApplication.CreateBuilder(args);


var connectionString = builder.Configuration.GetConnectionString("DefaultConnection");


builder.Services.AddDbContext<BookDb>(opt =>
    opt.UseSqlServer(connectionString));


builder.Services.AddFastEndpoints();

builder.Services.AddSwaggerDocument();
builder.Services.AddAuthorization();

var app = builder.Build();

if (app.Environment.IsDevelopment())
{
    app.UseSwaggerGen();
}

app.UseFastEndpoints(c =>
{
    c.Endpoints.RoutePrefix = "api";
});

app.Run();
