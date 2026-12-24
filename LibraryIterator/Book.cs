namespace LibraryIterator;

public class Book
{
    public string Title    { get; }
    public string Author   { get; }
    public string Category { get; }

    public Book(string title, string author, string category)
    {
        Title    = title;
        Author   = author;
        Category = category;
    }

    public override string ToString() =>
        $"  [{Category}] \"{Title}\" by {Author}";
}