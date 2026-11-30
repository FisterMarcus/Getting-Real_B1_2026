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
        private Datahandler? DataHandler;
        public RepairRepository()
        {
            InitializeRepository();
        }

        private void InitializeRepository()
        {
            DataHandler = new Datahandler();
            //Der skal laves en load repairs metode inde i persistence-klassen
        }

        public void Add(Repair repair, Bicycle bicycle)
        {
            DataHandler?.SaveRepair(repair, bicycle);

        }
    }
}

