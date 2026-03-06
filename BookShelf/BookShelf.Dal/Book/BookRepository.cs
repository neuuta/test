using AutoMapper;
using BookShelf.Model.Book;
using Microsoft.EntityFrameworkCore;

namespace BookShelf.Dal.Book;

public class BookRepository : IBookRepository
{
    private readonly IMapper _mapper;  
    private readonly SqlDbContext _context;
    public BookRepository(
        IMapper mapper,
        SqlDbContext context)
    {
        _mapper = mapper;   
        _context = context;
    }
    public async Task<BookDto> CreateBookAsync(BookDto book)
    {
        var entity = _mapper.Map<BookDao>(book);    

        var entry = _context.Books.Add(entity);

        await _context.SaveChangesAsync();

        return _mapper.Map<BookDto>(entry.Entity);
    }

    public async Task<BookDto> GetBookByIdAsync(int bookId)
    {
        var entity = await _context.Books
            .AsNoTracking()
            .SingleOrDefaultAsync(c=>c.Id == bookId);

        return _mapper.Map<BookDto>(entity);
    }

    public async Task<BookDto> DeleteBookAsync(int bookId)
    {
        var entity = await _context.Books.SingleOrDefaultAsync(c=>c.Id == bookId);

        if (entity != null)
        {
            _context.Books.Remove(entity);

            await _context.SaveChangesAsync();

            return _mapper.Map<BookDto>(entity);
        }

        return null;
    }

    public async Task<IEnumerable<BookDto>> GetAllBooksAsync()
    {
        var entities = await _context.Books
        .AsNoTracking()
        .ToListAsync();

        return _mapper.Map<IEnumerable<BookDto>>(entities);
    }

    public async Task<BookDto> UpdateBookAsync(int bookId, BookDto book)
    {
        var entity = await _context.Books.SingleOrDefaultAsync(c => c.Id == bookId);

        if (entity != null)
        {
            entity.Name = book.Name;
            entity.PublishedDate = book.PublishedDate;
            entity.PageCount = book.PageCount;

            await _context.SaveChangesAsync();

            return _mapper.Map<BookDto>(entity);
        }

        return null;
    }

    public async Task<(IEnumerable<BookDto> Items, int TotalCount)> GetBooksPagedAsync(int pageNumber, int pageSize)
    {
        var totalCount = await _context.Books.CountAsync();

        var entities = await _context.Books
            .AsNoTracking()
            .Skip((pageNumber - 1) * pageSize)
            .Take(pageSize)
            .ToListAsync();

        var items = _mapper.Map<IEnumerable<BookDto>>(entities);

        return (items, totalCount);
    }
}
