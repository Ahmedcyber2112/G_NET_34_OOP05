using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace G_NET_34_OOP05.Booking_System
{
    public class VIPTicket : Ticket
    {
        public bool HasLoungeAccess { get; set; }
        public double AdditionalFee { get; set; }

        public VIPTicket(int id, string movie, double price, bool lounge, double fee)
            : base(id, movie, price)
        {
            HasLoungeAccess = lounge;
            AdditionalFee = fee;
        }

        public override void PrintInfo()
        {
            Console.WriteLine($"[Ticket #{Id}] {MovieName} | VIP | Lounge: {(HasLoungeAccess ? "Yes" : "No")} | Fee: {AdditionalFee} | Price: {Price} | Booked: {(IsBooked ? "Yes" : "No")}");
        }
    
    }
}
