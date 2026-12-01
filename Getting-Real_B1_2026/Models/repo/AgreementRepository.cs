using System;
using System.Collections.Generic;
using System.Text;

namespace Getting_Real_B1_2026.Models.repo
{
    public class AgreementRepository
    {
        private Datahandler? DataHandler;

        public AgreementRepository()
        {
            InitializeRepository();
        }

        private void InitializeRepository()
        {
            DataHandler = new Datahandler();
        }

        public Agreement Add(Bicycle bicycle, Agreement agreement)
        {
            DataHandler?.SaveAgreement(bicycle, agreement);
            return agreement;
        }

    }
}
