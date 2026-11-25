using System;
using System.Collections.Generic;
using System.Text;

namespace Getting_Real_B1_2026.Models.repo
{
    public class BicycleRespository
    {
        private List<Bicycle> Bicycles;

        private Datahandler DataHandler;

        public BicycleRespository()
        {
            Bicycles = new List<Bicycle>();
            InitializeRepository();
        }

        private void InitializeRepository()
        {
            DataHandler = new Datahandler();
            Bicycles = DataHandler.LoadBicycles();           
        }

        public Bicycle Add(string brand, string model, Customer customer)
        {
            // Bruger den nye constructor, som selv genererer ID.
            Bicycle bicycle = new Bicycle(brand, model);

            Bicycles.Add(bicycle);
            DataHandler.SaveBicycle(bicycle, customer);

            return bicycle;
        }

        public void Remove(Bicycle bicycle)
        {
            Bicycles.Remove(bicycle);
            //DataHandler.RemoveBicycle(bicycle);
        }

        public List<Bicycle> GetAll()
        {
            return Bicycles;
        }

        public Bicycle? Get(int bicycleID)
        {

            foreach (Bicycle b in Bicycles)
            {
                if (b.BicycleID == bicycleID)
                {
                    return b;
                }
            }

            return null;
        }

    }
}
