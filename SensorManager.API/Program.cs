using System.Text.Json.Serialization;
using SensorManager.Context;
using SensorManager.Data;
using SensorManager.Services;

var builder = WebApplication.CreateBuilder(args);

// Add services to the container.
builder.Services.AddSensorManagerContext(builder.Configuration);
builder.Services.AddUnitOfWork();
builder.Services.AddRepositories();
builder.Services.AddServices();

builder.Services.AddControllers()
    .AddJsonOptions(options =>
    {
        options.JsonSerializerOptions.Converters.Add(new JsonStringEnumConverter());
    });

var interfaceAddress = builder.Configuration["InterfaceAddress"]
    ?? throw new InvalidOperationException("InterfaceAddress is not configured in appsettings.json");

builder.Services.AddCors(options =>
{
    options.AddPolicy("InterfaceClient", policy =>
    {
        policy.WithOrigins(interfaceAddress)
              .AllowAnyHeader()
              .AllowAnyMethod();
    });
});

// Learn more about configuring Swagger/OpenAPI at https://aka.ms/aspnetcore/swashbuckle
builder.Services.AddEndpointsApiExplorer();
builder.Services.AddSwaggerGen();

// Configure the HTTP request pipeline.
var app = builder.Build();

#region Update And Seed Database
using (var scope = app.Services.CreateScope())
{
    var services = scope.ServiceProvider;
    SensorManagerSeeder.Initialize(services);
}
#endregion

if (app.Environment.IsDevelopment())
{
    app.UseSwagger();
    app.UseSwaggerUI();
}

app.UseHttpsRedirection();

app.UseCors("InterfaceClient");

app.UseAuthorization();

app.MapControllers();

app.Run();
