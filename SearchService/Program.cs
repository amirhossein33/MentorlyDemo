using Carter;
using Scalar . AspNetCore;
using SearchService . ElasticSearch;

var builder = WebApplication.CreateBuilder(args);
builder . Services . AddOpenApi ( );


builder . Services . AddCarter ( );
builder.AddElasticSearchConfiguration ( )
    .AddElasticSearchConfigurations();
var app = builder.Build();

// Configure the HTTP request pipeline.
if ( app . Environment . IsDevelopment ( ) )
{
    app . MapOpenApi ( );
    app . MapScalarApiReference ( );
}


app . UseHttpsRedirection ( );

app . MapCarter ( );

app . Run ( );
