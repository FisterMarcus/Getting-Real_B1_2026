using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Text;

namespace Getting_Real_B1_2026.Models.repo
{
    public class RepairRepository
    {
        private Datahandler? _dataHandler;
        public RepairRepository()
        {
            _dataHandler = new Datahandler();
            //Der skal laves en load repairs metode inde i persistence-klassen
        }

        public void Add(Repair repair, Bicycle bicycle)
        {
            _dataHandler?.SaveRepair(repair, bicycle);
        }
    }
}

