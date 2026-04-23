using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace FawryQuantumInternshipChallenge
{

    internal class Car
    {
        private int carSpeed;

        private IEngine engine;

        public Car(IEngine engine)
        {
             this.engine = engine;
        }

        public void Start() 
        { 
            carSpeed = 0;
            Console.WriteLine($"when Start a Car the Speed: {carSpeed}");
            engine.SyncSpeedToEngine(carSpeed);  
        }

        public void Stop()
        {
            Console.WriteLine("Now We Will Stop The Engine First Then Car");
            engine.SyncSpeedToEngine(0); 
            carSpeed = 0;
            Console.WriteLine($"when Stop a Car the Speed: {carSpeed}");
        }

        public void Accelerate()
        {
            if (carSpeed + 20 > 200) 
            {
                Console.WriteLine("Sorry The Maximum Speed of Car 200Km");
                return;
            }

            carSpeed += 20;
            Console.WriteLine($"Car Speed is Increased by 20KM and Car Speed Now: {carSpeed}");

            engine.SyncSpeedToEngine(carSpeed);
        }

        public void Brake() 
        {
            if (carSpeed - 20 < 0) 
            {
                Console.WriteLine("Sorry The Minimum Speed of Car 0KM");
                return;
            }
                

            carSpeed -= 20;
            Console.WriteLine($"Car Speed is Decreased by 20KM and Car Speed Now: {carSpeed}");

            engine.SyncSpeedToEngine(carSpeed);
        }

        public void ChangeEngine(IEngine engine) 
        {
            this.engine = engine;
            Console.WriteLine("Engine Changed Successfully");
            this.engine.SyncSpeedToEngine(carSpeed);
        }
        
    }
}
