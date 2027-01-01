using System;
using System.Collections.Generic;
using System.Diagnostics;
using System.Diagnostics.Eventing.Reader;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace CsharpBasics
{
    internal class Program
    {
        static void Main(string[] args)
        {

            //if 

            int age = 21;

            if (age >= 18)
            {
                Console.WriteLine("you are eligible to vote.");
            }

            //if else

            int marks = 35;

            if (marks >= 40)
            {
                Console.WriteLine("student passed");
            }
            else
            {
                Console.WriteLine("student failed");
            }

            //else if

            int marks1 = 85;

            if(marks1 >= 80)
            {
                Console.WriteLine("Grade A+");
            }
            else if (marks1 >= 70)
            {
                Console.WriteLine("grade B");
            }
            else if(marks1 >= 60)
            {
                Console.WriteLine("grade c");
            }
            else
            {
                Console.WriteLine("fail");
            }

            //nested if else

            bool accountActive = true;
            double balace = 10000;
            double withdrawAmount = 5000;

            if (accountActive == true)
            {
                if (balace >= withdrawAmount)
                {
                    Console.WriteLine("withdrawal successful");
                }
                else
                {
                    Console.WriteLine("insufficient balace");
                }               

            }
            else
            {
                Console.WriteLine("your account is inactive");
            }



            //AND(&&)

            int Age = 22;
            int experience = 2;

            if(Age>=18 && experience >= 1)
            {
                Console.WriteLine("eligible for job");
            }
            else
            {
                Console.WriteLine("not eligible");
            }


            //OR(||)
            bool emailLogin = false;
            bool mobileLogin = true;

            if (emailLogin || mobileLogin)
            {
                Console.WriteLine("Login Successful");
            }
            else
            {
                Console.WriteLine("Login Failed");
            }

            //
           // NOT(!)

            bool isLoggedIn = false;

            if (!isLoggedIn)
            {
                Console.WriteLine("Please Login First");
            }

            //Ternary Operator(?:)
            int age1 = 20;

            string result = age1 >= 18 ? "Adult" : "Minor";

            Console.WriteLine(result);

            // SWITCH Statement

            int choice = 2;

            switch (choice)
            {
                case 1:
                    Console.WriteLine("Check Balance");
                    break;

                case 2:
                    Console.WriteLine("Withdraw Money");
                    break;

                case 3:
                    Console.WriteLine("Deposit Money");
                    break;

                case 4:
                    Console.WriteLine("Exit");
                    break;

                default:
                    Console.WriteLine("Invalid Choice");
                    break;
            }




        }
    }
}
