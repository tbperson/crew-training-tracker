var maria = new Staff("Maria", Role.Manager);
var alex = new Staff("Alex", Role.Trainer);
var ben = new Staff("Ben", Role.Trainer);
var sam = new Staff("Sam", Role.Crew);

Console.WriteLine($"Maria verifies Alex: {maria.CanVerify(alex)}");
Console.WriteLine($"Alex verifies Sam: {alex.CanVerify(sam)}");
Console.WriteLine($"Alex verifies Ben: {alex.CanVerify(ben)}");
Console.WriteLine($"Sam verifies Maria: {sam.CanVerify(maria)}");

Console.WriteLine($"Maria is a manager: {maria.IsManager()}");
Console.WriteLine($"Sam is a manager: {sam.IsManager()}");