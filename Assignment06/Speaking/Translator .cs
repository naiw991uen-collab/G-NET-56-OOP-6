namespace Assignment06.Speaking
{
    internal class Translator : IEnglishSpeaker, IArabicSpeaker
    {
        void IEnglishSpeaker.Greet() =>  Console.WriteLine("Hello");
        void IArabicSpeaker.Greet() => Console.WriteLine("Ahlan");    
 
    }
}
