using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace CampusBrew
{
     class CoffeeOrder
    {
        // Private fields
        private string customerName;
        private string drink;
        private int quantity;
        private bool isPaid;

        // Constructor
        public CoffeeOrder(string customerName, string drink, int quantity)
        {
            this.customerName = customerName;
            this.drink = drink;
            this.quantity = quantity;
            this.isPaid = false;
        }

        // Properties
        public string CustomerName
        {
            get { return customerName; }
            set { customerName = value; }
        }

        public string Drink
        {
            get { return drink; }
            set { drink = value; }
        }

        public int Quantity
        {
            get { return quantity; }
            set { quantity = value; }
        }

        public bool IsPaid
        {
            get { return isPaid; }
            set { isPaid = value; }
        }

        // Method that returns a readable order summary
        public string GetOrderSummary()
        {
            return "Customer: " + customerName +
                   "\nDrink: " + drink +
                   "\nQuantity: " + quantity +
                   "\nPaid: " + (isPaid ? "Yes" : "No");
        }
    }
}
