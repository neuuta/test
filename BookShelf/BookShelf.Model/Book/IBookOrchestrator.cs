using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace BookShelf.Model.Book;

public interface IBookOrchestrator
{
    Task<BookDto> CreateBookAsync(BookDto book);
    Task<BookDto> GetBookByIdAsync(int bookId);
    Task<BookDto> DeleteBookByIdAsync(int bookId);
    Task<IEnumerable<BookDto>> GetAllBooksAsync();
    Task<BookDto> UpdateBookAsync(int bookId, BookDto book);

    Task<(IEnumerable<BookDto> Items, int TotalCount)> GetBooksPagedAsync(int pageNumber, int pageSize);
}
