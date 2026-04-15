public class Discount
{
    public int Id { get; set; }
    public string Code { get; set; }
    public decimal Percentage { get; set; }
    public DateTime ExpiryDate { get; set; }
}