using System;
using System.Collections.Generic;
using System.IO;
using System.Reflection.Metadata.Ecma335;
using System.Text;
using System.Windows.Documents;
using System.Windows.Navigation;

namespace Getting_Real_B1_2026.Models
{
    public class Datahandler
    {
        private string fileName;
        public string FileName
        {
            get { return fileName; }
        }

        // Vi mangler at lave en RemoveBicycle
        public Datahandler(string fileName = "database.csv")
        {
            this.fileName = fileName;
            if (!File.Exists(fileName))
            {
                File.Create(fileName).Dispose();                //Her opretter vi en csv.fil
                                                                //Hvis den ikke eksistere
            }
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
        public bool RemoveCustomer(int customerID)
        {
            List<string> remainingLines = new List<string>(); // Opretter en liste over de linjer, der skal beholdes.
                                                              // removed bruges til at kontrollere, om kunden bliver fundet.

            bool removed = false; // Starter som false, da kunden endnu ikke er fundet.
                                  // Ændres til true, hvis vi finder en kunde med det ønskede ID.

            using (StreamReader reader = new StreamReader(fileName))
            {
                string? line; // Åbner filen og læser én linje ad gangen,
                              // indtil der ikke er flere linjer tilbage.

                while ((line = reader.ReadLine()) != null) // While loopet kører så længe der er linjer at læse

                {
                    if (line.StartsWith("Customer: ")) // Kontrollerer om linjen indeholder en kunde.
                    {
                        string[] data = line.Split(";");
                        string id = data[0].Replace("Customer: ", ""); // Opdeler linjen og fjerner "Customer: "
                                                                       // så vi kun har kundens ID tilbage.

                        if (int.TryParse(id, out int idNumber) && idNumber == customerID)// Kontrollerer om ID'et matcher kunden, der skal slettes.
                                                                                         // Hvis det matcher, springes linjen over,
                                                                                         // så kunden ikke bliver gemt igen.
                        {
                            removed = true;
                            continue;
                        }

                    }

                    remainingLines.Add(line); // Gemmer alle andre linjer, inklusive
                                              // øvrige kunder, cykler og aftaler.
                }

            }
            if (removed)
            {
                File.WriteAllLines(fileName, remainingLines);
            }
            return removed;  // Overskriver filen med de resterende linjer,
                             // hvis kunden er blevet fundet.
                             // Returnerer om kunden blev slettet.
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

                        Agreement agreement = new Agreement(agreedPrice, agreedPickUpTime);
                        agreements.Add(agreement);

                    }
                }
            }
            return agreements;
        }
    }
}
