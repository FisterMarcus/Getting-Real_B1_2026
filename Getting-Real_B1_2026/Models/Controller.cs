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

        public AgreementRepository AgreementRepository { get { return _agreementRepository; } }
        public BicycleRespository BicycleRespository { get { return _bicycleRepository; } }
        public CustomerRepository CustomerRepository { get { return _customerRepository; } }
        public RepairRepository RepairRepository { get { return _repairRepository; } }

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

        public Bicycle RegisterBicycle(string brand, string model, Customer customer)
        {
            return _bicycleRepository.Add(brand, model, customer);
        }

        public void RegisterAgreement(Agreement agreement, Bicycle bicycle)
        {
            _agreementRepository.Add(bicycle, agreement);
        }

        public void RegisterRepair(Repair repair, Bicycle bicycle)
        {
            _repairRepository.Add(repair, bicycle);

        }


    }
}
