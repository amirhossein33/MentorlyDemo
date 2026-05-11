using Carter;
using ProfileService . GrpcModels;
using ProfileService . SearchService . Interface;
using Refit;
using Scalar.AspNetCore;
using UserProfile.Extentions;

var builder = WebApplication.CreateBuilder(args);

// Add services to the container.
builder.Services.AddOpenApi();

// Configure Mongo BEFORE Build
builder.ConfigureMongoDb()
       .ConfigureMongoDbEntities();
builder.Services.AddServiceDiscovery();
//AppContext.SetSwitch("System.Net.Http.SocketsHttpHandler.Http2UnencryptedSupport", true);
builder . Services . AddGrpcClient<UserProfileSearchService . UserProfileSearchServiceClient> ( options =>
{
    options . Address=new Uri ( "https://SearchService" );
} ) . AddServiceDiscovery ( ); ;
builder .Services.AddRefitClient<ISearchService>()
                .ConfigureHttpClient(c => c.BaseAddress = new Uri("http://SearchService")).AddServiceDiscovery();
builder .Services.AddCarter();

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
