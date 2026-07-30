using System.Text.Json.Serialization;
using BeinHazmanimFinderAPI.Repos;
using BeinHazmanimFinderAPI.Services;


var builder = WebApplication.CreateBuilder(args);

builder.Services.AddControllers();
builder.Services.AddEndpointsApiExplorer();
builder.Services.AddSwaggerGen();

builder.Services.AddSingleton<IAccommodationRepo, AccommodationRepo>();
builder.Services.AddSingleton<IActivityPlaceRepo, ActivityPlaceRepo>();

builder.Services.AddScoped<IUserServices, UserServices>();

builder.Services.AddControllers()
    .AddJsonOptions(options =>
    {
        options.JsonSerializerOptions.Converters.Add(new JsonStringEnumConverter());
    });

var app = builder.Build();

if (app.Environment.IsDevelopment())
{
    app.UseSwagger();
    app.UseSwaggerUI();
}

app.UseHttpsRedirection();
app.UseAuthorization();
app.MapControllers();

app.Run();