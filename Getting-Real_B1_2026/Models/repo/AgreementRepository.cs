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
            Persistence dataHandler = new Persistence();
            Agreements = dataHandler.LoadAgreements();
        }

        public Agreement Add(double agreedPrice, DateTime agreedPickupDate, string agreementNotes)
        {
            Agreement agreement = new Agreement(agreedPrice, agreedPickupDate, agreementNotes);
            agreement.
            return agreement;
        }




    }
}
