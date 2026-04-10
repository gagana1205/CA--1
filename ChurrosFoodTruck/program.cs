using System;
using System.Collections.Generic;
using ChurrosFoodTruck;

class Program
{
    static void Main()
    {
        Queue<int> queue = new Queue<int>();

        List<Churros> menu = new List<Churros>()
        {
            new Churros("Plain", 6),
            new Churros("Cinnamon", 6),
            new Churros("Chocolate", 8),
            new Churros("Nutella", 8)
        };

        int orderNo = 1;

        while (true)
        {
            Console.WriteLine("\n1. Place Order");
            Console.WriteLine("2. Deliver Order");
            Console.WriteLine("0. Exit");

            int option = int.Parse(Console.ReadLine());

            if (option == 0) break;

            if (option == 1)
            {
                for (int i = 0; i < menu.Count; i++)
                    Console.WriteLine($"{i + 1}. {menu[i].Name} €{menu[i].Price}");

                int choice = int.Parse(Console.ReadLine());
                int qty = int.Parse(Console.ReadLine());

                Order o = new Order(orderNo, menu[choice - 1].Name, qty, menu[choice - 1].Price);

                queue.Enqueue(orderNo);

                Console.WriteLine("Total: " + o.PayBill());

                orderNo++;
            }

            if (option == 2)
            {
                if (queue.Count > 0)
                    Console.WriteLine("Delivered Order " + queue.Dequeue());
            }
        }
    }
}