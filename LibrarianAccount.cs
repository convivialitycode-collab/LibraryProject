namespace LibraryProject;

public sealed class LibrarianAccount : Account
{
    public LibrarianAccount(string username) : base(username) { }

    public override string Role => "Librarian";
    public override bool CanManageBooks => true;
}
