using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace G_NET_34_OOP05.Booking_System
{
    

    public class Cinema
    {
        private List<Ticket> tickets = new List<Ticket>();

        public void Open() => Console.WriteLine("=== Cinema Opened ===\n");
        public void Close() => Console.WriteLine("\n=== Cinema Closed ===");

        public void AddTicket(Ticket t) => tickets.Add(t);

        public void PrintTickets()
        {
            foreach (var t in tickets) t.PrintInfo();
        }
    }
}
