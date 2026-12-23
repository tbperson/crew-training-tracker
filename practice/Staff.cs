public enum Role {Crew = 1, Trainer = 2, Manager = 3}

public class Staff
{
    public string Name { get; }
    public Role Role { get; }

    public Staff(string name, Role role)
    {
        Name = name;
        Role = role;
    }
}