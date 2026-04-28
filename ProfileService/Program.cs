using Carter;
using Scalar.AspNetCore;
using UserProfile.Extentions;

var builder = WebApplication.CreateBuilder(args);

// Add services to the container.
builder.Services.AddOpenApi();

// Configure Mongo BEFORE Build
builder.ConfigureMongoDb()
       .ConfigureMongoDbEntities();

builder.Services.AddCarter();

var app = builder.Build();

// Configure the HTTP request pipeline.
if (app.Environment.IsDevelopment())
{
    app.MapOpenApi();
    app.MapScalarApiReference();
}

await app.UseMongoDbEntitiesAsync();

app.UseHttpsRedirection();

app.MapCarter();

app.Run();
