
using HelpAPI.Data;
using HelpAPI.Services;

var builder = WebApplication.CreateBuilder(args);

builder.Services.AddControllers();

builder.Services.AddSingleton<VasiConnection>();

builder.Services.AddScoped<ServiceTrapeziwn>();
builder.Services.AddScoped<ServiceSeirwn>();
builder.Services.AddScoped<GirlService>();
builder.Services.AddScoped<ServiceVasis>();

var app = builder.Build();

app.MapControllers();

app.Run();
