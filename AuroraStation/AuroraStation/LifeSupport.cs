using System;
using System.Collections.Generic;
using System.Text;

namespace AuroraStation
{
    internal class LifeSupport
    {
        public static int Oxygen()
        {
            Console.WriteLine("Введите уровень кислорода (в процентах): ");
            int ox = int.Parse(Console.ReadLine());
            return ox;
        }

        public static int Temperature()
        {
            Console.WriteLine("Введите уровень температуры: ");
            int tm = int.Parse(Console.ReadLine());
            return tm;
        }

        public static void Norma(int ox, int tm)
        {
            if ((ox > 24) & (ox < 26))
            {
                Console.WriteLine("Уровень воздуха в пределах нормы");
            }
            else
            {
                Console.WriteLine("Уровень воздуха вне пределах нормы");
            }

            if ((tm > 17) & (tm < 24))
            {
                Console.WriteLine("Уровень температуры в пределах нормы");
            }
            else
            {
                Console.WriteLine("Уровень температуры вне пределах нормы");
            }
        }
    }
}
