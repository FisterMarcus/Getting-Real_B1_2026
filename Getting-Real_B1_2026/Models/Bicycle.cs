using System;
using System.Collections.Generic;
using System.Text;

namespace Getting_Real_B1_2026.Models
{
    public class Bicycle
    {
        // Fælles ID-tæller for alle Bicycle-objekter.
        private static int nextID = 1;
        public int BicycleID { get; set; }
        public string Brand { get; set; }
        public string Model { get; set; }

        public Bicycle(int bicycleID, string brand, string model)
        {
            BicycleID = bicycleID;
            Brand = brand;
            Model = model;

            // Sikrer, at næste ID er højere end allerede
            // eksisterende ID'er, som indlæses fra CSV.
            if (bicycleID >= nextID)
            {
                nextID = bicycleID + 1;
            }
        }
            
        public Bicycle(int bicycleID, string brand) 
            : this(bicycleID, brand, "")
        {
            
        }
        public Bicycle(int bicycleID) 
            : this(bicycleID, "", "")
        {
            
        }
        public Bicycle(string brand, string model)
       : this(nextID++, brand, model)
        {
        }
        public Bicycle() 
            : this(0, "", "")// Tjekke hvorm mange cykler der allerede er og tilføje en til id der hvor der står 0.
        {
            
        }

        public override string ToString()
        {
            return $"Bicycle: {BicycleID};{Brand};{Model}";
        }
    }
}
