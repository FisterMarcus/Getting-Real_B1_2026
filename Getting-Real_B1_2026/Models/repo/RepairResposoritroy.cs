using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Text;

namespace Getting_Real_B1_2026.Models.repo
{
    public class RepairResposoritroy
    {
        private List<Repair> Repairs;

        public RepairResposoritroy()
        {
            Repairs = new List<Repair>();
            InitializeRepository();
        }

        private void InitializeRepository()
        {
            Persistence datahandler = new Persistence();
            //Der skal laves en load repairs metode inde i persistence-klassen
        }

        public Repair Add(string workDescripton)
        {
            Repair repair = new Repair(workDescripton);
            Repairs.Add(repair);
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
