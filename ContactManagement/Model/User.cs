using ContactManagement.Exceptions;

public class User
{
    public long Id { get; private set; }
    public string Name { get; private set; }
    public string Email { get; private set; }
    public string PasswordHash { get; private set; }
    public DateTimeOffset CreateDate { get; private set; }

    public User() { }

    public User(string name, string email)
    {
        Name = name;
        Email = email;
        CreateDate = DateTimeOffset.UtcNow;
    }

    public void SetPassword(string password)
    {
        if (string.IsNullOrWhiteSpace(password))
            throw new ValidationException("Password invalid.");

        PasswordHash = BCrypt.Net.BCrypt.HashPassword(password);
    }

    public bool CheckPassword(string password)
    {
        return BCrypt.Net.BCrypt.Verify(password, PasswordHash);
    }
}
