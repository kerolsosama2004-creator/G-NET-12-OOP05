using System;
using System.Collections.Generic;
using System.Text;

namespace G_NET_12_OOP05
{
    internal abstract class Ticket : IPrintable, IBookable, ICloneable
    {
        private static int counter = 1;

        public int Id { get; private set; }
        public string MovieName { get; set; }
        public double Price { get; set; }
        public bool IsBooked { get; private set; }

        public Ticket(string movie, double price)
        {
            Id = counter++;
            MovieName = movie;
            Price = price;
        }

        public virtual bool Book()
        {
            if (IsBooked) return false;
            IsBooked = true;
            return true;
        }

        public virtual bool Cancel()
        {
            if (!IsBooked) return false;
            IsBooked = false;
            return true;
        }

        public double AfterTax()
        {
            return Price * 1.14;
        }

        public abstract void Print();

        public abstract object Clone();
    }
}
