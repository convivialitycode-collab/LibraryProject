namespace LibraryProject;

public sealed class GuestAccount : Account
{
    public GuestAccount() : base("guest") { }

    public override string Role => "Guest";
    public override bool CanManageBooks => false;
}
