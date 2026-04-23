using FawryQuantumInternshipChallenge.EngineClasses;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace FawryQuantumInternshipChallenge
{
    internal class CarFactory
    {
        public Car CreateCar(EngineType engineType)
        {
            IEngine engine;

            switch (engineType) 
            {
                case EngineType.Gas:
                    engine = new GasEngine();
                    break;

                case EngineType.Electric:
                    engine = new ElectricEngine();
                    break;

                case EngineType.Hybrid:
                    engine = new HybridEngine();
                    break;

                default:
                    throw new Exception("Invalid engine");
            }
             
            return new Car(engine);
        }
    }
}
