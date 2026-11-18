using System;
using System.Collections.Generic;
using System.Text;

namespace Getting_Real_B1_2026.Models.repo
{
    public class AgreementRepository
    {
        private List<Agreement> Agreements;

        public AgreementRepository()
        {
            Agreements = new List<Agreement>();
            InitializeRepository();
        }

        private void InitializeRepository()
        {
            Datahandler dataHandler = new Datahandler();
            //Agreements = dataHandler.LoadAgreements();
        }

        public Agreement Add(Bicycle bicycle, double agreedPrice, DateTime agreedPickupDate)
        {
            Agreement agreement = new Agreement(agreedPrice, agreedPickupDate);
            Agreements.Add(agreement);
            //dataHandler.SaveAgreement(bicycle, agreement);
            // Den skal laves derudover, så vi kan save en agreement på en bestemt bicycle
            return agreement;
        }
        public void Remove(Agreement agreement)
        {
            Agreements.Remove(agreement);
        }
        public List<Agreement> GetAll()
        {
            return Agreements;
        }
        public Agreement? Get(int agreedPrice)
        {

            foreach (Agreement k in Agreements)
            {
                if (k.AgreedPrice == agreedPrice)
                {
                    return k;
                }
            }

            return null;

        }
    }
}
