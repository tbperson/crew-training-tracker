using System.Text.Json.Serialization;

var builder = WebApplication.CreateBuilder(args);
builder.Services.ConfigureHttpJsonOptions(options =>
    options.SerializerOptions.Converters.Add(new JsonStringEnumConverter()));

var app = builder.Build();

var team = new List<Staff>
{
    new Staff("Maria", Role.Manager),
    new Staff("Alex", Role.Trainer),
    new Staff("Sam", Role.Crew)
};

var stations = new List<Station>
{
    new Station(1, "Fries"),
    new Station(2, "Grill"),
    new Station(3, "Till")
};

app.MapGet("/staff", () => team);
app.MapGet("/stations",()=> stations);
app.Run();