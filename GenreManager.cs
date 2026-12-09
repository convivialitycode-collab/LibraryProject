using System.Text.Json;
using Spectre.Console;

namespace LibraryProject;

public class GenreManager
{
    private readonly List<Genre> genres = new();
    private readonly string filePath;

    public IReadOnlyList<Genre> Genres => genres;

    public GenreManager(string filePath)
    {
        this.filePath = filePath;
        Load();

        if (genres.Count == 0)
        {
            genres.AddRange(new[]
            {
                "Fantasy", "Mystery", "Romance", "Adventure",
                "Classic", "Horror", "Science Fiction"
            }.Select(name => new Genre(name)));

            Save();
        }
    }

    public bool AddGenre(string name)
    {
        name = name.Trim();

        if (string.IsNullOrWhiteSpace(name) || Contains(name))
            return false;

        genres.Add(new Genre(name));
        Save();
        return true;
    }

    public bool Contains(string name)
        => genres.Any(g => g.Name.Equals(name, StringComparison.OrdinalIgnoreCase));

    // Cleans up genres from older saved files that were never used by any book.
    public void RemoveEmptyDefaults(Func<string, bool> hasBooks)
    {
        string[] oldDefaults = { "Drama", "Historical Fiction", "Young Adult", "Other" };

        int removed = genres.RemoveAll(g =>
            oldDefaults.Contains(g.Name, StringComparer.OrdinalIgnoreCase) && !hasBooks(g.Name));

        if (removed > 0)
            Save();
    }

    public string ChooseGenre(Func<string, bool>? filter = null)
    {
        List<Genre> available = Filter(filter);
        if (available.Count == 0)
            return "";

        string[] choices = available.Select(item => item.Name).Append("← Cancel").ToArray();

        string selected = AnsiConsole.Prompt(
            new SelectionPrompt<string>()
                .PageSize(15)
                .MoreChoicesText("")
                .HighlightStyle(new Style(Color.MediumPurple))
                .AddChoices(choices));

        return selected == "← Cancel" ? "" : selected;
    }

    public void ShowGenres(Func<string, bool>? filter = null)
    {
        List<Genre> available = Filter(filter);
        if (available.Count == 0)
        {
            AnsiConsole.MarkupLine("[#F9A8D4]There are no genres yet.[/]");
            return;
        }

        var table = new Table()
            .Border(TableBorder.Rounded)
            .BorderColor(Color.MediumPurple)
            .AddColumn("[#F9A8D4]Available genres[/]");

        foreach (Genre genre in available)
            table.AddRow(Markup.Escape(genre.Name));

        AnsiConsole.Write(table);
    }

    private List<Genre> Filter(Func<string, bool>? filter)
        => filter == null ? genres.ToList() : genres.Where(g => filter(g.Name)).ToList();

    private void Load()
    {
        try
        {
            if (!File.Exists(filePath))
                return;

            List<Genre>? loaded = JsonSerializer.Deserialize<List<Genre>>(File.ReadAllText(filePath));
            if (loaded != null)
                genres.AddRange(loaded.Where(g => !string.IsNullOrWhiteSpace(g.Name)));
        }
        catch
        {
            AnsiConsole.MarkupLine("[#FCA5A5]Could not load genres. Default genres will be used.[/]");
        }
    }

    private void Save()
    {
        Directory.CreateDirectory(Path.GetDirectoryName(filePath)!);
        File.WriteAllText(filePath, JsonSerializer.Serialize(genres, new JsonSerializerOptions
        {
            WriteIndented = true
        }));
    }
}
