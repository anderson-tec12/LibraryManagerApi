using LibraryManagerApi.Models;

namespace LibraryManagerApi.Repository;

public class BaseRepository
{
  public List<BookModel> books { get; set; } = new List<BookModel>{
    new BookModel{
      id = Guid.NewGuid(),
      title = "The Great Gatsby",
      author = "F. Scott Fitzgerald",
      genre = "Classic",
      price = 10.99m,
      stock = 10,
      createdAt = DateTime.Now,
      updatedAt = null
    }
  };
}