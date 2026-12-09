LIBRARBY - C# CONSOLE PROJECT

REQUIREMENTS
- Visual Studio 2022 or later
- .NET 8 SDK
- Internet connection the first time NuGet restores Spectre.Console

OPENING THE PROJECT
1. Extract the ZIP file.
2. Open LibraryProject.csproj in Visual Studio.
3. Wait for NuGet package restore to finish.
4. Build with Ctrl+Shift+B.
5. Run with F5.

LOGIN
Guest:
  Choose "Enter as guest" - no username or password needed.

Librarian:
  Choose "Librarian login"
  Username: librarian
  Password: 1313

FEATURES
- Browse a shelf of 15 sample books.
- Use the arrow keys and Enter to select menus, genres, and books.
- Select a book to open its summary.
- Search by title, author, or genre.
- Librarian can add, edit, and delete books.
- Librarian selects genres from an interactive list.
- Librarian can add new genres.
- Books and genres are saved as JSON files under the user's LocalApplicationData/Library folder.
- Logging out returns directly to the login screen.

NOTES
This is an educational project. The demonstration passwords are hard-coded and are not suitable for a real authentication system.
