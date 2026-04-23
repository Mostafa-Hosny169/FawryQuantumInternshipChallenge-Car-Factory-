using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace FawryQuantumInternshipChallenge.EngineClasses
{
    internal class HybridEngine : IEngine
    {
        private IEngine gasEngine;
        private IEngine electricEngine;
        private int currentSpeed;
                                            
        public HybridEngine()
        {
            gasEngine = new GasEngine();
            electricEngine = new ElectricEngine();
        }
        public void Decrease()
        {
           currentSpeed--;
           ApplyEngineBehaviour();
        }

        public void Increase()
        {
            currentSpeed++;
            ApplyEngineBehaviour();
        }

        public void SyncSpeedToEngine(int carSpeed)
        {
            currentSpeed = carSpeed;
            ApplyEngineBehaviour();
        }

        private void ApplyEngineBehaviour() 
        {
            if (currentSpeed < 50)
                electricEngine.SyncSpeedToEngine(currentSpeed);
            else
                gasEngine.SyncSpeedToEngine(currentSpeed);
        }

    }
}
