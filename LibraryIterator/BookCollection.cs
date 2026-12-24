namespace LibraryIterator;

public class BookCollection : IIterable<Book>
{
    private readonly List<Book> _books = new();

    // Add a book to the archive
    public void AddBook(Book book) => _books.Add(book);

    // Returns a default (plain) iterator
    public IIterator<Book> CreateIterator() =>
        new BookIterator(_books);

    // Returns an iterator filtered by category
    public IIterator<Book> CreateCategoryIterator(string category) =>
        new BookIterator(_books.Where(b =>
            b.Category.Equals(category, StringComparison.OrdinalIgnoreCase))
            .ToList());

    // Returns an iterator sorted alphabetically by title
    public IIterator<Book> CreateAlphabeticalIterator() =>
        new BookIterator(_books.OrderBy(b => b.Title).ToList());
}