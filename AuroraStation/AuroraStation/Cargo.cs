using System;
using System.Collections.Generic;
using System.Text;

namespace AuroraStation
{
	internal class Cargo
	{
		public static int[] OprKolvoCargo(out int[] cargos)
		{
			Console.WriteLine("Сколько всего груза?");
			int n = int.Parse(Console.ReadLine());

			int[] cargos = new int[n];
			int t = 1;

			for (int i = 0; i < cargos.Length; i++)
			{
				Console.WriteLine($"Введите вес груза под номером {t} (в килограммах):");

				cargos[i] = int.Parse(Console.ReadLine());
				t++;

			}
			return cargos;
		}
		public static void ViewCargos(int[] cargos)
		{

			int s = 0;
			foreach (int i in cargos)
			{
				s += i


			}
			Console.WriteLine($"Общий вес груз: {s} кг");

		}
	}
}
