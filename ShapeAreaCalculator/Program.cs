

using System;

namespace ShapeAreaCalculator
{
    class Program
    {
        static void Main(string[] args)
        {
            Console.WriteLine("Welcome to the Shape Area Calculator! "); //Welcome statement

            Console.WriteLine("\n1. Calculate the area of a Square");
            Console.WriteLine("2. Calculate the area of a Circle");
            Console.WriteLine("3. Calculate the area of a Triangle");
            Console.WriteLine("4. Exit the program");

            Console.Write("\nSelect an option: "); //Prompt the user to select an option
            int iSelection = int.Parse(Console.ReadLine());

            switch (iSelection)
            {
                case 1: //Square
                    Console.Write("Enter the length: "); //Prompt user to enter length
                    double dLength = Convert.ToDouble(Console.ReadLine());

                    if (dLength > 0) //Validify user input before calculating area
                    {
                        Console.Write("Enter the breadth: "); //Prompt user to enter breadth
                        double dBreadth = Convert.ToDouble(Console.ReadLine());

                        if (dBreadth > 0) //Validify user input before calculating area
                        {
                            Console.Write($"The answer is:  {AreaOfSquare(dLength, dBreadth)}" + " units squared"); //Show answer
                        }
                        else
                        {
                            Console.WriteLine("Invalid Breadth"); //Notify user in case of invalid breadth
                        }
                    }
                    else
                    {
                        Console.WriteLine("Invalid length! "); //Notify user in case of invalid length
                    }
                    break;

                case 2: //Circle
                    Console.Write("Enter the radius: ");
                    double dRadius = Convert.ToDouble(Console.ReadLine());

                    if (dRadius > 0) //Validify user input before calculating area
                        Console.Write($"The answer is: {AreaOfCircle(dRadius)}" + " units squared"); //Show answer
                    else
                    {
                        Console.WriteLine("Invalid Radius"); //Notify user in case of invalid radius
                    }
                    break;

                case 3: //Triangle
                    Console.Write("Enter the height: ");
                    double dHeight = Convert.ToDouble(Console.ReadLine()); //Prompt user to enter height

                    if (dHeight > 0) //Validify user input before calculating area
                    {
                        Console.Write("Enter the base: "); //Prompt user to enter base
                        double dBase = Convert.ToDouble(Console.ReadLine());

                        if (dBase > 0) //Validify user input before calculating area
                        {
                            Console.Write($"The answer is: {AreaOfTriangle(dHeight, dBase)}" + " units squared"); //Show answer
                        }
                        else
                        {
                            Console.WriteLine("Invalid Base"); //Notify user in case of invalid base
                        }
                    }
                    else 
                    {
                        Console.WriteLine("Invalid Height"); //Notify user in case of invalid height
                    }
                    break;

                case 4: //Exit
                    break;

                default:
                    Console.WriteLine("Invalid Selection! ");
                    break;
            }
            Console.WriteLine("\n\nFarewell, Enter any key to exit!");

         Console.ReadKey();
        } //Main Method
        static double AreaOfSquare(double _dLength, double _dBreadth)
        {
            return _dLength * _dBreadth; //Calculate the area and return answer
        }
        static double AreaOfCircle(double _dRadius)
        {
            double pi = Math.PI;
            double dAnswer = Math.Pow(_dRadius, 2);
            double dCircle = pi * dAnswer;
            
            return dCircle; //Calculate the area and return answer
        }
        static double AreaOfTriangle(double _dHeight, double _dBreadth)
        {
            return _dHeight * _dBreadth / 2; //Calculate the area and return answer
        }
    }
}