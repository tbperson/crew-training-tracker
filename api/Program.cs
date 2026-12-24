using System.Text.Json.Serialization;

var builder = WebApplication.CreateBuilder(args);
builder.Services.ConfigureHttpJsonOptions(options =>
    options.SerializerOptions.Converters.Add(new JsonStringEnumConverter()));

var app = builder.Build();

var team = new List<Staff>
{
    new Staff(1, "Maria", Role.Manager),
    new Staff(2, "Alex", Role.Trainer),
    new Staff(3, "Sam", Role.Crew)
};

var stations = new List<Station>
{
    new Station(1, "Fries"),
    new Station(2, "Grill"),
    new Station(3, "Till")
};

app.MapGet("/staff/{id}", (int id) =>
{
    var staff = team.FirstOrDefault(s => s.Id == id);
    
    if (staff == null)
    {
        return Results.NotFound("Staff not found");
    }

    return Results.Ok(staff);

});

app.MapGet("/stations/{id}", (int id) =>
{
    var station = stations.FirstOrDefault(s => s.Id == id);

    if (station == null)
    {
        return Results.NotFound("Station not found");
    }

    return Results.Ok(station);
});

app.MapPost("/stations", (NewStation request) =>
{

    if (string.IsNullOrWhiteSpace(request.Name))
    {
        return Results.BadRequest("Enter a station name");
    }

    if (stations.Any(s => s.Name == request.Name))
    {
        return Results.Conflict("That station already exists");
    }

    var station = new Station(stations.Count + 1, request.Name);
    stations.Add(station);
    return Results.Created($"/stations/{station.Id}", station);

    
});

app.Run();