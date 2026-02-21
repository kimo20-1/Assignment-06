namespace Assignment_06
{
    internal class Program
    {
        #region Q1 functions 
        static double Add(double num1, double num2)
        {
            return num1 + num2;
        }
        static double Subtract(double num1, double num2)
        {
            return num1 - num2;
        }
        static double Multiply(double num1, double num2)
        {
            return num1 * num2;
        }
        static double Divide(double num1, double num2)
        {
            return num1 / num2;
        }



        #endregion

        #region Q2 functions

        static void CalculateCircle(double radius, out double area, out double circumference)
        {
            area = Math.PI * Math.Pow(radius, 2);

            circumference = 2 * Math.PI * radius;
        }
        #endregion

        #region Mini Project Functions

        static StudentGrade GetGrade(int score)
        {
            StudentGrade grade = StudentGrade.F;

            if (score >= 90)
            {
                grade = StudentGrade.A;
            }
            else if (score >= 80)
            {
                grade = StudentGrade.B;
            }
            else if (score >= 70)
            {
                grade = StudentGrade.C;
            }
            else if (score >= 60)
            {
                grade = StudentGrade.D;
            }
            else
            {
                grade = StudentGrade.F;
            }


            return grade;
        }
        static double GetAverage(int[] scores)
        {
            int totalSum = 0;
            foreach (var item in scores)
            {
                totalSum += item;
            }
            return (double)totalSum / scores.Length;
        }
        static void GetMaxMin(int[] scores, out double max, out double min)
        {
            max = scores[0];
            min = scores[0];
            foreach (var item in scores)
            {
                if (item > max)
                {
                    max = item;
                }

                if (item < min)
                {
                    min = item;
                }
            }
        }
        #endregion
        static void Main(string[] args)
        {

            #region Part 3: Functions
            #region Q1 : Basic Calculator Functions

            //double number1, number2;

            //Console.WriteLine("Please enter Two numbers for calculations");
            //number1 = Convert.ToDouble(Console.ReadLine());
            //number2 = Convert.ToDouble(Console.ReadLine());
            //do
            //{

            //    if (number2 == 0)
            //    {
            //        Console.WriteLine("Number 2 cannot be 0 ,we can't divide by zero, please enter another number");

            //        Console.WriteLine("Please reenter number 2");
            //        number2 = Convert.ToDouble(Console.ReadLine());

            //    }
            //    else
            //    {
            //        break;
            //    }

            //}
            //while (true);
            //Console.WriteLine("Please enter operation function ((+, -, *, /)");
            //string operation = Console.ReadLine();

            //try 
            //{ 
            //    switch(operation)
            //    {
            //        case "+":
            //            Console.WriteLine($"ADD {number1} and {number2} is {Add(number1, number2)}"); ;
            //            break;
            //        case "-":
            //            Console.WriteLine($"SUB {number1} and {number2} is {Subtract(number1, number2)}"); ;
            //            break;
            //        case "*":
            //            Console.WriteLine($"MLP {number1} and {number2} is {Multiply(number1, number2)}"); ;
            //            break;
            //        case "/":
            //            Console.WriteLine($"DIV {number1} and {number2} is {Divide(number1, number2)}"); ;
            //            break;
            //        default:
            //            Console.WriteLine("Invalid operation");
            //            break;
            //    }

            //}
            //catch (Exception ex)
            //{
            //    Console.WriteLine(ex.Message);
            //}
            #endregion

            #region Q2 : Circle Calculator with out

            //Console.Write($"Please enter the radius of circle : ");
            //double radius = Convert.ToDouble(Console.ReadLine());

            //CalculateCircle(radius, out double area, out double circumference);

            //Console.WriteLine($"The area of circle with radius {radius} is {area}\nThe circumference of circle is {circumference}");

            #endregion

            #region Mini Student Grade Manager 

            //int[] grades = new int[5];
            //Console.WriteLine("Please enter students' Scores");
            //for (int i = 0; i < grades.Length; i++)
            //{
            //    Console.Write($"For Student 0{i + 1} : ");
            //    grades[i] = Convert.ToInt32(Console.ReadLine());
            //}
            //foreach (var item in grades)
            //{
            //    Console.WriteLine($"Student with score {item} has grade {GetGrade(item)}");

            //}
            //GetMaxMin(grades, out double max, out double min);
            //Console.WriteLine($"the avg scores is {GetAverage(grades)} and the highest score is {max} and the lowest is {min}");

            #endregion



            #endregion
        }
    }
}
