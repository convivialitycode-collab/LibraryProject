namespace LibraryProject;

public class Genre
{
    public string Name { get; set; } = "";

    public Genre() { }

    public Genre(string name)
    {
        Name = name;
    }

    public override string ToString() => Name;
}
