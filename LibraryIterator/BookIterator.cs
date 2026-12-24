namespace LibraryIterator;

public class BookIterator : IIterator<Book>
{
    private readonly List<Book> _books;
    private int _position = 0;

    public BookIterator(List<Book> books) => _books = books;

    // Is there still a book ahead?
    public bool HasNext() => _position < _books.Count;

    // Return current book and advance the cursor
    public Book Next() => _books[_position++];

    // Rewind to the beginning
    public void Reset() => _position = 0;
}