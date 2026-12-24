public enum Role {Crew = 1, Trainer = 2, Manager = 3}

public class Staff
{
    public int Id {get; }
    public string Name { get; }
    public Role Role { get; }

    /* Constructor method*/
    public Staff(int id, string name, Role role)
    {
        Id = id;
        Name = name;
        Role = role;
    }
    /* Check if someone has permission to verify another */
    public bool CanVerify(Staff other)
    {
        return Role > other.Role;
    }
    /* Check if a user is manager */
    public bool IsManager()
    {
    return Role == Role.Manager;
    }
}