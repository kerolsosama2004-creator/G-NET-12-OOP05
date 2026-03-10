using System;
using System.Collections.Generic;
using System.Text;

namespace G_NET_12_OOP05
{
    public interface IBookable
    {
        bool Book();
        bool Cancel();
        bool IsBooked { get; }
    }
}
