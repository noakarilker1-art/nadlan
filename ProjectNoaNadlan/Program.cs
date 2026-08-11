using Nadlan.Core;
using Nadlan.Core.Repositories;
using Nadlan.Core.Services;
using Nadlan.Data.Repositories;
using Nadlan.Service;
using ProjectNoaNadlan;
using System.Text.Json.Serialization;

var builder = WebApplication.CreateBuilder(args);

// Add services to the container.
builder.Services.AddControllers().AddJsonOptions(options =>
{
    options.JsonSerializerOptions.ReferenceHandler = ReferenceHandler.IgnoreCycles;
    options.JsonSerializerOptions.WriteIndented = true;
});

builder.Services.AddControllers();
// Learn more about configuring Swagger/OpenAPI at https://aka.ms/aspnetcore/swashbuckle
builder.Services.AddEndpointsApiExplorer();
builder.Services.AddSwaggerGen();


builder.Services.AddScoped<IAssetRepository, AssetRepository>();
builder.Services.AddScoped<IAssetServices, AssetService>();
builder.Services.AddScoped<IBrokerRepository, BrokerRepository>();
builder.Services.AddScoped<IBrokerServices, BrokerService>();
builder.Services.AddScoped<IPropertyOwnerRepository, PropertyOwnerRepository>();
builder.Services.AddScoped<IPropertyOwnerServices, PropertyOwnerService>();
builder.Services.AddAutoMapper(typeof(MapingProfile), typeof(MappingPostModel));
builder.Services.AddDbContext<DataContext>();

var policy = "policy";
builder.Services.AddCors(options =>
{
    options.AddPolicy(name: policy, policy =>
    {
        policy.AllowAnyOrigin().AllowAnyHeader().AllowAnyMethod();
    });
});

var app = builder.Build();

// Configure the HTTP request pipeline.
if (app.Environment.IsDevelopment())
{
    app.UseSwagger();
    app.UseSwaggerUI();
}

app.UseHttpsRedirection();

app.UseAuthentication();

app.UseAuthorization();

app.UseShbbatMiddleware();

app.MapControllers();

app.Run();
