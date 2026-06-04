using Carter;
using CommentService.AI;
using CommentService.AI.Interface;
using CommentService.Database;
using CommentService.Extentions;
using FluentValidation;
using Microsoft.EntityFrameworkCore;
using Microsoft.SemanticKernel;
using Scalar.AspNetCore;

var builder = WebApplication.CreateBuilder(args);

// Add services to the container.
// Learn more about configuring OpenAPI at https://aka.ms/aspnet/openapi
builder.Services.AddOpenApi();


var ollamaConfiguration = builder.Configuration.GetSection("OllamaConfiguration");

builder.Services.AddOllamaTextGeneration(ollamaConfiguration["DefaultModel"]!, new Uri(ollamaConfiguration["Uri"]!));
builder.Services.AddTransient<IAiService , AiService>();

builder.Services.AddCarter();

builder.Services.AddDbContext<CommentDbContext>(options =>
{
    options.UseNpgsql(builder.Configuration.GetConnectionString("CommentDb"))
        .UseSnakeCaseNamingConvention();
});


builder.Services.AddValidatorsFromAssemblyContaining<CommentDbContext>();


var app = builder.Build();

// Configure the HTTP request pipeline.
if (app.Environment.IsDevelopment())
{
    app.MapOpenApi();
    app.MapScalarApiReference();
}

app.MapCarter();

await app.ApplyDbMigrationsAsync();


app.UseHttpsRedirection();


app.Run();