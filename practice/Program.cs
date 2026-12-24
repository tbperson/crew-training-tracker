// test adding staff and assigning them roles 
var maria = new Staff("Maria", Role.Manager);
var alex = new Staff("Alex", Role.Trainer);
var ben = new Staff("Ben", Role.Trainer);
var sam = new Staff("Sam", Role.Crew);

// call methods to test if users can verify other users
Console.WriteLine($"Maria verifies Alex: {maria.CanVerify(alex)}");
Console.WriteLine($"Alex verifies Sam: {alex.CanVerify(sam)}");
Console.WriteLine($"Alex verifies Ben: {alex.CanVerify(ben)}");
Console.WriteLine($"Sam verifies Maria: {sam.CanVerify(maria)}");

// call method to check if user is a manager
Console.WriteLine($"Maria is a manager: {maria.IsManager()}");
Console.WriteLine($"Sam is a manager: {sam.IsManager()}");

// add a list of staff
var team = new List<Staff>();
team.Add(maria);
team.Add(alex);
team.Add(ben);
team.Add(sam);

// output the team size, each team member and their role
Console.WriteLine($"Team size: {team.Count}");

foreach (var person in team)
{
    Console.WriteLine($"{person.Name} - {person.Role}");
}

//Check who alex can verify
foreach (var person in team)
{
    if (alex.CanVerify(person))
    {
        Console.WriteLine($"Alex can verify {person.Name}");
    }
}

//check for a user, returns null if sam is not found
var found = team.FirstOrDefault(person => person.Name == "Sam");
Console.WriteLine($"Found: {found?.Name}");


// example of a user that doesnt exist
var missing = team.FirstOrDefault(person => person.Name == "Zoe");

if (missing == null)
{
    Console.WriteLine("Not found");
}

//check the amount of trainers
var trainers = team.Where(person => person.Role == Role.Trainer).ToList();
Console.WriteLine($"Trainers: {trainers.Count}");