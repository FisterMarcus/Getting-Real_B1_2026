using System;
using System.Collections.Generic;
using System.Text;

namespace Getting_Real_B1_2026
{
    public class Bicycle
    {
        public int BicycleID;
        public string Brand;
        public string Model;
        public int SerialNumber;

        public Bicycle(int bicycleID, string brand, string model, int serialNumber)
        {
            BicycleID = bicycleID;
            Brand = brand;
            Model = model;
            SerialNumber = serialNumber;
        }
        public Bicycle(int bicycleID, string brand, string model) 
            : this(bicycleID, brand, model, 0)
        {
            
        }
        public Bicycle(int bicycleID, string brand) 
            : this(bicycleID, brand, "", 0)
        {
            
        }
        public Bicycle(int bicycleID) 
            : this(bicycleID, "", "", 0)
        {
            
        }
        public Bicycle() 
            : this(0, "", "", 0)// Tjekke hvorm mange cykler der allerede er og tilføje en til id der hvor der står 0.
        {
            
        }
    }
}
