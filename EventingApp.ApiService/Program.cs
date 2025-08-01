using EventingApp.ApiService.Data;
using EventingApp.ApiService.Data.Entities;
using EventingApp.ApiService.Data.Seeders;
using Microsoft.AspNetCore.Identity;
using Microsoft.EntityFrameworkCore;
using Scalar.AspNetCore;

var builder = WebApplication.CreateBuilder(args);

// Add service defaults & Aspire client integrations.
builder.AddServiceDefaults();

// Add services to the container.
builder.Services.AddProblemDetails();

// Learn more about configuring OpenAPI at https://aka.ms/aspnet/openapi
builder.Services.AddOpenApi();

builder.Services.AddControllers();

builder.AddNpgsqlDbContext<EventingDbContext>("eventing-db",
    configureDbContextOptions: options =>
    {
        options.UseAsyncSeeding(async (context, _, cancellationToken) =>
        {
            await UserSeeder.SeedAsync(context, cancellationToken);
            await EventSeeder.SeedAsync(context, cancellationToken);
            
        });
    });

builder.Services.AddIdentity<User, IdentityRole<Guid>>()
    .AddEntityFrameworkStores<EventingDbContext>()
    .AddDefaultTokenProviders()
    .AddApiEndpoints();

builder.Services.AddAuthentication()
    .AddJwtBearer();

//service registration -> Dependency Injection 

var app = builder.Build();
//middleware registration -> use map
// Configure the HTTP request pipeline.
app.UseExceptionHandler();

if (app.Environment.IsDevelopment())
{
    app.UseDeveloperExceptionPage();
    app.MapOpenApi();
    app.MapScalarApiReference(options =>
    {
        options.WithTheme(ScalarTheme.Saturn);
    });
    app.MapPost("/migrate-db", (EventingDbContext dbContext) => dbContext.Database.MigrateAsync());
}

app.UseAuthentication();

app.UseAuthorization();

app.MapIdentityApi<User>();

app.MapControllers();


app.MapDefaultEndpoints();

app.Run();

