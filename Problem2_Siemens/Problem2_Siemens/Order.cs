using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Problem2_Siemens
{
    internal class Order
    {
        private int id;
        private string customerName;
        public int Id { get { return id; } set { id = value; } }
        public string CustomerName { get { return customerName; } set { customerName = value; } }

        private List<Item> items;
        public List<Item> Items { get { return items; } set { items = value; } }

        public Order(string customerName) { 
            this.customerName = customerName;
        }

        public void addItem(Item item)
        {
            if (items == null)
            {
                items = new List<Item>();
            }
            items.Add(item);
        }

        public double CalculateTotalAmount()
        {
            double totalAmount = 0;
            foreach (Item item in items)
            {
                totalAmount += item.Quantity * item.UnitPrice;
            }

            if (totalAmount > 500)
            {
                totalAmount = (totalAmount * 0.10);
            }
            return totalAmount;
        }
    }
}
