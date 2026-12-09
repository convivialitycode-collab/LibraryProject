using Spectre.Console;

namespace LibraryProject;

internal class Program
{
    private static readonly string DataFolder =
        Path.Combine(Environment.GetFolderPath(Environment.SpecialFolder.LocalApplicationData),
            "Library");

    private static readonly LibraryManager Library =
        new(Path.Combine(DataFolder, "books.json"));

    private static readonly GenreManager Genres =
        new(Path.Combine(DataFolder, "genres.json"));

    private static readonly LoginManager LoginManager = new();

    private static void Main()
    {
        Genres.RemoveEmptyDefaults(HasBooks);

        while (true)
        {
            ShowHeader();
            Account? account = LoginManager.Login();

            if (account == null)
                break;

            if (account.CanManageBooks)
                LibrarianMenu();
            else
                GuestMenu();
        }

        
    }

    private static void ShowHeader()
    {
        AnsiConsole.Clear();
        AnsiConsole.Write(new FigletText(AppInfo.Name)
            .Centered()
            .Color(Color.MediumPurple));
        AnsiConsole.Write(new Rule("[#F9A8D4]shelves[/]")
            .RuleStyle(new Style(Color.MediumPurple)));
    }

    private static bool HasBooks(string genre)
        => Library.Books.Any(b => b.Genre.Equals(genre, StringComparison.OrdinalIgnoreCase));

    private static void GuestMenu()
    {
        while (true)
        {
            ShowHeader();
            string[] options =
            {
                "Browse all books",
                "Search by title",
                "Search by author",
                "Browse by genre",
                "View all genres",
                "Log out"
            };

            string choice = ShowMenu("Guest Menu", options);

            switch (choice)
            {
                case "Browse all books": BrowseBooks(Library.Books.ToList()); break;
                case "Search by title": SearchBooks("title"); break;
                case "Search by author": SearchBooks("author"); break;
                case "Browse by genre": BrowseGenre(); break;
                case "View all genres": Genres.ShowGenres(HasBooks); Pause(); break;
                case "Log out": return;
            }
        }
    }

    private static void LibrarianMenu()
    {
        while (true)
        {
            ShowHeader();
            string[] options =
            {
                "Browse all books",
                "Add a book",
                "Search by title",
                "Search by author",
                "Browse by genre",
                "Edit a book",
                "Delete a book",
                "Manage genres",
                "Log out"
            };

            string choice = ShowMenu("Librarian Menu", options);

            switch (choice)
            {
                case "Browse all books": BrowseBooks(Library.Books.ToList()); break;
                case "Add a book": AddBook(); break;
                case "Search by title": SearchBooks("title"); break;
                case "Search by author": SearchBooks("author"); break;
                case "Browse by genre": BrowseGenre(); break;
                case "Edit a book": EditBook(); break;
                case "Delete a book": DeleteBook(); break;
                case "Manage genres": ManageGenres(); break;
                case "Log out": return;
            }
        }
    }

    private static string ShowMenu(string title, string[] options)
    {
        AnsiConsole.Write(new Rule($"[#C4B5FD]{Markup.Escape(title)}[/]")
            .RuleStyle(new Style(Color.MediumPurple)));

        return AnsiConsole.Prompt(
            new SelectionPrompt<string>()
                .PageSize(12)
                .MoreChoicesText("")
                .HighlightStyle(new Style(Color.MediumPurple))
                .AddChoices(options));
    }

    private static void BrowseBooks(List<Book> books)
    {
        if (books.Count == 0)
        {
            ShowInfo("No books found.");
            Pause();
            return;
        }

        while (true)
        {
            ShowHeader();
            Library.ShowBooksTable(books);
            var bookChoices = books
                .Select(book => $"#{book.Id} — {book.Title} by {book.Author}")
                .Append("← Back")
                .ToArray();

            string selectedChoice = AnsiConsole.Prompt(
                new SelectionPrompt<string>()
                    .PageSize(20)
                    .MoreChoicesText("")
                    .HighlightStyle(new Style(Color.MediumPurple))
                    .AddChoices(bookChoices));

            if (selectedChoice == "← Back")
                return;

            int selectedId = int.Parse(selectedChoice.Split('—')[0].Trim().TrimStart('#'));
            Book? selected = books.FirstOrDefault(book => book.Id == selectedId);
            if (selected == null)
                continue;

            ShowHeader();
            Library.ShowBookDetails(selected);
            Pause();
        }
    }

    private static void SearchBooks(string searchType)
    {
        string query = ReadNonEmpty(searchType == "title" ? "Title" : "Author");
        List<Book> results = searchType switch
        {
            "title" => Library.SearchByTitle(query),
            "author" => Library.SearchByAuthor(query),
            _ => Library.SearchByGenre(query)
        };

        BrowseBooks(results);
    }

