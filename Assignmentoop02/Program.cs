namespace Assignmentoop02
{
    #region Part02

    #region Answer

    #region Enum
    //public enum TicketType
    //{
    //    Standard,
    //    VIP,
    //    IMAX
    //}
    #endregion

    #region Struct
        //public struct SeatLocation
        //{
        //    public char Row;
        //    public int Number;

        //    public SeatLocation(char row, int number)
        //    {
        //        Row = row;
        //        Number = number;
        //    }

        //    public override string ToString()
        //    {
        //        return $"{Row}-{Number}";
        //    }
        //}
    #endregion

    #region Ticket Class
    //public class Ticket
    //{
    //    private string movieName;
    //    private double price;

    //    private static int ticketCounter = 0;
    //    private int ticketId;

    //    public int TicketId
    //    {
    //        get { return ticketId; }
    //    }

    //    public string MovieName
    //    {
    //        get { return movieName; }
    //        set
    //        {
    //            if (!string.IsNullOrWhiteSpace(value))
    //                movieName = value;
    //        }
    //    }

    //    public TicketType Type { get; set; }
    //    public SeatLocation Seat { get; set; }

    //    public double Price
    //    {
    //        get { return price; }
    //        set
    //        {
    //            if (value > 0)
    //                price = value;
    //        }
    //    }

    //    public double PriceAfterTax
    //    {
    //        get { return price + (price * 0.14); }
    //    }

    //    public Ticket(string movieName, TicketType type, SeatLocation seat, double price)
    //    {
    //        ticketCounter++;
    //        ticketId = ticketCounter;

    //        MovieName = movieName;
    //        Type = type;
    //        Seat = seat;
    //        Price = price;
    //    }

    //    public static int GetTotalTicketsSold()
    //    {
    //        return ticketCounter;
    //    }
    //}

    #endregion

    #region Cinema Class
    //public class Cinema
    //{
    //    private Ticket[] tickets = new Ticket[20];

    //    public Ticket this[int index]
    //    {
    //        get
    //        {
    //            if (index >= 0 && index < tickets.Length)
    //                return tickets[index];
    //            return null;
    //        }
    //        set
    //        {
    //            if (index >= 0 && index < tickets.Length)
    //                tickets[index] = value;
    //        }
    //    }

    //    public Ticket this[string movieName]
    //    {
    //        get
    //        {
    //            foreach (var t in tickets)
    //            {
    //                if (t != null && t.MovieName.Equals(movieName, StringComparison.OrdinalIgnoreCase))
    //                    return t;
    //            }
    //            return null;
    //        }
    //    }

    //    public bool AddTicket(Ticket t)
    //    {
    //        for (int i = 0; i < tickets.Length; i++)
    //        {
    //            if (tickets[i] == null)
    //            {
    //                tickets[i] = t;
    //                return true;
    //            }
    //        }
    //        return false;
    //    }
    //}
    #endregion

    #region Static Helper
    //public static class BookingHelper
    //{
    //    private static int counter = 0;

    //    public static double CalcGroupDiscount(int numberOfTickets, double pricePerTicket)
    //    {
    //        double total = numberOfTickets * pricePerTicket;
    //        if (numberOfTickets >= 5)
    //            return total * 0.9;
    //        return total;
    //    }

    //    public static string GenerateBookingReference()
    //    {
    //        counter++;
    //        return $"BK-{counter}";
    //    }
    //}
    #endregion
    #endregion
    #endregion
    internal class Program
    {

        static void Main(string[] args)
        {
            #region Part01
            #region Q01
            #region Q0A
            //a) Identify at least two problems with this design from an encapsulation perspective.
            //Answer:

            //1.The fields Owner and Balance are declared as public,
            //which means they can be modified directly from outside the class without any control or validation.

            /*---------------------------------------------------------------------------------------------------------------*/


            //2.The Withdraw method does not validate the withdrawal amount.

            /*---------------------------------------------------------------------------------------------------------------*/

            //3.There is no protection against setting the balance to invalid values (such as negative numbers) directly from outside the class.
            #endregion

            #region Q0B
            //b) Describe how you would fix this class to follow proper encapsulation principles.
            //Answer:

            //1. Make the fields private instead of public.

            /*******************************************************************************/


            //2.Use public properties to control access to the data.

            /*******************************************************************************/


            //3.Add validation logic inside methods.

            /*******************************************************************************/


            //4.Possibly make Balance read-only from outside the class
            //and modify it only through controlled methods like Deposit and Withdraw.
            #endregion

            #region Q0C
            //c) Explain why exposing fields directly (as public) is considered a bad practice in OOP.

            /*
                Exposing fields directly breaks encapsulation because it allows external code to modify internal data without validation or control.
                This can lead to invalid object states, makes maintenance harder, and reduces flexibility.
                If the internal implementation changes later, all external code that depends on those public fields may break.
             */


            #endregion
            #endregion

            #region Q02
            /*
             * What is the difference between a field and a property in C#?
             * Can a property contain logic? Give an example of a read-only property that returns a calculated value.
             */
            /***************************************************************************************************/

            // Answer:

            /*
             
             * A field is a variable declared inside a class that stores data directly.
              
             * A property provides controlled access to a field using get and set accessors. Properties can include validation or additional logic.
            

             * Yes, a property can contain logic inside its get or set methods.

             */


            //Example : 

            /*
             
            private double price;
                private double taxRate;

                public double TotalPrice
                {
                    get
                    {
                        return price + (price * taxRate);
                    }
                }

             */

            #endregion

            #region Q03
            #region Q0A
            // a) What is this[int index] called? Explain its purpose.
            //Answer:

            /*
             
             this[int index] is called an Indexer.
             
             Its purpose is to allow an object of the class to be accessed like an array using an index.
             It provides a way to define custom behavior when accessing elements using square brackets
             
             */
            #endregion

            #region Q0B
            //b) What happens if someone writes register[10] = "Ali";? How would you make the indexer safer?
            //Answer:

            /*
             
             If register[10] = "Ali"; is executed, it will cause an IndexOutOfRangeException because the array size is only 5.


         To make the indexer safer, we should add validation to check whether the index is within the valid range before accessing the array.
            For example, check that the index is greater than or equal to 0 and less than the array length.
             
             
             */
            #endregion

            #region Q0C
            // c) Can a class have more than one indexer? If yes, give an example of when that would be useful.
            //Answer:

            /*
              
             * Yes, a class can have more than one indexer, as long as they have different parameter types.
             
             * One indexer that accepts an integer index.
              
             * Another indexer that accepts a string (student name) to search and return the student .
              
             * This would be useful when we want to access data in different ways.
             

             */
            #endregion
            #endregion

            #region Q04
            #region Q0A
            //a) What does the static keyword mean on TotalOrders? How is it different from the Item field?

            //Answer:

            /*
             
             * The static keyword means that TotalOrders belongs to the class itself, not to a specific object.
                It is shared among all instances of the class.

            * Item is an instance field, meaning each object of the Order class has its own separate copy of Item.
             
                * TotalOrders is shared by all objects.
             
                * Item is unique for each object.
             
             */

            #endregion

            #region Q0B
            // b) Can a static method inside Order access the Item field directly? Why or why not?

            //Answer:

            /*
              
             * No, a static method cannot access the Item field directly.
             
             * This is because Item is an instance field, and static methods belong to the class, not to a specific object.
                 Since static methods do not have access to a specific instance, they cannot access instance members directly.
                     They can only access static members.
             
             
             */
            #endregion
            #endregion
            #endregion

            #region Part02
            //Practical (Extending the Movie Ticket Booking System)
            #region Question

            /*
                In Assignment 01, you built a basic Movie Ticket Booking System with a Ticket class, a SeatLocation struct, and a TicketType enum. Now you will improve and extend that system using encapsulation, properties, indexers, and static members.
                What you need to build :
                1. Refactor the Ticket class to use proper encapsulation:
                a. Create public properties for each field with the following validation rules:
                • MovieName : cannot be null or empty. If an invalid value is set, keep the previous value.
                • Type : use the TicketType enum from Assignment 01 (no special validation needed).
                • Seat : use the SeatLocation struct from Assignment 01 (no special validation needed).
                • Price : must be greater than 0. If an invalid value is set, keep the previous value.
                b. Add property `PriceAfterTax` that returns the price with 14% tax included (calculated, not stored).







                2. Add a static field and a static method to the Ticket class:
                a. Add a ’ticketCounter’ field that starts at 0.
                b. Add a ‘TicketId’ property. Each ticket gets a unique ID automatically when created (increment `ticketCounter` in the constructor and assign it to the ID).
                c. Add a ‘GetTotalTicketsSold()’  method that returns the current value of `ticketCounter`.


                3. Create a `Cinema` class that holds up to 20 tickets using a private array. Add the following:
                Allow User To get and set tickets by index if the index is out of range, the getter returns null and the setter does nothing.
                Allow User To Get Movie By movieName that returns the first ticket found matching the given movie name, or null if not found.
                A method `AddTicket(Ticket t)` that adds a ticket to the first available (null) slot. Returns true if added, false if the cinema is full.

                4. Create a static utility class called `BookingHelper` with the following static methods:
                a. ` double CalcGroupDiscount(int numberOfTickets, double pricePerTicket)` That returns total price with a 10% discount if the group has 5 or more tickets, otherwise returns the full total.
                b. ` string GenerateBookingReference()` That returns a unique string each time it is called (e.g., "BK-1", "BK-2", "BK-3", ...). Use a private static counter internally.

                5. In your `Main` method, build a Console Application that does the following:
                a. Ask the user to enter data for 3 tickets (movie name, ticket type, seat row, seat number, price). Create each Ticket and add it to the Cinema .
                b. Print all 3 tickets (access by index 0, 1, 2) showing: TicketId, MovieName, Type, Seat, Price, and PriceAfterTax.
                c. Ask the user for a movie name and search for it. Print the result or a "not found" message.
                d. Print the total tickets sold using the method.
                e. Generate and print 2 booking references .
                f. Calculate and print the group discount for a group of 5 tickets at 80 EGP each of them.
             
                */


            #endregion

            #region Answer
            //Cinema cinema = new Cinema();

            //Console.WriteLine("========== Ticket Booking ==========\n");

            //for (int i = 0; i < 3; i++)
            //{
            //    Console.WriteLine($"Enter data for Ticket {i + 1}:");

            //    Console.Write("Movie Name: ");
            //    string name = Console.ReadLine();

            //    Console.Write("Ticket Type (0=Standard, 1=VIP, 2=IMAX): ");
            //    TicketType type = (TicketType)int.Parse(Console.ReadLine());

            //    Console.Write("Seat Row (A-Z): ");
            //    char row = char.Parse(Console.ReadLine());

            //    Console.Write("Seat Number: ");
            //    int number = int.Parse(Console.ReadLine());

            //    Console.Write("Price: ");
            //    double price = double.Parse(Console.ReadLine());

            //    Ticket ticket = new Ticket(name, type, new SeatLocation(row, number), price);
            //    cinema.AddTicket(ticket);

            //    Console.WriteLine();
            //}

            //Console.WriteLine("========== All Tickets ==========\n");

            //for (int i = 0; i < 3; i++)
            //{
            //    var t = cinema[i];
            //    if (t != null)
            //    {
            //        Console.WriteLine($"Ticket #{t.TicketId} | {t.MovieName} | {t.Type} | Seat: {t.Seat} | Price: {t.Price} EGP | After Tax: {t.PriceAfterTax} EGP");
            //    }
            //}

            //Console.WriteLine("\n========== Search ==========");
            //Console.Write("Enter movie name to search: ");
            //string search = Console.ReadLine();

            //var found = cinema[search];
            //if (found != null)
            //    Console.WriteLine($"Found: Ticket #{found.TicketId} | {found.MovieName} | {found.Type} | Seat: {found.Seat} | Price: {found.Price} EGP");
            //else
            //    Console.WriteLine("Movie not found.");

            //Console.WriteLine("\n========== Statistics ==========");
            //Console.WriteLine("Total Tickets Sold: " + Ticket.GetTotalTicketsSold());

            //Console.WriteLine("\nBooking Reference 1: " + BookingHelper.GenerateBookingReference());
            //Console.WriteLine("Booking Reference 2: " + BookingHelper.GenerateBookingReference());

            //double groupTotal = BookingHelper.CalcGroupDiscount(5, 80);
            //Console.WriteLine($"\nGroup Discount (5 tickets x 80 EGP): {groupTotal} EGP");

            
            #endregion
            #endregion


        }
    }
}
