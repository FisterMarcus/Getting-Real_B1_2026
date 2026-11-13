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

        public Persistence(string fileName = "database.csv")
        {
            this.fileName = fileName;
        }


        public void SaveBicycle(Bicycle bicycle)
        {
            using (StreamWriter writer = new StreamWriter(fileName))
            {
                writer.WriteLine(bicycle.ToString());
            }
        }

        public List<Bicycle> LoadBicycles()
        {
            List<Bicycle> bicycles = new List<Bicycle>();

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

    }
}