    private static void BrowseGenre()
    {
        string genre = Genres.ChooseGenre(HasBooks);
        if (string.IsNullOrEmpty(genre))
            return;

        BrowseBooks(Library.SearchByGenre(genre));
    }

    private static void AddBook()
    {
        ShowHeader();
        AnsiConsole.Write(new Rule("[#F9A8D4]Add a new book[/]").RuleStyle(new Style(Color.MediumPurple)));

        string title = ReadNonEmpty("Book title");
        string author = ReadNonEmpty("Author");
        int year = ReadYear();

        string genre = Genres.ChooseGenre();
        if (string.IsNullOrEmpty(genre))
            return;

        string summary = ReadNonEmpty("Short summary");
        Library.AddBook(title, author, year, genre, summary);

        ShowSuccess("The book has been added to the shelves!");
        Pause();
    }

    private static void EditBook()
    {
        if (Library.Books.Count == 0)
        {
            ShowInfo("There are no books to edit.");
            Pause();
            return;
        }

        BrowseBooksForLibrarianSelection(out Book? book);
        if (book == null)
            return;

        string title = ReadNonEmpty("New title");
        string author = ReadNonEmpty("New author");
        int year = ReadYear();
        string genre = Genres.ChooseGenre();
        if (string.IsNullOrEmpty(genre))
            return;
        string summary = ReadNonEmpty("New summary");

        Library.EditBook(book.Id, title, author, year, genre, summary);
        ShowSuccess("Book details updated.");
        Pause();
    }

    private static void DeleteBook()
    {
        if (Library.Books.Count == 0)
        {
            ShowInfo("There are no books to delete.");
            Pause();
            return;
        }

        BrowseBooksForLibrarianSelection(out Book? book);
        if (book == null)
            return;

        string answer = AnsiConsole.Prompt(
            new SelectionPrompt<string>()
                .Title($"Delete '{Markup.Escape(book.Title)}'")
                .HighlightStyle(new Style(Color.MediumPurple))
                .AddChoices("No, keep the book", "Yes, delete it"));

        if (answer == "Yes, delete it")
        {
            Library.DeleteBook(book.Id);
            ShowSuccess("Book deleted.");
        }
        else
        {
            ShowInfo("Delete cancelled.");
        }

        Pause();
    }

    private static void BrowseBooksForLibrarianSelection(out Book? selected)
    {
        selected = null;
        ShowHeader();
        Library.ShowBooksTable();

        var choices = Library.Books
            .Select(book => $"#{book.Id} — {book.Title} by {book.Author}")
            .Append("← Cancel")
            .ToArray();

        string choice = AnsiConsole.Prompt(
            new SelectionPrompt<string>()
                .PageSize(20)
                .MoreChoicesText("")
                .HighlightStyle(new Style(Color.MediumPurple))
                .AddChoices(choices));

        if (choice == "← Cancel")
            return;

        int id = int.Parse(choice.Split('—')[0].Trim().TrimStart('#'));
        selected = Library.Books.FirstOrDefault(book => book.Id == id);
    }

    private static void ManageGenres()
    {
        while (true)
        {
            ShowHeader();
            Genres.ShowGenres();
            string choice = AnsiConsole.Prompt(
                new SelectionPrompt<string>()
                    .MoreChoicesText("")
                    .HighlightStyle(new Style(Color.MediumPurple))
                    .AddChoices("Add a genre", "← Back"));

            if (choice == "← Back")
                return;

            string name = ReadNonEmpty("New genre name");
            if (Genres.AddGenre(name))
                ShowSuccess("Genre added.");
            else
                ShowError("That genre already exists or the name is invalid.");

            Pause();
        }
    }

    private static string ReadNonEmpty(string prompt)
    {
        while (true)
        {
            string value = ReadLine($"{prompt}: ").Trim();
            if (!string.IsNullOrWhiteSpace(value))
                return value;

            ShowError("This field cannot be empty.");
        }
    }

    private static int ReadYear()
    {
        while (true)
        {
            string input = ReadNonEmpty("Publication year");
            if (int.TryParse(input, out int year) && year >= 1 && year <= DateTime.Now.Year)
                return year;

            ShowError($"Enter a year between 1 and {DateTime.Now.Year}.");
        }
    }

    private static string ReadLine(string prompt)
    {
        AnsiConsole.Markup($"[#F9A8D4]{Markup.Escape(prompt)}[/]");
        return Console.ReadLine() ?? "";
    }

    private static void Pause()
    {
        Console.ReadKey(true);
    }

    private static void ShowError(string message)
        => AnsiConsole.MarkupLine($"[#FCA5A5]{Markup.Escape(message)}[/]");

    private static void ShowInfo(string message)
        => AnsiConsole.MarkupLine($"[#DDD6FE]{Markup.Escape(message)}[/]");

    private static void ShowSuccess(string message)
        => AnsiConsole.MarkupLine($"[#86EFAC]{Markup.Escape(message)}[/]");
}
