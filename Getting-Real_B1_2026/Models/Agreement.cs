using System;
using System.Collections.Generic;
using System.Text;

namespace Getting_Real_B1_2026.Models
{
    public class Agreement
    {
        private double agreedPrice;
        public double AgreedPrice
        {
            set { agreedPrice = value; }
            get { return agreedPrice; }
        }

        private DateTime agreedPickupDate; // Indkapsling, kontroller adgang til dataen
        public DateTime AgreedPickupDate
        {
            set { agreedPickupDate = value; }
            get { return agreedPickupDate; }
        }

        public Agreement(double agreedprice, DateTime agreedPickupDate)
        {
            AgreedPrice = agreedprice;
            AgreedPickupDate = agreedPickupDate;
        }

        public override string ToString()
        {
            return $"Agreement: {AgreedPrice};{AgreedPickupDate}";
        }
    }
}
