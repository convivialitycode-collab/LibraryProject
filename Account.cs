namespace LibraryProject;

public abstract class Account
{
    public string Username { get; }

    protected Account(string username)
    {
        Username = username;
    }

    public abstract string Role { get; }
    public abstract bool CanManageBooks { get; }
}
