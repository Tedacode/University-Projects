namespace LibraryIterator;

// Knows how to step through a sequence
public interface IIterator<T>
{
    bool    HasNext();
    T       Next();
    void    Reset();
}

// Any collection that can produce an iterator
public interface IIterable<T>
{
    IIterator<T> CreateIterator();
}