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

        private DateTime agreedPickupDate;
        public DateTime AgreedPickupDate
        {
            set { agreedPickupDate = value; }
            get { return agreedPickupDate; }
        }

        private string agreementNotes;
        public string AgreementNotes
        {
            set { agreementNotes = value; }
            get { return agreementNotes; }
        }

        public Agreement( double agreedprice, DateTime agreedPickUpdate, string agreementNotes)
        {
            AgreedPrice = agreedprice;
            AgreedPickupDate = agreedPickupDate;
            AgreementNotes = agreementNotes;


        }

        public override string ToString()
        {
            return $"Agreement: {AgreedPrice};{AgreedPickupDate};{AgreementNotes}";
        }
    }
}
