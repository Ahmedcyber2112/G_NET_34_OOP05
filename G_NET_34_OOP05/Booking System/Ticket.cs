using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace G_NET_34_OOP05.Booking_System
{
    public abstract class Ticket : IPrintable, IBookable, ICloneable
    {
        public int Id { get; set; }
        public string MovieName { get; set; }
        public double Price { get; set; }
        public bool IsBooked { get; private set; }

        public Ticket(int id, string movie, double price)
        {
            Id = id;
            MovieName = movie;
            Price = price;
            IsBooked = false;
        }
        public void Book()
        {
            if (IsBooked) Console.WriteLine($"Ticket #{Id} is already booked.");
            else IsBooked = true;
        }

        public void Cancel()
        {
            if (!IsBooked) Console.WriteLine($"Ticket #{Id} is not booked yet.");
            else IsBooked = false;
        }

        public abstract void PrintInfo();

        public object Clone()
        {
            var clone = (Ticket)this.MemberwiseClone();
            clone.IsBooked = false;
            return clone;
        }
    }
}

