namespace Assignment06.cinema
{
    internal class VIPTicket : Ticket , ICloneable
    {
        public bool LoungeAccess { get; set; }
        public decimal ServiceFee { get; set; } = 50m;

        public VIPTicket(string movieName, decimal price, bool loungeAccess) : base(movieName, price)
        {
            LoungeAccess = loungeAccess;
        }

        public object Clone()
        {
            VIPTicket vIPTicket = new VIPTicket(this.MovieName, this.Price, this.LoungeAccess);
            vIPTicket.ServiceFee = this.ServiceFee;
            return vIPTicket;
        }

        public override void Print()
        {
            string longStatus = LoungeAccess ? "Yes" : "No";
            string BookStatus = IsBooked ? "Yes" : "No";
            Console.WriteLine($"[Ticket #{TicketId}] {MovieName} | VIP | Lounge: {longStatus} | Fee: {ServiceFee} | Price: {Price} | After Tax: {PriceAfterTax} | Booked: {BookStatus}");
        }
    }
}
