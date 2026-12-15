using System;
using System.Collections.Generic;
using System.Text;

namespace Getting_Real_B1_2026.Models.repo
{
    public class BicycleRespository
    {
        private List<Bicycle> bicycles;

        private Datahandler? _dataHandler;

        public BicycleRespository()
        {
            bicycles = new List<Bicycle>();
            _dataHandler = new Datahandler();
            bicycles = _dataHandler.LoadBicycles(); // Vi fylder listen bicycles op med de cykler vi har i vores database.
        }

        public Bicycle Add(string brand, string model, Customer customer)
        {
            int bicycleID = 1;
            foreach (Bicycle existingBicycle in bicycles)
            {
                if (existingBicycle.BicycleID >= bicycleID)
                {
                    bicycleID = existingBicycle.BicycleID + 1;
                }
            }

            Bicycle bicycle = new Bicycle(bicycleID, brand, model);

            bicycles.Add(bicycle);
            _dataHandler?.SaveBicycle(bicycle, customer);

            return bicycle;
        }

        public void Remove(Bicycle bicycle)
        {
            bicycles.Remove(bicycle);
            _dataHandler?.RemoveBicycle(bicycle.BicycleID);
        }

        public List<Bicycle> GetAll()
        {
            return bicycles;
        }

        public Bicycle? Get(int bicycleID)
        {
            // Vi kigger listen bicycles igennem for at finde en bestemt cykle ud fra et bestemt bicycleID
            foreach (Bicycle b in bicycles)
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
