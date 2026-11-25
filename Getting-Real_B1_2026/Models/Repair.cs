using System;
using System.Collections.Generic;
using System.Text;

namespace Getting_Real_B1_2026
{
    public class Repair
    {
        public string WorkDescription { get; set; }
        public RepairStatus Status { get; set; }

        public Repair(string workDescription, RepairStatus status)
        {
            WorkDescription = workDescription;
            Status = status;
        }

        public Repair(string workDescription)
            : this(workDescription, RepairStatus.Oprettet)
        {
        }

        public override string ToString()
        {
            return $"Repair: {WorkDescription};{Status}";
        }
    }
}
