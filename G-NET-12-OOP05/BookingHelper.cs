using System;
using System.Collections.Generic;
using System.Text;

namespace G_NET_12_OOP05
{
    internal class BookingHelper
    {
        public static void PrintAll(IPrintable[] items)
        {
            foreach (var item in items)
            {
                item.Print();
            }
        }
    }
}
