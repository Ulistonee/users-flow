namespace Server.Data;

public class User
{
    public Guid Id { get; set; }
    public string Name { get; set; } = "";
    public string Email { get; set; } = "";
    public string PasswordHash { get; set; } = "";
    public bool IsEmailConfirmed { get; set; }
    public bool IsBlocked { get; set; }
    public Guid ConfirmationToken { get; set; }
    public DateTime RegisteredAt { get; set; }
    public DateTime? LastLoginAt { get; set; }
}
