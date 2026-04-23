using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace FawryQuantumInternshipChallenge.EngineClasses
{
    internal class GasEngine : IEngine
    {
        private int engineSpeed;

        public void Increase()
        {
           engineSpeed++;
            Console.WriteLine($"Speed of Ingine Increased 1KM and GasEngine Speed: {engineSpeed}");
        }

        public void Decrease()
        {
            engineSpeed--;
            Console.WriteLine($"Speed of Ingine decreased 1KM and GasEngine Speed: {engineSpeed}");
        }

        public void SyncSpeedToEngine(int carSpeed)
        {
            engineSpeed = carSpeed;
            Console.Write("After Sync Speed of Car to GasEngine ");
            Console.WriteLine($"(GasEngine Speed: {engineSpeed})");
        }
    }
}
