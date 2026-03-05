using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace G_NET_34_OOP05.Booking_System
{
    public static class BookingHelper
    {
        public static void PrintAll(IPrintable[] items)
        {
            foreach (var item in items)
            {
                item.PrintInfo();
            }
        }
    }
}
