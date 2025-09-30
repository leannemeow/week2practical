

using System;

namespace week2practical
{
    internal class Program
    {
        static void Main(string[] args)
        {
            //void ForLoop()
            //{
            //    // This program calculates and displays the squares of numbers from 10 to 500

            //    // Loop from 10 to 500
            //    for (int number = 10; number <= 500; number++)
            //    {
            //        // Calculate the square of the current number
            //        int square = number * number;

            //        // Display the result
            //        Console.WriteLine($"The square of {number} is {square}");
            //    }

            //    // Wait for the user to press a key before closing the console window
            //    Console.WriteLine("Press any key to exit...");
            //    Console.ReadKey();
            //}


            //void BuildSwitchStatement()
            //{
            //    Console.Write("Enter a month (1-12): ");
            //    int month = Convert.ToInt32(Console.ReadLine());
            //    string monthName;

            //    // The switch statement checks the contents
            //    // of the month variable and then jumps to
            //    // the relevant "case" that corresponds to
            //    // the month number
            //    switch (month)
            //    {
            //        case 1:
            //            monthName = "January";
            //            break;
            //        case 2:
            //            monthName = "February";
            //            break;
            //        case 3:
            //            monthName = "March";
            //            break;
            //        case 4:
            //            monthName = "April";
            //            break;
            //        case 5:
            //            monthName = "May";
            //            break;
            //        case 6:
            //            monthName = "June";
            //            break;
            //        case 7:
            //            monthName = "July";
            //            break;
            //        case 8:
            //            monthName = "August";
            //            break;
            //        case 9:
            //            monthName = "September";
            //            break;
            //        case 10:
            //            monthName = "October";
            //            break;
            //        case 11:
            //            monthName = "November";
            //            break;
            //        case 12:
            //            monthName = "December";
            //            break;
            //        default:
            //            monthName = "an invalid month";
            //            break;
            //    }
            //    // Display the month name to the user
            //    Console.WriteLine($"Month {month} is {monthName} ");
            //}

            //void DebuggingExample()
            //{
            //    int number = 10;
            //    int result = number / 0;
            //    Console.WriteLine(number);
            //}

            ////ForLoop();
            ////BuildSwitchStatement();
            ////DebuggingExample();

            //do
            //{
            //    Printmenu();
            //    Console.WriteLine(GetMessage(InputOption()));
            //} while (InputOption() != 0);


        }
        
        static void Printmenu()
        {
            Console.Clear();
            Console.WriteLine("Choose your lang");
            Console.WriteLine("1. Hello in French");
            Console.WriteLine("2. Hello in Spanish");
            Console.WriteLine("3. Hello in German");
            Console.WriteLine("4. Hello in Italian ");
            Console.WriteLine("0. Exit application ");
        }

        static int InputOption()
        {
            try
            {
                int choice = Convert.ToInt32(Console.ReadLine());

                return choice;
            }
            catch (Exception ex)
            {
                Console.WriteLine("Error. {ex.Message}");
                return -1;
            }
        }

        static String GetMessage(int lang)
        {

            switch (lang)
            {
                case 1:
                    return ("Salut");                
                case 2:
                    return ("Hola");
                case 3:
                    return("Hallo");
                case 4:
                    return ("Ciao");
                case 0:
                    return ("byeeeee");
                default:
                    return ("Invalid choice. Please try again.");
            }
        }


    }
}
