namespace Assignment06.cinema
{
    internal class IMAXTicket : Ticket
    {
        public bool Is3D { get; set; }

        public IMAXTicket(string movieName, decimal price, bool is3D) : base(movieName, price)
        {
            Is3D = is3D;
            if (Is3D)
            {
                this.Price += 30m;
            }
        }

        public override void Print()
        {
            string BookStatus = IsBooked ? "Yes" : "No";
            string Imax3DStatus = Is3D ? "Yes" : "No";
            Console.WriteLine($"[Ticket #{TicketId}] {MovieName} | IMAX | 3D: {Imax3DStatus} | Price: {Price:G29} EGP | After Tax: {PriceAfterTax:F2} EGP | Booked: {BookStatus}");
        }
    }
}
