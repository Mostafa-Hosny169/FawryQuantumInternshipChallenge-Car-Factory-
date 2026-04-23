using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace FawryQuantumInternshipChallenge
{
    internal interface IEngine
    {
        void Increase();
        void Decrease();
        void SyncSpeedToEngine(int carSpeed);       
    }
}
