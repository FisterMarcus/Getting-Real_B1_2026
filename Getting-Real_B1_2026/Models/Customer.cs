using System;
using System.Collections.Generic;
using System.Text;

namespace Getting_Real_B1_2026.Models
{
    public class Customer
    {
        public int CustomerID { get; set; }
        public string Name { get; set; }

        public string PhoneNumber { get; set; }
        public string Email { get; set; }
        public List<Bicycle> Bicycles { get; } = new List<Bicycle>();
        //Den her skal genover vejes, vi har den i repo?

        public Customer(int customerID, string name, string phoneNumber, string email)
        {
            CustomerID = customerID;
            Name = name;
            PhoneNumber = phoneNumber;
            Email = email;

        }

        public override string ToString()
        {
            return $"Customer: {CustomerID};{Name};{PhoneNumber};{Email}";
        }



    }
}
