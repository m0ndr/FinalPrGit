using System;
using System.Collections.Generic;
using System.Text;

namespace AuroraStation
{
    public class Navigation
    {
        public static double GetDistance()
        {
            double x = 30;
            double y = 40;
            double distance = Math.Sqrt(x * x + y * y);
            return distance;
        }
        public static void ShowInfo()
        {
            double x = 30;
            double y = 40;

            Console.WriteLine("Система навигации");
            Console.WriteLine($"Координаты X: {x}, Координаты Y: {y}");
            Console.WriteLine("Расстояние до базы: " + GetDistance());

        }
        
    }
}