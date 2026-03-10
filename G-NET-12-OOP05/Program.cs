using System;
using System.IO;
using System.Runtime.Intrinsics.X86;
using static System.Net.Mime.MediaTypeNames;

namespace G_NET_12_OOP05
{
    internal class Program
    {
        static void Main(string[] args)
        {
            #region Part 01 : Theoretical Questions

            #region q1

            //What is an interface in C#?

            //An interface in C# defines a contract that a class must follow.
            //It specifies what a class can do, not how it does it.
            //Any class that implements the interface must provide the implementation for all its members.

            //Why do we use interfaces instead of depending on concrete classes directly?

            //We use interfaces instead of depending on concrete classes to avoid tight coupling
            //and to make the code depend on abstraction rather than a specific implementation.

            //Benefits of using interfaces:

            //1-Loose coupling between classes.
            //2-Flexibility and easy extension by allowing multiple implementations.
            //3-Easier testing, especially when using mock implementations in unit tests.

            #endregion

            #region q2

            //a) What is the problem with this design? How does the class handle it currently?

            //The problem is that both IEnglishSpeaker and IArabicSpeaker have a method called Greet().
            //This creates a method name conflict.

            //Currently, the class Translator implements one method only:

            //public void Greet()
            //        {
            //            Console.WriteLine("Hello / Ahlan");
            //        }

            //b) How would you fix this? What is this technique called?

            //We fix this by using Explicit Interface Implementation so each interface has its own implementation.

            //Example:

            //class Translator : IEnglishSpeaker, IArabicSpeaker
            //    {
            //        void IEnglishSpeaker.Greet()
            //        {
            //            Console.WriteLine("Hello");
            //        }

            //        void IArabicSpeaker.Greet()
            //        {
            //            Console.WriteLine("Ahlan");
            //        }
            //     }

            //This technique is called Explicit Interface Implementation.

            //c) Can you call translator.Greet() directly? Why or why not? How do you call each version?

            //No, you cannot call translator.Greet() directly because the methods are implemented explicitly for the interfaces, not for the class itself.

            //You must call them through the interface reference.

            //Example:

            //Translator translator = new Translator();

            //((IEnglishSpeaker) translator).Greet(); // prints Hello
            //((IArabicSpeaker) translator).Greet();  // prints Ahlan

            //So each interface version of Greet() is called using casting to the interface type.

            #endregion

            #region q3

            //the difference between a shallow copy and a deep copy.

            //1) Shallow Copy

            //A shallow copy creates a new object, but it copies the references of reference - type fields instead of creating new objects.

            //This means both objects share the same referenced objects in memory.

            //2) Deep Copy

            //A deep copy creates a completely independent copy of the object and all the objects it references.

            //This means a new object and new copies of all referenced objects are created.

            //When would you use each one?

            //Use Shallow Copy when:

            //The object contains only value types, or

            //Sharing the referenced objects does not cause problems.

            //Use Deep Copy when:

            //The object contains reference - type fields, and

            //You want a completely independent copy that does not affect the original object.

            //the risk of using a shallow copy when the object has reference - type fields:

            //The main risk is that both objects will reference the same internal objects.

            //If one object modifies the referenced object, the change will also affect the other object,
            //which may lead to unexpected behavior or bugs.

            #endregion

            #region q4

            //Output:

            //Dev - Testing
            //QA - Testing

            //Explanation:

            //The method MemberwiseClone() creates a shallow copy of the object.

            //That means:

            //-Value - type fields are copied normally.

            //-Reference - type fields copy the reference only, not the actual object.

            #endregion

            #endregion

            #region Part 02 : Practical Question(Extending the Movie Ticket Booking System)

            //Cinema cinema = new Cinema();
            //cinema.Open();

            //// b️⃣ Create tickets
            //StandardTicket t1 = new StandardTicket("Inception", 80, "A5");
            //VIPTicket t2 = new VIPTicket("Avengers", 200, true, 50);
            //IMAXTicket t3 = new IMAXTicket("Dune", 130, true);

            //// Book tickets
            //t1.Book();
            //t2.Book();
            //t3.Book();

            //cinema.AddTicket(t1);
            //cinema.AddTicket(t2);
            //cinema.AddTicket(t3);

            //// c️⃣ Print all tickets
            //cinema.PrintTickets();

            //// d️⃣ Clone VIP ticket
            //Console.WriteLine("--- Clone Test ---");

            //VIPTicket clone = (VIPTicket)t2.Clone();
            //clone.MovieName = "Interstellar";

            //Console.Write("Original : ");
            //t2.Print();

            //Console.Write("Clone    : ");
            //clone.Print();

            //Console.WriteLine();

            //// e️⃣ Cancel ticket
            //Console.WriteLine("--- After Cancellation ---");

            //t1.Cancel();
            //t1.Print();

            //Console.WriteLine();

            //// f️⃣ Use helper method
            //Console.WriteLine("--- BookingHelper.PrintAll ---");

            //IPrintable[] arr = { t1, t2, t3 };
            //BookingHelper.PrintAll(arr);

            //// g️⃣ Close cinema
            //cinema.Close();

            #endregion
        }
    }
}
