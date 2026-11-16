using Getting_Real_B1_2026.Models.repo;
using System;
using System.Collections.Generic;
using System.Text;

namespace Getting_Real_B1_2026.Models
{
    public class Controller
    {
        private readonly AgreementRepository agreementRepository;
        private readonly BicycleRespositroy bicycleRepository;
        private readonly CustomerRepository customerRepository;
        private readonly RepairRespositroy repairRespository;

        public Controller(
            AgreementRepository agreementRepository,
            BicycleRespositroy bicycleRespositroy,
            CustomerRepository customerRepository,
            RepairRespositroy repairRespositroy)
        {
            this.agreementRepository = agreementRepository;
            this.bicycleRepository = bicycleRepository;
            this.customerRepository = customerRepository;
            this.repairRespository = repairRespository;
        }
    }
}
