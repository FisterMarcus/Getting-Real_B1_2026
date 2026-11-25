using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Text;

namespace Getting_Real_B1_2026.Models.repo
{
    public class RepairRepository
    {
        //Vi bruger slet ikke vores lister i alle vores repos, vi kunne måske få brugt customer og bicycle, men ser ikke en mening
        //med lister i repair, og agreement
        private List<Repair> Repairs;

        private Datahandler DataHandler;

        public RepairRepository()
        {
            Repairs = new List<Repair>();
            InitializeRepository();
        }

        private void InitializeRepository()
        {
            DataHandler = new Datahandler();
            //Der skal laves en load repairs metode inde i persistence-klassen
        }

        public Repair Add(string workDescripton, Bicycle bicycle)
        {
            Repair repair = new Repair(workDescripton);
            DataHandler.SaveRepair(repair, bicycle);
            Repairs.Add(repair);
            //DataHandler.SaveRepair(repair, bicycle); 
            // Vi skal lave en saveRepair, hvor den kan gemme repair på selve bicycle
            return repair;
        }
        public void Remove(Repair repair)
        {
            Repairs.Remove(repair);
        }
        public List<Repair> GetAll()
        {
            return Repairs;
        }


    }
}
