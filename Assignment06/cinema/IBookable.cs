namespace Assignment06.cinema
{
    internal interface IBookable
    {
        bool IsBooked {  get; }
        void Book();
        void Cancel();
    }
}
