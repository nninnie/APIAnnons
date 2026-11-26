using APIAnnons.Api.Data;
using Microsoft.EntityFrameworkCore;

var builder = WebApplication.CreateBuilder(args);

builder.Services.AddControllers();

// Registers AppDbContext with SQL Server; the connection string comes from appsettings.json
builder.Services.AddDbContext<AppDbContext>(options =>
    options.UseSqlServer(builder.Configuration.GetConnectionString("DefaultConnection")));

builder.Services.AddOpenApi();

var app = builder.Build();

// Swagger is only available in development, so it is not exposed in production
if (app.Environment.IsDevelopment())
{
    app.MapOpenApi();
    app.UseSwaggerUI(options =>
    {
        options.SwaggerEndpoint("/openapi/v1.json", "APIAnnons v1");
    });
}

app.UseHttpsRedirection();

app.UseAuthorization();

// Connects the routes in the controllers, such as AdsController, to incoming requests
app.MapControllers();

app.Run();