using System;
namespace Lesson_1
{
    class Program
    {
        public static void Main()
        {
            Console.Write("Enter price: ");
            decimal.TryParse(Console.ReadLine(),out decimal price);
            Console.Write("Enter count: ");
            int.TryParse(Console.ReadLine(),out int count );
            Console.Write("Enter type payment (1 Cash, 2 Card): ");
            int.TryParse(Console.ReadLine(), out int payment);
            decimal total = count * price;
            decimal discount = 0.00m;
            
            
           if (count <= 0)
           {
               Console.WriteLine("Wrong count");
               return;
           }

           if (total>500)
           {
               discount = total * 0.10m;
           }
           decimal ToPay = total - discount;


           string PaymentType = "";

           switch (payment)
           {
               case 1: 
                   PaymentType = "Cash"; 
                   break;
               case 2 :
                   PaymentType = "Card";
                   break;
               default:
                   PaymentType = "Unknown";
                   break;
           }
           
           Console.WriteLine($"Price: {price} \nCount: {count} Total: {total:f2} \nDiscount: {discount} \nTo Pay: {ToPay} \nPayment: {PaymentType}");

        }
    }
}