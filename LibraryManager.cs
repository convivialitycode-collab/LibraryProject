using System.Text.Json;
using Spectre.Console;

namespace LibraryProject;

public class LibraryManager
{
    private readonly List<Book> books = new();
    private readonly string filePath;
    private int nextId = 1;

    public IReadOnlyList<Book> Books => books;

    public LibraryManager(string filePath)
    {
        this.filePath = filePath;
        Load();

        if (books.Count == 0)
        {
            AddSampleBooks();
            Save();
        }

        nextId = books.Count == 0 ? 1 : books.Max(book => book.Id) + 1;
    }

    public Book AddBook(string title, string author, int year, string genre, string summary)
    {
        var book = new Book
        {
            Id = nextId++,
            Title = title.Trim(),
            Author = author.Trim(),
            PublicationYear = year,
            Genre = genre,
            Summary = summary.Trim()
        };

        books.Add(book);
        Save();
        return book;
    }

    public bool EditBook(int id, string title, string author, int year, string genre, string summary)
    {
        Book? book = books.FirstOrDefault(b => b.Id == id);
        if (book == null)
            return false;

        book.Title = title.Trim();
        book.Author = author.Trim();
        book.PublicationYear = year;
        book.Genre = genre;
        book.Summary = summary.Trim();
        Save();
        return true;
    }

    public bool DeleteBook(int id)
    {
        Book? book = books.FirstOrDefault(b => b.Id == id);
        if (book == null)
            return false;

        books.Remove(book);
        Save();
        return true;
    }

    public List<Book> SearchByTitle(string query)
        => books.Where(b => b.Title.Contains(query, StringComparison.OrdinalIgnoreCase)).ToList();

    public List<Book> SearchByAuthor(string query)
        => books.Where(b => b.Author.Contains(query, StringComparison.OrdinalIgnoreCase)).ToList();

    public List<Book> SearchByGenre(string query)
        => books.Where(b => b.Genre.Contains(query, StringComparison.OrdinalIgnoreCase)).ToList();

    public void ShowBookDetails(Book book)
    {
        string summary = string.IsNullOrWhiteSpace(book.Summary)
            ? "No summary has been added yet."
            : Markup.Escape(book.Summary);

        var content =
            $"[#F5D0FE]{Markup.Escape(book.Title)}[/]\n" +
            $"[italic]{Markup.Escape(book.Author)}[/] · {book.PublicationYear}\n" +
            $"[#F9A8D4]Genre:[/] {Markup.Escape(book.Genre)}\n\n" +
            summary;

        AnsiConsole.Write(new Panel(content)
            .Header("[#C4B5FD]✿ Book of the moment ✿[/]")
            .Border(BoxBorder.Rounded)
            .BorderStyle(new Style(Color.MediumPurple))
            .Padding(2, 1));
    }

    public void ShowBooksTable(IEnumerable<Book>? source = null)
    {
        List<Book> list = (source ?? books).OrderBy(b => b.Title).ToList();

        if (list.Count == 0)
        {
            AnsiConsole.MarkupLine("[#F9A8D4]There are no books on these shelves yet.[/]");
            return;
        }

        var table = new Table()
            .Border(TableBorder.Rounded)
            .BorderColor(Color.MediumPurple)
            .Title("[#C4B5FD]✿ Books on our shelves ✿[/]");

        table.AddColumn("[#F9A8D4]No.[/]");
        table.AddColumn("[#F9A8D4]Title[/]");
        table.AddColumn("[#F9A8D4]Author[/]");
        table.AddColumn("[#F9A8D4]Year[/]");
        table.AddColumn("[#F9A8D4]Genre[/]");

        foreach (Book book in list)
        {
            table.AddRow(
                book.Id.ToString(),
                Markup.Escape(book.Title),
                Markup.Escape(book.Author),
                book.PublicationYear.ToString(),
                Markup.Escape(book.Genre));
        }

        AnsiConsole.Write(table);
    }

