using System;
using System.Collections.Generic;

namespace ChurrosFoodTruck
{
    public class Order
    {
        public string OrderDetails { get; set; }
        public int Quantity { get; set; }
        public double Bill { get; set; }
        public int OrderNo { get; set; }

        public Order(int orderNo, string orderDetails, int quantity, double bill)
        {
            OrderNo = orderNo;
            OrderDetails = orderDetails;
            Quantity = quantity;
            Bill = bill;
        }

        public double PayBill()
        {
            return Quantity * Bill;
        }
    }
}