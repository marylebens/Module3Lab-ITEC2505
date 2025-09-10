using System;

//Namespace holds the class files for the project
namespace TacoBurritoLab
{
    class Program
    {
        //Define the main method - this is a method that 
        //is automatically called when the program is run
        static void Main(string[] args)
        {
            //Display a welcome message to users
            Console.WriteLine("Welcome to the Taco & Burrito Decision maker!");

            //Prompt the user for their hunger level & get the value
            Console.WriteLine("How hungry are you (1-10)?");
            int hungerLevel = int.Parse(Console.ReadLine());

            //Conditional statement to test the hunger level and
            //make a suggestion
            if (hungerLevel >= 8)
            {
                Console.WriteLine("You're super hungry! Order both tacos & burritos.");
            }
            else if (hungerLevel >= 5)
            {
                Console.WriteLine("You're moderately hungry. Go for tacos!");
            }
            else
            {
                Console.WriteLine("You're not that hungry. Opt for a burrito.");
            } //end if else

            //Ternary operator - conditional statement to make a final recommendation
            string recommendation = (hungerLevel >= 5) ? "Tacos" : "Burrito";
            Console.WriteLine($"I recommend: {recommendation}");

            //Swith statement - tests a single variable and performs the code block
            //with the case that matches the variable value
            switch (hungerLevel)
            {
                case 10:
                    Console.WriteLine("You're a taco and burrito champion!");
                    break;
                case 9:
                case 8:
                    Console.WriteLine("Taco time!");
                    break;
                case 5:
                    Console.WriteLine("Burrito it is!");
                    break;
                default:
                    Console.WriteLine("Maybe just grab a snack.");
                    break;
            }//end switch
        } //end Main method
    } //end class
} //end namespace