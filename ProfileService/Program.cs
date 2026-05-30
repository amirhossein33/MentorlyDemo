using Carter;
using ProfileService . GrpcModels;
using ProfileService.OutBoxService.Service;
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
// gRPC client removed - using HTTP client instead
// AppContext.SetSwitch("System.Net.Http.SocketsHttpHandler.Http2UnencryptedSupport", true);
// builder . Services . AddGrpcClient<UserProfileSearchService . UserProfileSearchServiceClient> ( options =>
// {
//     options . Address=new Uri ( "https://SearchService" );
// } ) . AddServiceDiscovery ( );

// Configure Refit client with proper address resolution
if (builder.Environment.IsDevelopment())
{
    // In development, use direct localhost address since service discovery doesn't work locally
    builder.Services.AddRefitClient<ISearchService>()
                    .ConfigureHttpClient(c => c.BaseAddress = new Uri("http://localhost:6002"))
                    .AddServiceDiscovery().AddStandardResilienceHandler(
        );


}
else
{
    // In production, use service discovery with hostname
    builder.Services.AddRefitClient<ISearchService>()
                    .ConfigureHttpClient(c => c.BaseAddress = new Uri("http://SearchService"))
                    .AddServiceDiscovery();
}
builder .Services.AddCarter();
builder.Services.AddOutbox();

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
