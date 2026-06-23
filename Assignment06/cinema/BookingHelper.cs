namespace Assignment06.cinema
{
    internal static class BookingHelper
    {
        public static void PrintAll(IPrintable[] printables)
        {
            Console.WriteLine("========== BookingHelper.PrintAll ==========");
            foreach (IPrintable printable in printables) 
            { 
                printable.Print(); 
            }
        }
    }
}
