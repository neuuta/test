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
}
