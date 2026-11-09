using System;
using System.Collections.Generic;
using System.Text;

namespace Getting_Real_Domain_Layer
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
    }
}
