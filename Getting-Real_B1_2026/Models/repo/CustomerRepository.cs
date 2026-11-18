using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Text;

namespace Getting_Real_B1_2026.Models.repo
{
    public class CustomerRepository
    {

        private List<Customer> Customers;

        public  CustomerRepository()
            {
            Customers = new List<Customer>();
            InitializeRepository();

        }


        public void InitializeRepository()
        {
            Datahandler dataHandler = new Datahandler();
            Customers = dataHandler.LoadCustomers();
        }

        public Customer Add(int customerID, string name, string phoneNumber, string email)
        {

            Customer customer = new Customer(customerID, name, phoneNumber, email);
                Customers.Add(customer);
            return customer;
        }

        public void Remove(Customer customer)
        {

            Customers.Remove(customer);

        }


        public List<Customer> GetAll()
        {
            return Customers;
        }

        public Customer? Get(int customerID)
        {
            foreach (Customer c in Customers)
            {
                if (c.CustomerID == customerID)
                {
                    return c;
                }

            }
            return null;
        }
    }
}
