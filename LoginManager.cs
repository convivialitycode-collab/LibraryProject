using Spectre.Console;

namespace LibraryProject;

public class LoginManager
{
    private const string GuestChoice = "Enter as guest";
    private const string LibrarianChoice = "Librarian login";
    private const string ExitChoice = "Exit";

    public Account? Login()
    {
        while (true)
        {
            AnsiConsole.Clear();
            AnsiConsole.Write(new Panel(
                    $"[#F5D0FE]Welcome to {AppInfo.Name}![/]\n\n" +
                    $"[#DDD6FE]{Markup.Escape(AppInfo.Tagline)}[/]")
                .Header("[#C4B5FD] Welcome [/]")
                .Border(BoxBorder.Rounded)
                .BorderStyle(new Style(Color.MediumPurple)));

            string choice = AnsiConsole.Prompt(
                new SelectionPrompt<string>()
                    .MoreChoicesText("")
                    .HighlightStyle(new Style(Color.MediumPurple))
                    .AddChoices(GuestChoice, LibrarianChoice, ExitChoice));

            if (choice == ExitChoice)
                return null;

            if (choice == GuestChoice)
                return new GuestAccount();

            string username = ReadInput("Username: ").Trim();
            string password = ReadInput("Password: ");

            if (username.Equals("CC", StringComparison.OrdinalIgnoreCase) &&
                password == "1313")
            {
                AnsiConsole.MarkupLine("\n[#86EFAC]Welcome, librarian![/]");
                Thread.Sleep(800);
                return new LibrarianAccount("librarian");
            }

            ShowError("Incorrect username or password.");
            Thread.Sleep(1500);
        }
    }

    private static string ReadInput(string prompt)
    {
        AnsiConsole.Markup($"[#F9A8D4]{Markup.Escape(prompt)}[/]");
        return Console.ReadLine() ?? "";
    }

    private static void ShowError(string message)
    {
        AnsiConsole.MarkupLine($"[#FCA5A5]{Markup.Escape(message)}[/]");
    }
}
