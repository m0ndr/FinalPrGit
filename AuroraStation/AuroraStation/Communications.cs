using System;
using System.Collections.Generic;
using System.Text;

namespace AuroraStation
{
    internal class Communications
    {
        public static string FormatSignal()
        {
            return "Сигнал от станции Аврора";
        }
        public static bool CheckConnection()
        {
            int signalLevel = 90;
            if (signalLevel >= 50)
            {
                return true;
            }
            else
            {
                return false;
            }
        }
        public static void ShowInfo()
        {
            Console.WriteLine("Система связи:");
            Console.WriteLine(FormatSignal());
            if (CheckConnection() == true)
            {
                Console.WriteLine("Связь стабильна");
            }
            else
            {
                Console.WriteLine("Связь нестабильная");
            }
        }
    }
}
