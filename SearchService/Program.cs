using Carter;
using Scalar . AspNetCore;
using SearchService . ElasticSearch;
using SearchService . GrpcEndPoints;
using System . IO . Compression;

var builder = WebApplication.CreateBuilder(args);
builder . Services . AddOpenApi ( );


builder . Services . AddCarter ( );
builder.AddElasticSearchConfiguration ( )
    .AddElasticSearchConfigurations( );
builder . Services . AddGrpc (
options =>
options.ResponseCompressionLevel = CompressionLevel.Fastest
);


var app = builder.Build();
app . MapGrpcService <CreateUserProfileGrpcEndPoint>();
// Configure the HTTP request pipeline.
if ( app . Environment . IsDevelopment ( ) )
{
    app . MapOpenApi ( );
    app . MapScalarApiReference ( );
}


app . UseHttpsRedirection ( );

app . MapCarter ( );

app . Run ( );
