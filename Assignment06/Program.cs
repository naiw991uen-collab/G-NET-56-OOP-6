using Assignment06.Speaking;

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
        }
    }
}
