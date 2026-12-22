using System;
namespace Lesson_1
{
    class Program
    {
        public static void Main()
        {

            Order order = new Order();
            order.Customer = "Ali";
            order.CountBread = 4;
            order.CountMilk = 2;
            order.PriceBread = 3.50m;
            order.PriceMilk = 12.00m;
            order.Discount = 10.00m;
            order.Cash = 50.00m;
            


            if (order.Cash >= order.Total)
            {
                Console.WriteLine($"Customer: {order.Customer} \nBread: {order.PriceBread:F2} \nMilk: {order.PriceMilk} " +
                                  $"\nDiscount: {order.DiscountAmount :F2} \nTo Pay: {order.ToPay :F2} \nChange: {order.Cash-order.ToPay:f2}, \nEnogh: True");
            }
            else
            {
                Console.WriteLine("You do not have sufficient funds.");
            }

        }
    }
}