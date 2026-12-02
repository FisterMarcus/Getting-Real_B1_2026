using System;
using System.Collections.Generic;
using System.Text;

namespace Getting_Real_B1_2026.Models.repo
{
    public class AgreementRepository
    {
        private Datahandler? _dataHandler;

        public AgreementRepository()
        {
            _dataHandler = new Datahandler();
        }

        public Agreement Add(Bicycle bicycle, Agreement agreement)
        {
            _dataHandler?.SaveAgreement(bicycle, agreement);
            return agreement;
        }

    }
}
