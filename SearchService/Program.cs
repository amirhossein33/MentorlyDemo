using Carter;
using Elastic.Clients.Elasticsearch;
using Microsoft.Extensions.AI;
using Scalar . AspNetCore;
using SearchService . ElasticSearch;
using SearchService . ElasticSearch . Interfaces;
using SearchService.Embedding;
using SearchService . GrpcEndPoints;
using System . IO . Compression;

var builder = WebApplication.CreateBuilder(args);
builder . Services . AddOpenApi ( );


builder . Services . AddCarter ( );
builder.AddElasticSearchConfiguration ( )
    .AddElasticSearchConfigurations();
builder.Services.AddEmbeddingGenerator(new OllamaEmbeddingService(
    builder.Configuration["Ollama:Endpoint"]!, "mxbai-embed-large"));

// gRPC service removed - using HTTP endpoint instead
// builder . Services . AddGrpc (
// options =>
// options.ResponseCompressionLevel = CompressionLevel.Fastest
// );


var app = builder.Build();

// gRPC service mapping removed - using HTTP endpoint instead
// app . MapGrpcService <CreateUserProfileGrpcEndPoint>();
// Configure the HTTP request pipeline.
if ( app . Environment . IsDevelopment ( ) )
{
    app . MapOpenApi ( );
    app . MapScalarApiReference ( );
}


app . UseHttpsRedirection ( );
await app.UseElasticSearchAsync();
app . MapCarter ( );

await app.RunAsync();
