using BookShelf.Model.Book;
using BookShelf.Model.Exception;


namespace BookShelf.Orchestrator.Book;

public class BookOrchestrator : IBookOrchestrator
{
    private readonly IBookRepository _repository;
    public BookOrchestrator(
        IBookRepository repository)
    {
        _repository = repository;
    }
    public async Task<BookDto> CreateBookAsync(BookDto book)
    {
        return await _repository.CreateBookAsync(book);
    }

    public async Task<BookDto> GetBookByIdAsync(int bookId)
    {
        var book = await _repository.GetBookByIdAsync(bookId);

        if (book == null) 
        {
            throw new EntityNotFound($"Book with id {bookId} not found.");
        }

        return book;
    }

    public async Task<BookDto> DeleteBookByIdAsync(int bookId)
    {
        await GetBookByIdAsync(bookId);

        return await _repository.DeleteBookAsync(bookId);
    }

    public async Task<IEnumerable<BookDto>> GetAllBooksAsync()
    {
        return await _repository.GetAllBooksAsync();
    }

    public async Task<BookDto> UpdateBookAsync(int bookId, BookDto book)
    {
        await GetBookByIdAsync(bookId);

        return await _repository.UpdateBookAsync(bookId, book);
    }

    public async Task<(IEnumerable<BookDto> Items, int TotalCount)> GetBooksPagedAsync(int pageNumber, int pageSize)
    {
        return await _repository.GetBooksPagedAsync(pageNumber, pageSize);
    }
}
