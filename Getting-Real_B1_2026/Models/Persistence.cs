using System;
using System.Collections.Generic;
using System.IO;
using System.Reflection.Metadata.Ecma335;
using System.Text;
using System.Windows.Documents;
using System.Windows.Navigation;

namespace Getting_Real_B1_2026.Models
{
    public class Persistence
    {
        private string fileName;
        public string FileName
        {
            get { return fileName; }
        }

        // Vi mangler at lave en RemoveBicycle
        public Persistence(string fileName = "database.csv")
        {
            this.fileName = fileName;
        }


        public void SaveBicycle(Bicycle bicycle)
        {
            using (StreamWriter writer = new StreamWriter(fileName, true))
            {
                writer.WriteLine(bicycle.ToString());
            }
        }

        public List<Bicycle> LoadBicycles()
        {
            List<Bicycle> bicycles = new List<Bicycle>();

            using (StreamReader reader = new StreamReader(fileName, true))
            {
                string line;
                while ((line = reader.ReadLine()) != null)
                {
                    if (line == string.Empty)
                    {
                        continue;
                    }

                    string[] data = line.Split(";");

                    if (data[0].Contains("Bicycle: "))
                    {
                        string[] split = data[0].Split("Bicycle: ");
                        int.TryParse(split[1], out int bicycleID);
                        string brand = data[1];
                        string model = data[2];

                        Bicycle bicycle = new Bicycle(bicycleID, brand, model);
                        bicycles.Add(bicycle);
                    }
                }
            }

            return bicycles;
        }

        public void SaveCustomer (Customer customer)
        {
            using (StreamWriter writer = new StreamWriter(fileName, true)) // true betyder, at nye data tilføjes til slutningen af filen.
                                                                           // Det sikrer, at vi kan gemme én kunde ad gangen,
                                                                           // uden at overskrive de kunder, der allerede er gemt. cykler.
            {
                writer.WriteLine(customer.ToString());
            }
        }
        public List<Customer> LoadCustomers()
        {
            List<Customer> customers = new List<Customer>();
            using (StreamReader reader = new StreamReader(fileName))
            {
                string line;
                while ((line = reader.ReadLine()) != null)
                {
                    if (line == string.Empty)
                    {
                        continue;
                    }
                    string[] data = line.Split(";");

                    if (data[0].Contains("Customer: "))
                    {
                        string[] split = data[0].Split("Customer: ");
                        int.TryParse(split[1], out int customerID);
                        string name = data[1];
                        string phoneNumber = data[2];
                        string email = data[3];

                        Customer customer = new Customer(customerID, name, phoneNumber, email);
                        customers.Add(customer);
                    }
                }
            }
            return customers;
        }
        public void SaveAgreement(Agreement agreement)
        {
            using (StreamWriter writer = new StreamWriter(fileName, true))
            {
                writer.WriteLine(agreement.ToString());
            }
        }

        public List<Agreement> LoadAgreement()
        {
            List<Agreement> agreements = new List<Agreement>();
            using (StreamReader reader = new StreamReader(fileName))
            {
                string line;
                while ((line = reader.ReadLine()) != null)
                {
                    if (line == string.Empty)
                    {
                        continue;
                    }
                    string[] data = line.Split(";");

                    if (data[0].Contains("Agreement"))
                    {
                        string[] split = data[0].Split("Agreement");
                        double.TryParse(split[1], out double agreedPrice);
                        DateTime agreedPickUpTime = DateTime.Parse(data[1]);
                        string agreementNotes = data[2];

                        Agreement agreement = new Agreement(agreedPrice, agreedPickUpTime, agreementNotes);
                        agreements.Add(agreement);

                    }
                }
            }
            return agreements;
        }
    }
}
