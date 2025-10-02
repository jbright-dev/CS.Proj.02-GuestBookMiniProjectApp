using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace GuestBookMiniProject
{
    internal class DataCollection
    {  
        public static string GetPartyName() 
        {

            //ask user for their name
            Console.Write("What is the name for your party? ");
            Console.WriteLine();
            string partyName = Console.ReadLine();

            return partyName;
        }

        public static int GetPartySize()
        {
            bool isValidNumber;
            int partyNumber;
            do
            {

                //ask user for how many people are in the party
                Console.Write("Thank you for that information, how many people are in your party? ");
                Console.WriteLine();
                string partyNumberText = Console.ReadLine();

                //try to convert string to int
                isValidNumber = int.TryParse(partyNumberText, out partyNumber);

                //validate partyNumber
                if (isValidNumber == false)
                {
                    Console.WriteLine();
                    Console.WriteLine("You did not enter a valid number, please try again");
                    Console.WriteLine();
                }

            } while (isValidNumber == false);

            return partyNumber;
        }

        public static bool AskToContinue()
        {

            Console.Write("Are there more guests coming (yes/no): ");
            Console.WriteLine();
            string continueLooping = Console.ReadLine();

            bool output = (continueLooping.ToLower() == "yes");//read this like an if statement, if true yes if fales assign to output

            return output;
        }

        public static (List<string> guests, int total) GetAllGuests()
        {

            int totalGuests = 0;
            List<string> guests = new List<string>();

            do
            {

                //add names to guest list
                guests.Add(GetPartyName());

                //Ask user how many people are in the party
                totalGuests += GetPartySize();

            } while (AskToContinue());

            return (guests, totalGuests);
        }
    }
}
