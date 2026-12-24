using LibraryIterator;

// ── Build the archive ────────────────────────────────────────────────────────
var library = new BookCollection();

library.AddBook(new Book("Clean Code",              "Robert C. Martin", "Programming"));
library.AddBook(new Book("The Pragmatic Programmer","Andrew Hunt",      "Programming"));
library.AddBook(new Book("1984",                    "George Orwell",    "Fiction"));
library.AddBook(new Book("Brave New World",         "Aldous Huxley",    "Fiction"));
library.AddBook(new Book("Deep Work",               "Cal Newport",      "Self-Help"));

// ── 1. Default iterator (insertion order) ────────────────────────────────────
Console.WriteLine("=== All Books (default order) ===");
PrintAll(library.CreateIterator());

// ── 2. Alphabetical iterator ──────────────────────────────────────────────────
Console.WriteLine("\n=== All Books (alphabetical) ===");
PrintAll(library.CreateAlphabeticalIterator());

// ── 3. Category filter iterator ───────────────────────────────────────────────
Console.WriteLine("\n=== Fiction Books Only ===");
PrintAll(library.CreateCategoryIterator("Fiction"));

// ── Helper: walks any IIterator<Book> and prints each book ───────────────────
static void PrintAll(IIterator<Book> iterator)
{
    while (iterator.HasNext())
        Console.WriteLine(iterator.Next());
}