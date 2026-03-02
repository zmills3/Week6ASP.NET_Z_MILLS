using Microsoft.AspNetCore.Mvc;
using Bookstore.Models;
using System.IO;
using System.Linq;
using System.Xml.Linq;
namespace Bookstore.Controllers
{
    public class BookController : Controller
    {

       
            private Repository<Book> data { get; set; }

            
            private const string XmlRelativePath = "wwwroot/data/books.xml";


        
        public BookController(BookstoreContext ctx) => data = new Repository<Book>(ctx);

        public RedirectToActionResult Index() => RedirectToAction("List");

        public ViewResult List(BookGridData values)
        {
            // create options for querying books
            var options = new QueryOptions<Book> { 
                Includes = "Authors, Genre",
                OrderByDirection = values.SortDirection,
                PageNumber = values.PageNumber,
                PageSize = values.PageSize
            };
            if (values.IsSortByGenre) 
                options.OrderBy = b => b.GenreId;
            else if (values.IsSortByPrice) 
                options.OrderBy = b => b.Price;
            else 
                options.OrderBy = b => b.Title;

            // create view model
            var vm = new BookListViewModel { 
                Books = data.List(options),
                CurrentRoute = values,
                TotalPages = values.GetTotalPages(data.Count)
            };

            return View(vm);
        }


        [HttpPost]
        public IActionResult ExportToXml()
        {

            var options = new QueryOptions<Book>
            {
                Includes = "Authors, Genre",
                OrderBy = b => b.Title
            };

            var books = data.List(options).ToList();


            var doc = new XDocument(
                new XElement("Books",
                    books.Select(b =>
                        new XElement("Book",
                            new XElement("Id", b.BookId),
                            new XElement("Title", b.Title),
                            new XElement("Price", b.Price),
                            new XElement("Genre", b.Genre?.Name ?? ""),
                            new XElement("Authors",
                                b.Authors.Select(a =>
                                    new XElement("Author", a.FullName)
                                )
                            )
                        )
                    )
                )
            );

            
            var projectRoot = Directory.GetCurrentDirectory();
            var fullPath = Path.Combine(projectRoot, XmlRelativePath);

          
            Directory.CreateDirectory(Path.GetDirectoryName(fullPath)!);

            doc.Save(fullPath);
            return RedirectToAction("List");
        }


        public ViewResult Details(int id)
        {
            var book = data.Get(new QueryOptions<Book> {
                Where = b => b.BookId == id,
                Includes = "Authors, Genre"
            }) ?? new Book();
            return View(book);
        }

        [HttpPost]
        public RedirectToActionResult PageSize(BookGridData currentRoute)
        {
           
            currentRoute.PageNumber = 1;

            return RedirectToAction("List", currentRoute.ToDictionary());
        }

    }   

}