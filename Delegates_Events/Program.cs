using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using Delegates_Events.num1;
using Delegates_Events.num2;

namespace Delegates_Events
{
    class Program
    {
        static void Main(string[] args)
        {

            //    1


            Action current_time = Methods.CurrentTime;
            Action current_date = Methods.CurrentDate;
            Action current_weekday = Methods.CurrentWeekday;

            Console.WriteLine();


            Func<double, double, double> triangle_s = Methods.Triangle_S;
            Func<double, double, double> rectangle_s = Methods.Rectangle_S;

            Console.WriteLine("Площадь треугольника: " + triangle_s(12, 3));
            Console.WriteLine("Площадь прямоугольника: " + rectangle_s(32, 8));
            Console.WriteLine();

            Predicate<double> is_positive = Methods.IsPositive;

            Console.WriteLine("Число 12 положительное? \t" + is_positive(12));
            Console.WriteLine("Число -3 положительное? \t" + is_positive(-3));


            //    2

            Credit_card card = new Credit_card(
                "2345 3277 9863 1298",
                "Rodion Rudakov", 
                new DateTime(2026, 04, 23),
                3333,
                5000, 
                2000);

            card.OnDeposit += Message;
            card.Spend_Money += Message;
            card.CreditUse += Message;
            card.AmountReached += Message;
            card.PinChange += Message;

            card.Deposit(3500);
            card.spendMoney(5000);
            card.ChangePin(5555);

            Console.ReadLine();
        }

        static void Message(string msg)
        {
            Console.WriteLine("Событие: " + msg);
        }
    }
}
