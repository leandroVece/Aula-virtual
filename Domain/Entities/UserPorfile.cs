namespace Domain.Entities;

public class UserPorfile
{
    public Guid Id { get; set; }
    public Guid UserId { get; set; }
    public string Name { get; set; }
    public string LastName { get; set; }
    public string Bio { get; set; }
    public bool IsActive { get; set; }

}