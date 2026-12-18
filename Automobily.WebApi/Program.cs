using Automobily.Data;
using Automobily.Data.Identity;
using Automobily.WebApi;
using Automobily.WebApi.Repositories;
using Automobily.WebApi.Services;
using Automobily.WebApi.WasmClient.Services;
using Microsoft.AspNetCore.HttpLogging;



const string corsPolicyName = "allowWasmClient";


var builder = WebApplication.CreateBuilder(args);

// Add services to the container.
builder.Services.AddRazorComponents()
    .AddInteractiveServerComponents();

builder.Services.AddAutomobilyDbContext();
builder.Services.AddIdentityApiEndpoints<ApplicationUser>().AddEntityFrameworkStores<AutomobilyDbContext>();

builder.Services.AddScoped<ICarRepository, CarRepository>();
builder.Services.AddScoped<ICustomerRepository, CustomerRepository>();
builder.Services.AddScoped<IModelRepository, ModelRepository>();
builder.Services.AddScoped<IBrandRepository, BrandRepository>();
builder.Services.AddScoped<IYearRepository, YearRepository>();
builder.Services.AddScoped<IImageRepository, ImageRepository>();
builder.Services.AddScoped<IRegistrationService, RegistrationService>();

builder.Services.AddScoped<NotificationService>();

//////////////////////////////////////////////////////////////////////////

/*builder.Services.AddHybridCache(options =>
{
    options.DefaultEntryOptions = new HybridCacheEntryOptions
    {
        Expiration = TimeSpan.FromSeconds(60),
        LocalCacheExpiration = TimeSpan.FromSeconds(30)
    };
});
*/
builder.Services.AddHttpLogging(options =>
{
    options.LoggingFields = HttpLoggingFields.All;
    options.RequestBodyLogLimit = 4096;
    options.ResponseBodyLogLimit = 4096;
});

builder.Services.AddCors(options =>
{
    options.AddPolicy(name: corsPolicyName,
        policy =>
        {
            policy.WithOrigins("https://localhost:7249", "http://localhost:5138")
            .AllowAnyHeader()
            .AllowAnyMethod();
        });
});

builder.Services.AddAuthorization();

var app = builder.Build();

// Configure the HTTP request pipeline.
if (!app.Environment.IsDevelopment())
{
    app.MapOpenApi();
}

app.UseHttpLogging();
app.UseHttpsRedirection();
app.UseStaticFiles();

app.UseCors(corsPolicyName);

app.UseAuthentication();
app.UseAuthorization();

app.MapCars();
app.MapImages();
app.MapCustomer();
app.MapModels();
app.MapBrands();
app.MapYears();

app.MapIdentityApi<ApplicationUser>();
//////////////////

app.Run();


