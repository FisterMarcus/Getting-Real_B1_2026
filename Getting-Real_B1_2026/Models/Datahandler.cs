using System;
using System.Collections.Generic;
using System.IO;
using System.Reflection.Metadata.Ecma335;
using System.Text;
using System.Windows.Controls;
using System.Windows.Documents;
using System.Windows.Navigation;

namespace Getting_Real_B1_2026.Models
{
    public class Datahandler
    {
        private readonly string fileName;
        public string FileName
        {
            get { return fileName; }
        }

        // Vi mangler at lave en RemoveBicycle
        public Datahandler(string fileName = "database.csv")
        {
            string databaseDirectory = Path.GetFullPath(Path.Combine(AppContext.BaseDirectory, "..", "..", "..", "Database"));
            Directory.CreateDirectory(databaseDirectory);

            this.fileName = Path.Combine(databaseDirectory, fileName);

            if (!File.Exists(this.fileName))
            {
                File.Create(this.fileName).Dispose();
            }
        }

        //Ikke testet endnu
        public void SaveBicycle(Bicycle bicycle, Customer customer)
        {
            List<string> lines = new List<string>();
            bool customerFound = false;

            using (StreamReader reader = new StreamReader(fileName))
            {
                string? line;
                while ((line = reader.ReadLine()) != null)
                {
                    lines.Add(line);

                    if (!customerFound && line.StartsWith($"Customer: {customer.CustomerID};", StringComparison.Ordinal))
                    {
                        lines.Add(bicycle.ToString()); //Vi tilføjer linjen lige efter customer
                        customerFound = true;
                    }
                }
            }

            if (!customerFound)
            {
                throw new InvalidOperationException($"Customer {customer.CustomerID} was not found in the database file.");
            }

            File.WriteAllLines(fileName, lines); //Tilføjer alle linjer igen med vores linje indsat
                                                 //lige under den customer vi ville have.
        }

        //Ikke testet endnu, men tænker det virker da LoadCustomers virker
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

        //Ser ud til at virke.
        public List<Customer> LoadCustomers()
        {
            List<Customer> customers = new List<Customer>();
            Customer? currentCustomer = null;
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
                        currentCustomer = customer;
                    }
                    else if (data[0].StartsWith("Bicycle: ", StringComparison.Ordinal) && currentCustomer != null)
                    {
                        // Cykler tilhører den senest indlæste kunde i CSV-filen.
                        int.TryParse(data[0].Substring("Bicycle: ".Length), out int bicycleID);
                        currentCustomer.Bicycles.Add(new Bicycle(bicycleID, data[1], data[2]));
                    }
                }
            }
            return customers;
        }

        //Ikke testet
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
                        {                                                                // Hvis det matcher, springes linjen over,
                            removed = true;                                              // så kunden ikke bliver gemt igen.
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


        public void SaveRepair(Repair repair, Bicycle bicycle)
        {
            List<string> lines = new List<string>();
            bool bicycleFound = false;

            using (StreamReader reader = new StreamReader(fileName))
            {
                string? line;

                while ((line = reader.ReadLine()) != null)
                {
                    lines.Add(line);

                    if (!bicycleFound &&
                        line.StartsWith($"Bicycle: {bicycle.BicycleID};"))
                    {
                        lines.Add(repair.ToString());
                        bicycleFound = true;
                    }
                }
            }

            if (!bicycleFound)
            {
                throw new InvalidOperationException(
                    $"Bicycle {bicycle.BicycleID} was not found in the database.");
            }

            File.WriteAllLines(fileName, lines);
        }


        public void SaveAgreement(Bicycle bicycle, Agreement agreement)
        {

            List<string> Lines = new List<string>();
            bool bicycleFound = false;
            bool repairFound = false;
            bool correctBicycle = false;

            using (StreamReader reader = new StreamReader(fileName))
            {
                string? line;

                while ((line = reader.ReadLine()) != null)
                {

                    Lines.Add(line);

                    if (line.StartsWith("Customer: "))
                    {
                        correctBicycle = false;
                    }

                    else if (line.StartsWith("Bicycle: "))
                    {

                        correctBicycle = line.StartsWith($"Bicycle: {bicycle.BicycleID};");

                        if (correctBicycle)
                        {
                            bicycleFound = true;
                        }
                    }
                        
                    if (correctBicycle && !repairFound && line.StartsWith("Repair"))
                    {
                        Lines.Add(agreement.ToString());
                        repairFound = true;
                    }
                }
            }

            if (!bicycleFound)
            {
                throw new InvalidOperationException("Bicycle was not found in database.");
            }
            if (!repairFound)
            {
                throw new InvalidOperationException("Repair was not found in database.");
            }
            File.WriteAllLines(fileName, Lines);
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

                        Agreement agreement = new Agreement(agreedPrice, agreedPickUpTime);
                        agreements.Add(agreement);

                    }
                }
            }
            return agreements;
        }
        public Agreement? GetAgreementByBicycle(Bicycle bicycle)
        {
            bool bicycleFound = false;
            bool repairFound = false;

            Agreement agreement = null;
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

                    if (line.StartsWith("Bicycle: "))
                    {
                        string id = data[0].Replace("Bicycle: ", ""); // Opdeler linjen og fjerner "Customer: "
                                                                      // så vi kun har kundens ID tilbage.
                        if (int.TryParse(id, out int idNumber) && idNumber == bicycle.BicycleID)// Kontrollerer om ID'et matcher kunden, der skal slettes.
                        {                                                                // Hvis det matcher, springes linjen over,
                            bicycleFound = true;                                              // så kunden ikke bliver gemt igen.
                            continue;
                        }
                    }
                    if (line.StartsWith("Repair: ") && bicycleFound)
                    {
                        repairFound = true;
                        continue;
                    }
                    if (line.StartsWith("Agreement: ") && bicycleFound && repairFound)
                    {
                        string[] split = data[0].Split("Agreement: ");
                        double.TryParse(split[1], out double agreedPrice);
                        DateTime agreedPickUpTime = DateTime.Parse(data[1]);

                        agreement = new Agreement(agreedPrice, agreedPickUpTime);

                        break;
                    }

                }
            }
            return agreement;
        }


        public Repair? GetRepairByBicycle(Bicycle bicycle)
        {
            bool bicycleFound = false;

            Repair? repair = null;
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

                    if (line.StartsWith("Bicycle: "))
                    {
                        string id = data[0].Replace("Bicycle: ", ""); // Opdeler linjen og fjerner "Customer: "
                                                                      // så vi kun har kundens ID tilbage.
                        if (int.TryParse(id, out int idNumber) && idNumber == bicycle.BicycleID)// Kontrollerer om ID'et matcher kunden, der skal slettes.
                        {                                                                // Hvis det matcher, springes linjen over,
                            bicycleFound = true;                                              // så kunden ikke bliver gemt igen.
                            continue;
                        }
                    }
                    if (line.StartsWith("Repair: ") && bicycleFound)
                    {
                        string[] split = data[0].Split("Repair: ");

                        string workDescription = split[1];
                        Enum.TryParse<RepairStatus>(data[1], out RepairStatus status);

                        repair = new Repair(workDescription, status);
                        continue;
                    }

                }
            }
            return repair;
        }
    }
}


