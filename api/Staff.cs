public enum Role {Crew = 1, Trainer = 2, Manager = 3}

public class Staff
{
    public int Id { get; private set; }
    public string Name { get; private set; }
    public Role Role { get; private set; }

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