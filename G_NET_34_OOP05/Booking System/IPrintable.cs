using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace G_NET_34_OOP05.Booking_System
{
    public interface IPrintable
    {
        void PrintInfo();
    }
    public interface IBookable
    {
        bool IsBooked { get; }
        void Book();
        void Cancel();
    }
}
