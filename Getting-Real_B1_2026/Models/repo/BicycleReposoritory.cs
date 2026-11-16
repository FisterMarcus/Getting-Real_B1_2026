using System;
using System.Collections.Generic;
using System.Text;

namespace Getting_Real_B1_2026.Models.repo
{
    public class BicycleReposoritory
    {
        private List<Bicycle> Bicycles;

        public BicycleReposoritory()
        {
            Bicycles = new List<Bicycle>();
            InitializeRepository();
        }

        private void InitializeRepository()
        {
            Persistence dataHandler = new Persistence();
            Bicycles = dataHandler.LoadBicycles();           
        }

        public Bicycle Add(int bicycleID, string brand, string model)
        {
            Bicycle bicycle = new Bicycle(bicycleID, brand, model);
            Bicycles.Add(bicycle);
            return bicycle;
        }

        public void Remove(Bicycle bicycle)
        {
            Bicycles.Remove(bicycle);
        }

        public List<Bicycle> GetAll()
        {
            return Bicycles;
        }

        public Bicycle? Get(int bicycleID)
        {
            Bicycle bicycle;

            foreach (Bicycle b in Bicycles)
            {
                if (b.BicycleID == bicycleID)
                {
                    bicycle = b;
                }
            }

            return null;
        }

    }
}
