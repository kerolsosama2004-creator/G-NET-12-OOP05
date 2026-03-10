using System;
using System.Collections.Generic;
using System.Text;

namespace G_NET_12_OOP05
{
    internal class Cinema
    {
        private List<Ticket> tickets = new List<Ticket>();

        public void Open()
        {
            Console.WriteLine("=== Cinema Opened ===\n");
        }

        public void Close()
        {
            Console.WriteLine("\n=== Cinema Closed ===");
        }

        public void AddTicket(Ticket t)
        {
            tickets.Add(t);
        }

        public void PrintTickets()
        {
            Console.WriteLine("--- All Tickets ---");
            foreach (var t in tickets)
            {
                t.Print();
            }
            Console.WriteLine();
        }
    }
}
