using BookCrud.Data;
using BookCrud.Models;
using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Http.HttpResults;
using Microsoft.AspNetCore.Mvc;

namespace BookCrud.Controllers
{
    [Route("api/[controller]")]
    [ApiController]
    public class BookController : ControllerBase
    {
        private readonly AppDbContext _db;
        public BookController(AppDbContext db)
        {
            this._db = db;
        }

        //Create a book API
        [HttpPost]
        public string CreateBook(Book book)
        {
            _db.Books.Add(book);
            _db.SaveChanges();
            return "Book Created";
        }

        //Get All Books API
        [HttpGet]
        public ActionResult<List<Book>> GetAllBooks()
        {
            var books = _db.Books.ToList();
            if (books == null)
            {
                return NotFound("No Books Found!!");
            }
            return Ok(books);
        }

        //Get a Single book API
        [HttpGet("{id:int}")]
        public ActionResult<Book> GetABook(int id)
        {
            var book = _db.Books.Find(id);
            if (book == null)
            {
                return NotFound("Book Not Found!!");
            }
            return Ok(book);
        }

        //Update a book API
        [HttpPut("{id:int}")]
        public ActionResult<Book> UpdateBook(Book newBook, int id)
        {
            var book = _db.Books.Find(id);
            if (book == null)
            {
                return NotFound("Book Not Found!!");
            }
            ;
            book.Title = newBook.Title;
            book.Author = newBook.Author;
            book.Description = newBook.Description;
            book.Price = newBook.Price;
            _db.SaveChanges();
            return Ok(book);
        }

        //Delete a Book API
        [HttpDelete("{id:int}")]
        public ActionResult DeleteBook(int id)
        {
            var book = _db.Books.Find(id);
            if (book == null)
            {
                return NotFound("Book Not Found!!");
            }
            _db.Books.Remove(book);
            _db.SaveChanges();
            return NoContent();
        }
    }
}
