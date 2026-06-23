namespace Assignment06.cinema
{
    internal class Cinema
    {
        private Ticket[] tickets;
        private int TicketSize;
        public string CinemaName { get; set; }

        public Cinema(string cinemaName)
        {
            CinemaName = cinemaName;
            tickets = new Ticket[20];
            TicketSize = 0;
        }
        public void AddTicket(Ticket t)
        {
            if (TicketSize < 20)
            {
                tickets[TicketSize] = t;
                TicketSize++;
            }
            else
            {
                Console.WriteLine("Cinema is full! Cannot add more tickets");
            }
        }

        public void PrintAllTickets()
        {
            Console.WriteLine("========== All Tickets ==========");

            for (int i = 0; i < TicketSize; i++)
            {
                ((IPrintable)tickets[i]).Print();
            }
        }

        public void OpenCinema()
        {
            Console.WriteLine($"========== {CinemaName} Opened ==========");
            Console.WriteLine();
        }
        public void CloseCinema()
        {
            Console.WriteLine($"========== {CinemaName} Closed ==========");
        }
    }
}
