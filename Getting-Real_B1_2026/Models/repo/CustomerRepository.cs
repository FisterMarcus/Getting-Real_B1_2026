using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Text;

namespace Getting_Real_B1_2026.Models.repo
{
    public class CustomerRepository
    {
        private List<Customer> customers;

        public  CustomerRepository()
        {
            customers = new List<Customer>();
            Datahandler dataHandler = new Datahandler();
            customers = dataHandler.LoadCustomers(); // Vi sætter listen customers til en list over alle de customers vi har i vors database
        }

        // Add & remove kunne bruges hvis vi lavet at man kan opret en ny kunde.
        /*public Customer Add(int customerID, string name, string phoneNumber, string email)
        {
            Customer customer = new Customer(customerID, name, phoneNumber, email);
            Customers.Add(customer);
            return customer;
        }

        public void Remove(Customer customer)
        {
            Customers.Remove(customer);
        }*/


        public List<Customer> GetAll()
        {
            return customers;
        }

        // Igen vi har ikke lavet noget med opret, så vi har ikke haft behøv for at tjekke igennem et bestemt ID
        /*public Customer? Get(int customerID)
        {
            foreach (Customer c in Customers)
            {
                if (c.CustomerID == customerID)
                {
                    return c;
                }

            }
            return null;
        }*/
    }
}
