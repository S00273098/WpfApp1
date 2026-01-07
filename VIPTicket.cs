using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace WpfApp1
{
    public class VIPTicket : Ticket
    {
        public string AdditionalExtras { get; set; }
        public decimal AdditionalCost { get; set; }


        public decimal TotalPrice => Price + AdditionalCost;


        public override string ToString()
        {
            return $"{Name} - €{TotalPrice} ({AdditionalExtras}) ({AvailableTickets} available)";
        }
    }
}
