using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Delegates_Events.num1
{
    public class Methods
    {
        public static void CurrentTime()
        {
            Console.WriteLine("Текущее время: " + DateTime.Now.ToLongTimeString());
        }

        public static void CurrentDate()
        {
            Console.WriteLine("Текущая дата: " + DateTime.Now.ToShortDateString());
        }

        public static void CurrentWeekday()
        {
            Console.WriteLine("Текущая дата: " + DateTime.Now.DayOfWeek);
        }

        public static double Triangle_S(double a, double h)
        {
            return a * h * 0.5;
        }

        public static double Rectangle_S(double a, double b)
        {
            return a * b;
        }

        public static bool IsPositive(double x)
        {
            return x > 0;
        }
    }
}
