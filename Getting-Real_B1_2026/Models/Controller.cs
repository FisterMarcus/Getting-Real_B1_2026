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

        public Bicycle RegisterBicycle(string brand, string model, Customer customer)
        {
            int bicycleID = _bicycleRepository.GetAll().Count + 1;
            Bicycle tempBicycle = _bicycleRepository.Get(bicycleID);

            while (tempBicycle != null)
            {
                bicycleID++;
                tempBicycle = _bicycleRepository.Get(bicycleID);
            }

            _bicycleRepository.Add(bicycleID, brand, model, customer);

            Bicycle bicycle = new Bicycle(bicycleID, brand, model);

            return bicycle;
        }

        public void RegisterAgreement(double agreedPrice, Bicycle bicycle)
        {
            DateTime agreedPickupDate = DateTime.Now;
            agreedPickupDate.AddDays(7);

            _agreementRepository.Add(bicycle, agreedPrice, agreedPickupDate);
        }

        public void RegisterRepair(string WorkDescription, Bicycle bicycle)
        {
            _repairRepository.Add(WorkDescription, bicycle);
        }


    }
}
