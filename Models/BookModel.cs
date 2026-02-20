namespace LibraryManagerApi.Models;
public class BookModel 
{
  public Guid id { get; set; }
  public string title { get; set; }
  public string author { get; set; }
  public string genre { get; set; }
  public decimal price { get; set; }
  public int stock { get; set; }
  public DateTime createdAt { get; set; }
  public DateTime? updatedAt { get; set; }
}