using Assignment06.cinema;
using Assignment06.Speaking;
using System.Runtime.Intrinsics.X86;

namespace Assignment06
{
    internal class Program
    {
        static void Main(string[] args)
        {
            #region Part01 Question1

            // An interface is  contract that contains only declarations of methods, properties(without implementation).
            // It defines what a class can do, not how it does it. Any class or struct that implements the interface must provide the actual implementation 

            // We use interfaces to depend on abstractions rather than concrete implementations.
            // This separates the definition of a behavior from its actual execution,
            // making the code more flexible and easier to extend or change in the future without breaking existing code.

            // Enable polymorphism without inheritance
            // Remove tight coupling between classes
            // Enable multiple inheritance(behavior)

            #endregion

            #region Part01 Question2

            // Answer (a)
            // The Problem is a naming collision.
            // Both IEnglishSpeaker and IArabicSpeaker demand a method named Greet().
            // How the class handles it: The class currently uses Implicit Interface Implementation.

            // Answer (b)
            // The Technique is called Explicit Interface Implementation.
            // I handle it by Rerwite the code.

            // Answer (c)
            // can you call Greet() directly on a Translator object?
            // No, it cannot call translator.Greet() directly on the object. It will result in a compile-time error.

            // How do you call each version?

            //IEnglishSpeaker english = new Translator();
            //english.Greet();

            //IArabicSpeaker arabic = new Translator();
            //arabic.Greet();

            #endregion

            #region Part01 Question3

            // The Difference:-
            // Shallow Copy: Copies the object, but shares the same reference-type field with the original object.
            // Deep Copy: Creates a completely independent copy of the object and all of its internal reference-type fields.

            // When to use each:-
            // Shallow Copy → object is immutable, no nested reference state, performance is critical.
            // Deep Copy → objects must be isolated, modifications should not affect original.

            // The Risk Of Shallow Copy:-
            // The Risk is data corruption, because both the original and the copied object to the same memory
            // address for reference-type fields. If you modify a reference field in the copy,
            // it will automatically change the original object too.

            #endregion

            #region Part01 Question4

            // The Output:-
            // Dev - Testing
            // QA - Testing

            // The Explenation
            // MemberwiseClone() creates a Shallow Copy.
            // For Title (String): It is copied independently, so modifying e2.Title does not affect e1.Title.
            // For Dept (Reference Type): Both e1 and e2 share the same memory address for the Department object. Therefore, changing e2.Dept.Name automatically changes e1.Dept.Name too.



            #endregion

            #region Part02

            Cinema cinema = new Cinema("Cinema");

            cinema.OpenCinema();

            StandardTicket t1 = new StandardTicket("Inception", 80m, "A5");
            VIPTicket t2 = new VIPTicket("Avengers", 200m, true);
            IMAXTicket t3 = new IMAXTicket("Dune", 100m, true);

            t1.Book();
            t2.Book();
            t3.Book();

            cinema.AddTicket(t1);
            cinema.AddTicket(t2);
            cinema.AddTicket(t3);

            cinema.PrintAllTickets();
            Console.WriteLine();

            Console.WriteLine("========== Clone Test ==========");
            VIPTicket vIP = (VIPTicket)t2.Clone();
            vIP.MovieName = "Interstellar ";

            Console.Write("Original : ");
            t2.Print();

            Console.Write("Clone    : ");
            vIP.Print();
            Console.WriteLine();

            Console.WriteLine("========== After Cancellation ==========");
            t1.Cancel();
            t1.Print();
            Console.WriteLine();

            BookingHelper.PrintAll(new IPrintable[] { t1, t2, t3 });
            Console.WriteLine();

            cinema.CloseCinema();
            #endregion

        }
    }
}
