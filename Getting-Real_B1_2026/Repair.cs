using System;
using System.Collections.Generic;
using System.Text;

namespace Getting_Real_B1_2026
{
    public class Repair
    {
        public string WorkDescription { get; set; }
        public RepairStatus Status { get; set; }
        public Datetime CreationDate { get; set; }

        public Repair(string workDescription)
        {
            WorkDescription = workDescription;
            Status = RepairStatus.Oprettet;
            CreationDate = DateTime.Now;
        }
    }
}
