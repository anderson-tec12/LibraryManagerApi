namespace LibraryManagerApi.Comunnication.Requests;
public class RequestRegisterBookJson
{
  public string title { get; set; }
  public string author { get; set; }
  public string genre { get; set; }
  public decimal price { get; set; }
  public int stock { get; set; }
}