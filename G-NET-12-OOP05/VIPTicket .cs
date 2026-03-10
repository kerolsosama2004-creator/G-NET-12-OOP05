using System;
using System.Collections.Generic;
using System.Text;

namespace G_NET_12_OOP05
{
    internal class VIPTicket : Ticket
    {
        public bool LoungeAccess { get; set; }
        public double VIPFee { get; set; }

        public VIPTicket(string movie, double price, bool lounge, double fee)
            : base(movie, price)
        {
            LoungeAccess = lounge;
            VIPFee = fee;
        }

        public override void Print()
        {
            Console.WriteLine($"[Ticket #{Id}] {MovieName} | VIP | Lounge: {(LoungeAccess ? "Yes" : "No")} | Fee: {VIPFee} | Price: {Price} | After Tax: {AfterTax()} | Booked: {(IsBooked ? "Yes" : "No")}");
        }

        public override object Clone()
        {
            return new VIPTicket(MovieName, Price, LoungeAccess, VIPFee);
        }
    }
}
