using Microsoft.EntityFrameworkCore;
using System.Text.Json.Serialization;


var builder = WebApplication.CreateBuilder(args);
builder.Services.ConfigureHttpJsonOptions(options =>
    options.SerializerOptions.Converters.Add(new JsonStringEnumConverter()));


builder.Services.AddDbContext<AppDbContext>(options =>
options.UseSqlite("Data Source=crew.db"));

var app = builder.Build();

var team = new List<Staff>
{
    new Staff(1, "Maria", Role.Manager),
    new Staff(2, "Alex", Role.Trainer),
    new Staff(3, "Sam", Role.Crew)
};
// id, staffId, stationId, verifiedById, verifiedAt
var verifications = new List<Verification>
{
    new Verification(1, 2, 1, 1, new DateOnly(2026, 12, 1)),
    new Verification(2, 2, 2, 1, new DateOnly(2026, 12, 8)),
    new Verification(3, 3, 2, 2, new DateOnly(2026, 12, 15))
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
app.MapGet("/staff", () =>
{

    return Results.Ok(team);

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

app.MapGet("/stations", () =>
{
    return Results.Ok(stations);
});

app.MapGet("/verifications/{id}", (int id) =>
{
    var verification = verifications.FirstOrDefault(s => s.Id == id);

    if (verification == null)
    {
        return Results.NotFound("Verification not found");
    }

    return Results.Ok(verification);
});
app.MapGet("/verifications", () =>
{

    return Results.Ok(verifications);

});
app.MapGet("/staff/{id}/verifications", (int id) =>
{

    var staff = team.FirstOrDefault(s =>s.Id == id);

    if(staff == null)
    {
        return Results.NotFound("Staff not found");
    }

    var staffVerifications = verifications.Where(v => v.StaffId == id);

    return Results.Ok(staffVerifications);
});
app.MapGet("/stations/{id}/verifications", (int id) =>
{

    var station = stations.FirstOrDefault(s => s.Id == id);

    if (station == null)
    {
        return Results.NotFound("Station not found");
    }
    
    var stationVerifications = verifications.Where(v => v.StationId == id);

    return Results.Ok(stationVerifications);
});
app.MapPost("/stations", (NewStation request) =>
{

    if (string.IsNullOrWhiteSpace(request.Name))
    {
        return Results.BadRequest("Enter a station name");
    }

    if (stations.Any(s => s.Name.Equals(request.Name, StringComparison.OrdinalIgnoreCase)))
    {
        return Results.Conflict("That station already exists");
    }

    var station = new Station(stations.Count + 1, request.Name);
    stations.Add(station);
    return Results.Created($"/stations/{station.Id}", station);

    
});

app.MapPost("/verifications", (NewVerification request) =>
{
    // 400: ids start at 1, and a missing id arrives as 0
    if (request.StaffId <= 0 || request.StationId <= 0 || request.VerifiedById <= 0)
    {
        return Results.BadRequest("Enter a valid staffId, stationId and verifiedById");
    }

    // 404: the staff member, station and verifier must all exist
    var staff = team.FirstOrDefault(s => s.Id == request.StaffId);
    if (staff == null)
    {
        return Results.NotFound("Staff not found");
    }

    var station = stations.FirstOrDefault(s => s.Id == request.StationId);
    if (station == null)
    {
        return Results.NotFound("Station not found");
    }

    var verifier = team.FirstOrDefault(s => s.Id == request.VerifiedById);
    if (verifier == null)
    {
        return Results.NotFound("Verifier not found");
    }

    // 403: the verifier must have a higher role
    if (!verifier.CanVerify(staff))
    {
        return Results.Json("You can only verify someone with a lower role", statusCode: 403);
    }

    // 409: the same person can't be verified on the same station twice
    if (verifications.Any(v => v.StaffId == staff.Id && v.StationId == station.Id))
    {
        return Results.Conflict("That person is already verified on that station");
    }

    // 201: save it and return
    var today = DateOnly.FromDateTime(DateTime.Today);
    var verification = new Verification(verifications.Count + 1, staff.Id, station.Id, verifier.Id, today);
    verifications.Add(verification);
    return Results.Created($"/verifications/{verification.Id}", verification);
});

app.Run();