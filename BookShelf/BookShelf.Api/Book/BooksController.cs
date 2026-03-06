using AutoMapper;
using BookShelf.Api.Book.Contract;
using BookShelf.Model.Book;
using Microsoft.AspNetCore.Mvc;
using System.ComponentModel.DataAnnotations;

namespace BookShelf.Api.Book;

[ApiController]
[Route("api/v1/books")]
public class BooksController : ControllerBase
{
    private readonly IMapper _mapper;
    private readonly IBookOrchestrator _bookOrchestrator;

    public BooksController(
        IMapper mapper,
        IBookOrchestrator bookOrchestrator)
    {
        _mapper = mapper;
        _bookOrchestrator = bookOrchestrator;
    }


    [HttpPost]
    public async Task<IActionResult> CreateBookAsync(CreateBook request)
    {
        var book = _mapper.Map<BookDto>(request);

        var createdBook = await _bookOrchestrator.CreateBookAsync(book);

        var response = _mapper.Map<GetBook>(createdBook);

        return Ok(response);
    }


    [HttpGet("{bookId:int}")]
    public async Task<IActionResult> GetBooksAsync([Range(1, int.MaxValue)] int bookId)
    {
        var book = await _bookOrchestrator.GetBookByIdAsync(bookId);

        var response = _mapper.Map<GetBook>(book);

        return Ok(response);
    }

    [HttpDelete("{bookId:int}")]
    public async Task<IActionResult> DeleteBookAsync([Range(1, int.MaxValue)] int bookId)
    {
        var deletedBook = await _bookOrchestrator.DeleteBookByIdAsync(bookId);

        var response = _mapper.Map<GetBook>(deletedBook);

        return Ok(response);
    }

    [HttpGet]
    public async Task<IActionResult> GetAllBooksAsync()
    {
        var books = await _bookOrchestrator.GetAllBooksAsync();

        var response = _mapper.Map<IEnumerable<GetBook>>(books);

        return Ok(response);
    }

    [HttpPut("{bookId:int}")]
    public async Task<IActionResult> UpdateBookAsync([Range(1, int.MaxValue)] int bookId, [FromBody] UpdateBook request)
    {
        var bookToUpdate = _mapper.Map<BookDto>(request);

        var updatedBook = await _bookOrchestrator.UpdateBookAsync(bookId, bookToUpdate);

        var response = _mapper.Map<GetBook>(updatedBook);

        return Ok(response);
    }

    [HttpGet("paged")]
    public async Task<IActionResult> GetBooksPagedAsync(
    [FromQuery] int pageNumber = 1,
    [FromQuery] int pageSize = 10)
    {
        var result = await _bookOrchestrator.GetBooksPagedAsync(pageNumber, pageSize);

        var mappedItems = _mapper.Map<IEnumerable<GetBook>>(result.Items);

        var response = new
        {
            Items = mappedItems,
            TotalCount = result.TotalCount,
            PageNumber = pageNumber,
            PageSize = pageSize,
            TotalPages = (int)Math.Ceiling((double)result.TotalCount / pageSize)
        };

        return Ok(response);
    }
}
