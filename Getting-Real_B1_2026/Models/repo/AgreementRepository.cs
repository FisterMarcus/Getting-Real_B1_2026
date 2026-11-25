using System;
using System.Collections.Generic;
using System.Text;

namespace Getting_Real_B1_2026.Models.repo
{
    public class AgreementRepository
    {
        private List<Agreement> Agreements;

        private Datahandler DataHandler;

        public AgreementRepository()
        {
            Agreements = new List<Agreement>();
            InitializeRepository();
        }

        private void InitializeRepository()
        {
            DataHandler = new Datahandler();
            Agreements = DataHandler.LoadAgreement();
        }

        public Agreement Add(Bicycle bicycle, double agreedPrice, DateTime agreedPickupDate)
        {
            Agreement agreement = new Agreement(agreedPrice, agreedPickupDate);
            DataHandler.SaveAgreement(bicycle, agreement);
            Agreements.Add(agreement);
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
    }
}
