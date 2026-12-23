namespace AuroraStation
{
    internal class Program
    {
        static void Main(string[] args)
        {
            Console.WriteLine("КОСМИЧЕСКАЯ СТАНЦИЯ: АВРОРА");
            Console.WriteLine("Система управления станцией");

            int oxy = LifeSupport.Oxygen();
			int tem = LifeSupport.Temperature();


            int[] cargo = Cargo.OprKolvoCargo();
            Console.WriteLine();
            LifeSupport.Norma(oxy,tem);
            Navigation.ShowInfo();
            Cargo.ViewCargos(cargo);
            Communications.ShowInfo();
		}
    }
}
