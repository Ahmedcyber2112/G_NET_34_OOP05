using G_NET_34_OOP05.Booking_System;
using System.Buffers;
using System.IO;

namespace G_NET_34_OOP05
{
    internal class Program
    {
        static void Main(string[] args)
        {
            #region Part 01 : Theoretical Questions
            #region Q1 :
            //What is an interface in C#? 
            //An interface in C# is a contract that defines a set of methods, properties, events, or indexers that a class or struct must implement. It provides a way to achieve abstraction and multiple inheritance in C#. An interface only contains the signatures of the members, and the implementing class must provide the actual implementation for those members.

            //Why do we use interfaces instead of depending on concrete classes directly ? 
            //Mention at least three benefits of using interfaces?
            //We use interfaces instead of depending on concrete classes directly for several reasons:
            //1. Abstraction: Interfaces allow us to define a contract without specifying the implementation details. This promotes abstraction and allows for more flexible and modular code.
            //2. Loose Coupling: By depending on interfaces rather than concrete classes, we can reduce the coupling between components. This makes it easier to change or replace implementations without affecting the rest of the code.
            //3. Testability: Interfaces make it easier to write unit tests by allowing us to create mock implementations for testing purposes. This helps in isolating the code being tested and improving test coverage.
            //4. Polymorphism: Interfaces enable polymorphism, allowing different classes to implement the same interface and be treated as the same type. This promotes code reuse and flexibility in design.
            //5. Dependency Injection: Interfaces are commonly used in dependency injection frameworks to decouple the creation of objects from their usage. This allows for better maintainability and scalability of the codebase.
            //Overall, using interfaces promotes better design principles, such as separation of concerns and adherence to the SOLID principles, leading to more maintainable and extensible code.



            #endregion

            #region Q2 :
            /*
             interface IEnglishSpeaker
             {
               void Greet();
             }

             interface IArabicSpeaker
            {
              void Greet();
            }

          class Translator : IEnglishSpeaker, IArabicSpeaker
         {
          public void Greet()
          {
              Console.WriteLine("Hello / Ahlan");
           }
          }

             */
            #region a)

            //  a) What is the problem with this design? Both interfaces have a method called Greet() — how does the class handle it currently?
            //The problem with this design is that both interfaces, IEnglishSpeaker and IArabicSpeaker, have a method called Greet() with the same signature. This creates a conflict for the Translator class when it tries to implement both interfaces, as it cannot determine which Greet() method to implement.
            //Currently, the Translator class implements a single Greet() method that serves both interfaces. However, this approach does not allow for different greetings in English and Arabic, and it may lead to confusion when the Greet() method is called, as it will always return the same greeting regardless of the language context.

            #endregion

            #region b)
            //b) How would you fix this so IEnglishSpeaker.Greet() says "Hello" and IArabicSpeaker.Greet() says "Ahlan"? What is this technique called?
            //To solve this, you need to use Explicit Interface Implementation.
            /*
            class Translator : IEnglishSpeaker, IArabicSpeaker
            {

               void IEnglishSpeaker.Greet()
               {
                   Console.WriteLine("Hello");
               }

               void IArabicSpeaker.Greet()
               {
                   Console.WriteLine("Ahlan");
               }
           }

            Translator myTranslator = new Translator();


            ((IEnglishSpeaker)myTranslator).Greet(); 
            ((IArabicSpeaker)myTranslator).Greet();

             */
            #endregion

            #region c)
            //c) After applying your fix, can you call Greet() directly on a Translator object(e.g.translator.Greet()) ?
            //no. Once you use explicit implementation, the methods are no longer part of the class's "public face.

            //Why or why not?
            //When you explicitly implement an interface (e.g., void IEnglishSpeaker.Greet()), 
            // the method becomes bound specifically to the interface, not the class instance.
            //Visibility: The method is hidden from the Translator object's direct method list.
            //Resolution: The compiler doesn't know which Greet() you want to use if you just call translator.Greet(). By forcing an explicit implementation,
            //C# removes the ambiguity by making you specify the "role" the object is playing.

            //How do you call each version ?
            //IEnglishSpeaker englishPerson = new Translator();
            //englishPerson.Greet();
            //IArabicSpeaker arabicPerson = new Translator();
            //arabicPerson.Greet();

            #endregion

            #endregion

            #region Q3 :
            //Explain the difference between a shallow copy and a deep copy.
            //A shallow copy creates a new object and copies the values of the fields of the original object to the new object. However, if the original object contains reference-type fields (like objects or arrays), the shallow copy will copy the references to those fields, not the actual objects. This means that both the original and the copied object will reference the same instance of those fields, which can lead to unintended side effects if one of them modifies the shared reference.
            //On the other hand, a deep copy creates a new object and also creates new instances of any reference-type fields. This means that the original and the copied object will have their own separate instances of those fields, and changes to one will not affect the other.
            //In summary, a shallow copy copies the references of reference-type fields, while a deep copy creates new instances of those fields, ensuring that the original and copied objects are completely independent of each other.


            //When would you use each one?
            //You would use a shallow copy when you want to create a new object that shares the same reference-type fields as the original object, and you are okay with changes to those fields affecting both objects. This can be useful in scenarios where you want to save memory or when the reference-type fields are immutable.
            //You would use a deep copy when you want to create a completely independent copy of an object, including all of its reference-type fields. This is important when you want to ensure that changes to the copied object do not affect the original object, and vice versa. Deep copying is often used in scenarios where the objects being copied are complex and contain mutable reference-type fields.

            //What is the risk of using a shallow copy when the object has reference - type fields ?
            //The risk of using a shallow copy when the object has reference-type fields is that both the original and the copied object will reference the same instance of those fields. This means that if one of the objects modifies the shared reference-type field, it will affect both objects, leading to unintended side effects and potential bugs in the code. For example, if you have a shallow copy of an object that contains a list, and you modify the list in one object, it will also modify the list in the other object since they both reference the same list instance. This can lead to data corruption and unpredictable behavior in your application.
            //In contrast, a deep copy would create a new instance of the list for the copied object, ensuring that changes to the list in one object do not affect the other object. Therefore, when working with objects that contain reference-type fields, it is important to consider whether a shallow copy is appropriate or if a deep copy is necessary to avoid unintended consequences.
            //In summary, the risk of using a shallow copy with reference-type fields is that it can lead to shared state between the original and copied objects, which can cause bugs and unintended side effects if one of the objects modifies the shared reference-type field. It is important to carefully consider the use of shallow copying in such cases and opt for deep copying when independence between the original and copied objects is required.
            //In conclusion, understanding the difference between shallow and deep copying is crucial when working with objects in C#. Shallow copying can be efficient in terms of memory usage, but it comes with the risk of shared state when reference-type fields are involved. Deep copying, while more resource-intensive, provides a safer option for creating independent copies of objects. When designing your classes and considering copying mechanisms, it's important to evaluate the specific use case and choose the appropriate copying strategy to ensure the integrity and reliability of your application.
            //In practice, you may also want to implement the ICloneable interface in your classes to provide a standardized way of creating copies of objects, whether shallow or deep. This allows you to define the cloning behavior explicitly and provides a clear contract for how objects should be copied in your application. Additionally, when implementing deep copying, you may need to ensure that all nested reference-type fields are also properly copied to maintain the integrity of the copied object. Overall, careful consideration of copying strategies is essential for maintaining the robustness and correctness of your code when dealing with complex objects in C#.

            #endregion

            #region Q4 :
            //Look at the following code and determine the output.Explain why.
            /*
             class Department { public string Name; }
            class Employee
            {
                public string Title;
                public Department Dept;
                  public Employee ShallowCopy() => (Employee)this.MemberwiseClone();
              }

              var e1 = new Employee { Title = "Dev", Dept = new Department { Name = "IT" } };
              var e2 = e1.ShallowCopy();
              e2.Title = "QA";
              e2.Dept.Name = "Testing";

              Console.WriteLine($"{e1.Title} - {e1.Dept.Name}");
              Console.WriteLine($"{e2.Title} - {e2.Dept.Name}");

             */
            //Explain why.
            //The output of the code will be:
            //Dev - Testing
            //QA - Testing
            //This is because the ShallowCopy method creates a shallow copy of the Employee object. When e2 is created as a shallow copy of e1, it copies the value of the Title field, which is a string (a reference type), and the reference to the Dept field, which is an instance of the Department class. Therefore, both e1 and e2 reference the same Department object in memory.
            //When we change e2.Title to "QA", it does not affect e1.Title because they are separate string instances. However, when we change e2.Dept.Name to "Testing", it affects e1.Dept.Name as well because both e1 and e2 reference the same Department object. As a result, the output shows that both e1 and e2 have the same department name "Testing", while their titles are different ("Dev" for e1 and "QA" for e2). This illustrates the concept of shallow copying, where reference-type fields are shared between the original and copied objects, leading to shared state and potential side effects when one of the objects modifies the shared reference-type field.


            #endregion
            #endregion


            #region Part 02 : Practical (Extending the Movie Ticket Booking System)
            Cinema myCinema = new Cinema();
            myCinema.Open();

            VIPTicket vip1 = new VIPTicket(2, "Avengers", 200, true, 50);
            vip1.Book();
            myCinema.AddTicket(vip1);

            Console.WriteLine("--- All Tickets ---");
            myCinema.PrintTickets();

            Console.WriteLine("\n--- Clone Test ---");
            VIPTicket clonedVip = (VIPTicket)vip1.Clone();
            clonedVip.Id = 4;
            clonedVip.MovieName = "Interstellar";

            Console.Write("Original : "); vip1.PrintInfo();
            Console.Write("Clone    : "); clonedVip.PrintInfo();

            Console.WriteLine("\n--- After Cancellation ---");
            vip1.Cancel();
            vip1.PrintInfo();

            Console.WriteLine("\n--- BookingHelper.PrintAll ---");
            IPrintable[] printableItems = { vip1, clonedVip };
            BookingHelper.PrintAll(printableItems);

            myCinema.Close();
            #endregion
        }
    }
}
