using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace GuestBookMiniProject
{
    internal class DisplayData
    {

        //Greet User
        public static void DisplayTitleCard()
        {
            Console.WriteLine("|===================================|");
            Console.WriteLine("|======Guest Book Mini Project======|");
            Console.WriteLine("|=======Built by Jason Bright=======|");
            Console.WriteLine("|===================================|");
        }

        public static void DisplayUserGreeting()
        {
            Console.WriteLine();
            Console.WriteLine();
            Console.WriteLine("Hello User, welcome to my application!");
        }

        //print the party names
        public static void DisplayGuests(List<string> guests)
        {
            foreach (string guest in guests)
            {
                Console.WriteLine(guest);
            }
        }    

        public static void DisplayGuestCount(int totalGuests)
        {
            Console.WriteLine("Thank you for everyone who attended.");
            Console.WriteLine($"The total guest count for this evening was {totalGuests}.");
        }

    }
}
