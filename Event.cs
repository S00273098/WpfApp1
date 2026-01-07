using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace WpfApp1
{
    public enum EventType
    {
        Music,
        Comedy,
        Theatre
    }


    public class Event : IComparable<Event>
    {
        public string Name { get; set; }
        public DateTime EventDate { get; set; }
        public List<Ticket> Tickets { get; set; }
        public EventType TypeOfEvent { get; set; }


        public int CompareTo(Event other)
        {
            return EventDate.CompareTo(other.EventDate);
        }


        public override string ToString()
        {
            return $"{Name} ({EventDate:dd/MM/yyyy})";
        }
    }
}
