using Getting_Real_B1_2026;
using Getting_Real_B1_2026.Models;
using Getting_Real_B1_2026.Models.repo;
namespace UnitTest
{
    [TestClass]
    [DoNotParallelize]
    public class TestDataHandler
    {
        private Datahandler? _datahandler;
        private AgreementRepository? _agreementRepository;
        private BicycleRespository? _bicycleRepository;
        private CustomerRepository? _customerRepository;
        private RepairRepository? _repairRepository;

        public Controller? Controller { get; set; }

        [TestInitialize]

        public void Initialize()
        {
            //ARRANGE
            _agreementRepository = new AgreementRepository();
            _bicycleRepository = new BicycleRespository();
            _customerRepository = new CustomerRepository();
            _repairRepository = new RepairRepository();
            _datahandler = new Datahandler();

            Controller = new Controller(_agreementRepository, _bicycleRepository, _customerRepository, _repairRepository);
        }
        [TestCleanup]
        public void Cleanup()
        {
            //Ryder op efter hver test
            if (_datahandler != null && File.Exists(_datahandler.FileName))
            {
                File.Delete(_datahandler.FileName);
            }
        }

        [TestMethod]
        public void TestSaveBicycle_SavesToRepoAndCustomerInCsv()
        {
            //ARRANGE
            Customer customer = new Customer(1, "Tobias Jensen", "22113344", "maja @example.dk");

            //ACT
            if(_datahandler is not null && Controller is not null)
            {
                _datahandler.SaveCustomer(customer);
                Bicycle createdBicycle = Controller.RegisterBicycle("Kildemoes", "RTX 2090", customer);
                Bicycle? savedInRepoBicycle = Controller.BicycleRespository.Get(createdBicycle.BicycleID);
                List<Customer> loadedCustomers = _datahandler.LoadCustomers();
                List<Bicycle> loadBicycles = _datahandler.LoadBicycles();

                //ASSERT
                // 1.Tjek at cyklen ligger i repository med rigtige værdier
                Assert.IsNotNull(savedInRepoBicycle);
                Assert.AreEqual(1, savedInRepoBicycle.BicycleID);
                Assert.AreEqual("Kildemoes", savedInRepoBicycle.Brand);
                Assert.AreEqual("RTX 2090", savedInRepoBicycle.Model);

                //2.Tjek at ejerskabet er gemt rigtig i CSV-filen (mål med Use Case 2)
                Assert.AreEqual(1, loadedCustomers?.Count);
                Assert.AreEqual(1, loadedCustomers?[0].Bicycles.Count);
                Assert.AreEqual("Kildemoes", loadedCustomers?[0].Bicycles[0].Brand);
                Assert.AreEqual("RTX 2090", loadedCustomers?[0].Bicycles[0].Model);
                Assert.AreEqual(1, loadedCustomers?.Count);
            }

        }

        [TestMethod]
        public void TestSaveRepairAndAgreementInCSV()
        {
            //ARRANGE
            Customer customer = new Customer(1, "Tobias Jensen", "22113344", "maja @example.dk");
            if (_datahandler is not null && Controller is not null)
            {
                //ACT
                _datahandler.SaveCustomer(customer);
                Bicycle bicycle = Controller.RegisterBicycle("Kildemoes", "RTX 2090", customer);

                Repair repair = new Repair("Ny bremse.");
                Agreement agreement = new Agreement(100, new DateTime());

                Controller.RegisterRepair(repair, bicycle!);
                Controller.RegisterAgreement(agreement, bicycle!);

                Repair? savedInCsvRepair = _datahandler.GetRepairByBicycle(bicycle!);
                Agreement? savedInCsvAgreement = _datahandler.GetAgreementByBicycle(bicycle!);

                //ASSERT
                Assert.AreEqual(repair.ToString(), savedInCsvRepair?.ToString());
                Assert.AreEqual(agreement.ToString(), savedInCsvAgreement?.ToString());
            }

        }
    }
}
