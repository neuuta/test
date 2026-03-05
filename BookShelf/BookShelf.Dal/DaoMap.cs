using AutoMapper;
using BookShelf.Dal.Book;
using BookShelf.Model.Book;


namespace BookShelf.Dal;

public class DaoMap : Profile
{
    public DaoMap()
    {
        CreateMap<BookDto, BookDao>().ReverseMap();
    }
}
