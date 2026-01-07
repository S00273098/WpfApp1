using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows;
using System.Windows.Controls;
using System.Windows.Data;
using System.Windows.Documents;
using System.Windows.Input;
using System.Windows.Media;
using System.Windows.Media.Imaging;
using System.Windows.Navigation;
using System.Windows.Shapes;

namespace WpfApp1
{
    /// <summary>
    /// Interaction logic for MainWindow.xaml
    /// </summary>
    public partial class MainWindow : Window
    {
        private List<Event> events;
        private void LoadData()
        {
            var earlyBird = new Ticket
            {
                Name = "Early Bird",
                Price = 100m,
                AvailableTickets = 100
            };


            var platinum = new Ticket
            {
                Name = "Platinum",
                Price = 150m,
                AvailableTickets = 100
            };


            var vipHotel = new VIPTicket
            {
                Name = "Ticket and Hotel Package",
                Price = 150m,
                AdditionalCost = 100m,
                AdditionalExtras = "4* hotel",
                AvailableTickets = 100
            };


            var vipCamping = new VIPTicket
            {
                Name = "Weekend Ticket",
                Price = 200m,
                AdditionalCost = 100m,
                AdditionalExtras = "with camping",
                AvailableTickets = 100
            };


            events = new List<Event>
            {
                new Event
                {
                    Name = "Oasis Croke Park",
                    EventDate = new DateTime(2025, 6, 20),
                    TypeOfEvent = EventType.Music,
                    Tickets = new List<Ticket> { earlyBird, vipHotel }
                },
                new Event
                {
                    Name = "Electric Picnic",
                    EventDate = new DateTime(2025, 8, 20),
                    TypeOfEvent = EventType.Music,
                    Tickets = new List<Ticket> { platinum, vipCamping }
                }
            };

            events.Sort();
            EventListBox.ItemsSource = events;
        }

        private void EventListBox_SelectionChanged(object sender, SelectionChangedEventArgs e)
        {
            if (EventListBox.SelectedItem is Event selectedEvent)
            {
                TicketListBox.ItemsSource = selectedEvent.Tickets;
            }
        }

        private void BookTicket_Click(object sender, RoutedEventArgs e)
        {
            if (TicketListBox.SelectedItem is Ticket ticket && int.TryParse(QuantityBox.Text, out int qty))
            {
                if (ticket.AvailableTickets >= qty)
                {
                    ticket.AvailableTickets -= qty;
                    MessageBox.Show("Ticket booked successfully!");
                    TicketListBox.Items.Refresh();
                }
                else
                {
                    MessageBox.Show("Not enough tickets available.");
                }
            }
        }

        private void Search_Click(object sender, RoutedEventArgs e)
        {
            string search = SearchBox.Text.ToLower();
            EventListBox.ItemsSource = events
            .Where(ev => ev.Name.ToLower().Contains(search))
            .ToList();
        }

        public MainWindow()
        {
            InitializeComponent();
            LoadData();
        }
    }
}
