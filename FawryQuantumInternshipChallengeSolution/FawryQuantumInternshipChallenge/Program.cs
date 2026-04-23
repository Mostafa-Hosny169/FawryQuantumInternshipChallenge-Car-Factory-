using FawryQuantumInternshipChallenge.EngineClasses;

namespace FawryQuantumInternshipChallenge
{
    internal class Program
    {
        static void Main(string[] args)
        {
            CarFactory factory = new CarFactory();

            Car gasCar = factory.CreateCar(EngineType.Gas);
            Car electricCar = factory.CreateCar(EngineType.Electric);
            Car hybridCar = factory.CreateCar(EngineType.Hybrid);

            Console.WriteLine("=== GAS CAR ===");
            gasCar.Start();
            gasCar.Accelerate();
            gasCar.Accelerate();
            gasCar.Accelerate();
            gasCar.Accelerate();
            gasCar.Accelerate();
            gasCar.Accelerate();
            gasCar.Accelerate();
            gasCar.Accelerate();
            gasCar.Accelerate();
            gasCar.Accelerate();
            gasCar.Accelerate();
            gasCar.Accelerate();
            gasCar.Brake();
            gasCar.Stop();

            Console.WriteLine();

            Console.WriteLine("=== ELECTRIC CAR ===");
            electricCar.Start();
            electricCar.Accelerate();
            electricCar.Accelerate();
            electricCar.ChangeEngine(new GasEngine());
            electricCar.Brake();
            electricCar.Stop();

            Console.WriteLine();

            Console.WriteLine("=== HYBRID CAR ===");
            hybridCar.Start();
            hybridCar.Accelerate();
            hybridCar.Accelerate();
            hybridCar.Accelerate();
            hybridCar.Accelerate();
            hybridCar.Accelerate();
            hybridCar.Brake();
            hybridCar.Stop();

            Console.WriteLine();

            Console.WriteLine("Done.");
        }
    }
}
