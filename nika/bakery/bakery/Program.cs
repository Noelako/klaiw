using bakery.Data;
using bakery.Services;

var builder = WebApplication.CreateBuilder(args);

builder.Services.AddControllers();
builder.Services.AddOpenApi();

builder.Services.AddSingleton<VasiConnection>();
builder.Services.AddScoped<ServiceTrapeziwn>();
builder.Services.AddScoped<ServiceSeirwn>();
builder.Services.AddScoped<GirlService>();
builder.Services.AddScoped<ServiceVasis>();

var app = builder.Build();

if (app.Environment.IsDevelopment())
{
    app.MapOpenApi();
}

app.UseHttpsRedirection();
app.MapControllers();

app.Run();
