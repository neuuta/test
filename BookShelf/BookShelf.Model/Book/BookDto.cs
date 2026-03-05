using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace BookShelf.Model.Book;

public class BookDto
{
    public int Id { get; set; }
    public string Name { get; set; }
    public DateTime PublishedDate { get; set; }
    public int PageCount { get; set; }
}
