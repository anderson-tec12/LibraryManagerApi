using Microsoft.AspNetCore.Mvc;
using LibraryManagerApi.Repository;
using LibraryManagerApi.Models;
using LibraryManagerApi.Comunnication.Requests;

namespace LibraryManagerApi.Controllers;


[ApiController]
[Route("api/[controller]")]
public class BooksController : ControllerBase
{
    private readonly BaseRepository _baseRepository;

    public BooksController(BaseRepository baseRepository)
    {
        _baseRepository = baseRepository;
    }


    [HttpGet]
    [ProducesResponseType(typeof(List<BookModel>), StatusCodes.Status200OK)]
    public IActionResult Get()
    {
        return Ok(new { status = "OK", data = _baseRepository.books });
    }

    [HttpGet("getById")]
    [ProducesResponseType(typeof(BookModel), StatusCodes.Status200OK)]
    [ProducesResponseType(StatusCodes.Status404NotFound)]
    public IActionResult GetById([FromRoute] string id){
        var book = _baseRepository.books.FirstOrDefault(b => b.id == Guid.Parse(id));
        if (book == null)
        {
            return NotFound(new { status = "Book not found" });
        }
        return Ok(book);
    }

    [HttpPut]
    [Route("{id}")]
    [ProducesResponseType(typeof(BookModel), StatusCodes.Status200OK)]
    [ProducesResponseType(StatusCodes.Status400BadRequest)]
    [ProducesResponseType(StatusCodes.Status404NotFound)]
     public IActionResult Put(Guid id, [FromBody] RequestRegisterBookJson request)
    {
        var book = _baseRepository.books.FirstOrDefault(b => b.id == id);
        if (book == null)
        {
            return NotFound(new { status = "Book not found" });
        }
        book.title = request.title;
        book.author = request.author;
        book.genre = request.genre;
        book.price = request.price;
        book.stock = request.stock;
        book.updatedAt = DateTime.Now;
        
        return Ok(book);

    }
    
    [HttpDelete]
    [Route("{id}")]
    [ProducesResponseType(StatusCodes.Status200OK)]
    [ProducesResponseType(StatusCodes.Status404NotFound)]
     public IActionResult Delete(Guid id)
    {
        var book = _baseRepository.books.FirstOrDefault(b => b.id == id);
        if (book == null)
        {
            return NotFound(new { status = "Book not found" });
        }
        _baseRepository.books.Remove(book);
        return Ok(new { status = "OK" });
    }
    [HttpPost]
    [ProducesResponseType(typeof(RequestRegisterBookJson), StatusCodes.Status201Created)]
    [ProducesResponseType(StatusCodes.Status400BadRequest)]
     public IActionResult Post([FromBody] RequestRegisterBookJson request)

    {
        if(request == null || string.IsNullOrEmpty(request.title) || 
        string.IsNullOrEmpty(request.author) || string.IsNullOrEmpty(request.genre) 
        || request.price <= 0 || request.stock <= 0 || request.title.Length < 3 || request.author.Length < 3 || request.genre.Length < 3)
        {
            return BadRequest(new { status = "Invalid request" });
        }

        BookModel book = new BookModel() {
            id = Guid.NewGuid(), 
            title = request.title, 
            author = request.author, 
            genre = request.genre, 
            price = request.price, 
            stock = request.stock,
            createdAt = DateTime.Now,
            updatedAt = null
        };

       
       if (_baseRepository.books.Any(b => b.title == book.title) || _baseRepository.books.Any(b => b.author == book.author))
       {
        return BadRequest(new { status = "Book already exists" });
       }
       _baseRepository.books.Add(book);



        return Created(string.Empty, book);
    }

    
}