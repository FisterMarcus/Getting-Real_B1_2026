using Getting_Real_B1_2026.Models.repo;
using System;
using System.Collections.Generic;
using System.Text;

namespace Getting_Real_B1_2026.Models
{
    public class Controller
    {
        private readonly AgreementRepository _agreementRepository;
        private readonly BicycleRespository _bicycleRepository;
        private readonly CustomerRepository _customerRepository;
        private readonly RepairRepository _repairRepository;

        // vi har skrevet vores private fields, som _camelCase
        // Så vi ikke behøver at bruge this. foran
        public Controller(
            AgreementRepository agreementRepository,
            BicycleRespository bicycleRepository,
            CustomerRepository customerRepository,
            RepairRepository repairRepository)
        {
            _agreementRepository = agreementRepository;
            _bicycleRepository = bicycleRepository;
            _customerRepository = customerRepository;
            _repairRepository = repairRepository;
        }

        public void RegisterBicycle(int bicycleID, string brand, string model)
        {
            _bicycleRepository.Add(bicycleID, brand, model);   
            // Vi skal have gjort i repositories, at den kalder vores persistence for at gemme når vi laver add.
        }



    }
}
