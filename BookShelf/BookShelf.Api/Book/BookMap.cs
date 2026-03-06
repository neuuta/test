using AutoMapper;
using BookShelf.Model.Book;
using BookShelf.Api.Book.Contract;

namespace BookShelf.Api.Book;

public class BookMap : Profile
{
    public BookMap() 
    {
        CreateMap<CreateBook, BookDto>();
        CreateMap<BookDto, GetBook>();
        CreateMap<UpdateBook, BookDto>();
    }
    
}
