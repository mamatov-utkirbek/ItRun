using System;

class Program
{
    public static void Main()
    {
        Console.Write("Bведите ваше имя ");
        string ClientName = Console.ReadLine();
        decimal CashATM = 2000.00m;
        decimal Comission = 0.01m;
        Console.Write("Введите сумму, которую хотите снять: ");
        int.TryParse(Console.ReadLine()!, out int CashOutATM);
        ///int CashOutATM = 786;
        int notes100 = CashOutATM/100;
        int ostatok100 = CashOutATM % 100;
        int notes50 = ostatok100/  50;
        int ostatok50= ostatok100 % 50;
        int notes20 = ostatok50/  20;
        int ostatok20 = ostatok50 % 20;
        int notes10 =  ostatok20/ 10;
        int ostatok10 = ostatok20 % 10;
        int notes1 =  ostatok10/   1;
        int ostatok1 = ostatok10 % 1;
        int notes = notes100 + notes50 + notes20 + notes10 + notes1;
        decimal SumComission = Comission * CashOutATM;
        bool Enogh = CashATM>=(CashOutATM+SumComission);

        
        Console.WriteLine($"Client: {ClientName} \nTake: {CashOutATM}  \n100: {notes100} \n50: {notes50} \n20: {notes20} \n10: {notes10} \n1: {notes1} \nNotes: {notes} \nFee: {SumComission} \nLeft in bank: {CashATM-CashOutATM-SumComission} \nEnogh: {Enogh}");

    }
}