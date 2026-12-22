namespace Lesson_1;

public class Order
{
    
    public string Customer { get; set; }
    public decimal Cash { get; set; }
    public int CountBread { get; set; }
    public decimal PriceBread { get; set; }
    public int CountMilk{ get; set; }
    public decimal PriceMilk { get; set; }
    public decimal Discount { get; set; }

    
    public decimal BreadTotal => CountBread * PriceBread;
    public decimal MilkTotal => CountMilk * PriceMilk;
    public decimal Total => BreadTotal + MilkTotal;
    public decimal DiscountAmount => Total * Discount / 100m;
    public decimal ToPay => Total - DiscountAmount;

}