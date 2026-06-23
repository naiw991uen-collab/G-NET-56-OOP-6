namespace Assignment06.cinema
{
    internal class StandardTicket : Ticket
    {
        public string SeatNumber { get; set; }

        public StandardTicket(string movieName, decimal price, string seatNumber) : base(movieName, price)
        {
            SeatNumber = seatNumber;
        }

        public override void Print()
        {
            string BookStatus = IsBooked ? "Yes" : "No";
            Console.WriteLine($"[Ticket #{TicketId}] {MovieName} | Standard  | Seat: {SeatNumber} | Price: {Price:G29} EGP | After Tax: {PriceAfterTax:F2} EGP | Booked: {BookStatus}");
        }
    }
}
