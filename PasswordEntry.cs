namespace CofreSenhas;

public sealed class PasswordEntry
{
    public Guid Id { get; set; } = Guid.NewGuid();
    public string Service { get; set; } = string.Empty;
    public string Username { get; set; } = string.Empty;
    public string Password { get; set; } = string.Empty;
}
