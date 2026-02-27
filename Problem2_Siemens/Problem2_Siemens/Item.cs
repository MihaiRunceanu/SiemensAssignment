using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Problem2_Siemens
{
    internal class Item
    {
        private int id;
        public int Id { get { return id; } set { id = value; } }

        private string productName;
        public string ProductName { get { return productName; } set { productName = value; } }

        private int quantity;
        public int Quantity { get { return quantity; } set { quantity = value; } }

        private double unitPrice;
        public double UnitPrice { get { return unitPrice; } set { unitPrice = value; } }

        public Item(string productName, int quantity, double unitPrice)
        {
            this.productName = productName;
            this.quantity = quantity;
            this.unitPrice = unitPrice;
        }
    }
}
