using System.Text.Json.Serialization;
using Microsoft.EntityFrameworkCore;
using PanzioProjekt2026.Data;
using PanzioProjekt2026.Services;
using PanzioProjekt2026.Swagger;
using System.Globalization;


CultureInfo.DefaultThreadCurrentCulture = CultureInfo.InvariantCulture;
CultureInfo.DefaultThreadCurrentUICulture = CultureInfo.InvariantCulture;

var builder = WebApplication.CreateBuilder(args);

// Add services to the container.

builder.Services.AddDbContext<PanzioDbContext>(options =>
    options.UseSqlite(builder.Configuration.GetConnectionString("PanzioDbKapcsolat")));
builder.Services.AddScoped<IBookingValidationService, BookingValidationService>();
builder.Services.AddScoped<IGuestValidationService, GuestValidationService>();
builder.Services.AddScoped<IPaginationValidationService, PaginationValidationService>();
builder.Services.AddScoped<IReviewValidationService, ReviewValidationService>();

builder.Services.AddControllers().AddJsonOptions(options =>
{
    options.JsonSerializerOptions.ReferenceHandler = ReferenceHandler.IgnoreCycles;
    options.JsonSerializerOptions.Converters.Add(new JsonStringEnumConverter());
});
// Learn more about configuring OpenAPI at https://aka.ms/aspnet/openapi
builder.Services.AddOpenApi();
builder.Services.AddSwaggerGen(options =>
{
    options.SchemaFilter<RoomCreateDtoExampleFilter>();
});

var app = builder.Build();

// Configure the HTTP request pipeline.
if (app.Environment.IsDevelopment())
{
    app.MapOpenApi();
}

app.UseHttpsRedirection();

app.UseAuthorization();
app.UseSwagger();
app.UseSwaggerUI();

app.MapControllers();

app.Run();