    private void AddSampleBooks()
    {
        AddSeed("Pride and Prejudice", "Jane Austen", 1813, "Romance",
            "Elizabeth Bennet navigates family expectations, manners and first impressions as she gets to know the proud Mr. Darcy.");
        AddSeed("Alice's Adventures in Wonderland", "Lewis Carroll", 1865, "Fantasy",
            "Alice follows a White Rabbit into a strange world filled with curious characters, puzzling conversations and unexpected adventures.");
        AddSeed("The Hobbit", "J.R.R. Tolkien", 1937, "Fantasy",
            "Bilbo Baggins leaves his comfortable home and joins a company of dwarves on a journey to reclaim their treasure from a dragon.");
        AddSeed("Little Women", "Louisa May Alcott", 1868, "Classic",
            "The four March sisters grow up, discover their ambitions and face life's changes while holding on to their close family bond.");
        AddSeed("Jane Eyre", "Charlotte Brontë", 1847, "Romance",
            "An independent young woman becomes a governess at Thornfield Hall, where she finds affection and uncovers unsettling secrets.");
        AddSeed("The Secret Garden", "Frances Hodgson Burnett", 1911, "Adventure",
            "A lonely girl discovers a hidden garden. Caring for it helps her build friendships and brings new life to the people around her.");
        AddSeed("Frankenstein", "Mary Shelley", 1818, "Horror",
            "Victor Frankenstein creates a living being and must face the consequences of his ambition and his failure to take responsibility.");
        AddSeed("Dracula", "Bram Stoker", 1897, "Horror",
            "Through letters and diary entries, a group of people uncover the threat posed by the mysterious Count Dracula.");
        AddSeed("The Adventures of Sherlock Holmes", "Arthur Conan Doyle", 1892, "Mystery",
            "This collection follows Sherlock Holmes and Dr. Watson as they solve unusual cases through observation and logical reasoning.");
        AddSeed("Around the World in Eighty Days", "Jules Verne", 1873, "Adventure",
            "Phileas Fogg makes a wager that he can travel around the world in eighty days, beginning a race against time.");
        AddSeed("The Wonderful Wizard of Oz", "L. Frank Baum", 1900, "Fantasy",
            "After a storm carries Dorothy to Oz, she travels toward the Emerald City with companions who each hope to find something they need.");
        AddSeed("A Christmas Carol", "Charles Dickens", 1843, "Classic",
            "The miserly Ebenezer Scrooge is visited by mysterious spirits who encourage him to reconsider his life and the way he treats others.");
        AddSeed("The Time Machine", "H. G. Wells", 1895, "Science Fiction",
            "An inventor travels far into the future and discovers how humanity and the world have changed over time.");
        AddSeed("The Call of the Wild", "Jack London", 1903, "Adventure",
            "Buck is taken from his familiar home to the Yukon, where he must adapt to a challenging new life.");
        AddSeed("The Picture of Dorian Gray", "Oscar Wilde", 1890, "Classic",
            "Dorian Gray becomes fascinated with preserving his youth, while a portrait reveals the effects of his choices.");
    }

    private void AddSeed(string title, string author, int year, string genre, string summary)
    {
        books.Add(new Book
        {
            Id = nextId++,
            Title = title,
            Author = author,
            PublicationYear = year,
            Genre = genre,
            Summary = summary
        });
    }

    private void Load()
    {
        try
        {
            if (!File.Exists(filePath))
                return;

            List<Book>? loaded = JsonSerializer.Deserialize<List<Book>>(File.ReadAllText(filePath));
            if (loaded != null)
                books.AddRange(loaded);
        }
        catch
        {
            AnsiConsole.MarkupLine("[#FCA5A5]Could not read the saved book list. Sample books will be loaded.[/]");
            books.Clear();
        }
    }

    private void Save()
    {
        Directory.CreateDirectory(Path.GetDirectoryName(filePath)!);
        File.WriteAllText(filePath, JsonSerializer.Serialize(books, new JsonSerializerOptions
        {
            WriteIndented = true
        }));
    }
}
