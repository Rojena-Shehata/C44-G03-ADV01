using Demo.EmployeeEqualityComparer;
namespace Demo
{
    internal class Program
    {
        #region Part 01 Generics Overview
        public static void print(object input)
        {
            Console.WriteLine(input);//with No type safety
        }
        #endregion

        static void Main(string[] args)
        {


            #region Part 02 Generics - Swap Example


            //double x = 10, y = 20;
            //Console.WriteLine($"x=>{x}, y=>{y}");
            //Console.WriteLine("==============After swapping=======");
            //Helper.Swap<double>(ref x,ref y);
            //Console.WriteLine($"x=>{x}, y=>{y}");
            //Console.WriteLine();
            /////////swap two points
            //Point point01 = new Point(1, 2);
            //Point point02 = new Point(0, 0);

            //Console.WriteLine($"point01=> {point01}");
            //Console.WriteLine($"point02=> {point02}");
            //Console.WriteLine("==============After swapping=======");
            //Helper.Swap<Point>(ref point01, ref point02);
            //Console.WriteLine($"point01=> {point01}");
            //Console.WriteLine($"point02=> {point02}");

            ////if generic wrote with function we could write method with no generic
            #endregion


            #region Part 03 Generic - Linear Search Example

            //int[]numbers = { 1, 2, 3 };
            //int index = Helper.LinearSearch(numbers, 2);
            //Console.WriteLine(index);

            //Employee[] employees =
            //{
            //    new Employee(1,"Ali",5000),
            //    new Employee(2,"Aya",3000),
            //    new Employee(3,"Mai",5000),

            //};
            //int index1 = Helper.LinearSearch(employees, new Employee(2,"Aya",3000));
            //Console.WriteLine(index1);

            #endregion


            #region Part 04 Is & As Casting Operators

            ////in employee class_  in equals override method;

            #endregion


            #region Part 05 Built-In Generic Interface (IEquatable)
            //int[] numbers = { 1, 2, 3 };
            //int index = Helper.LinearSearch(numbers, 2);
            //Console.WriteLine(index);

            //Employee[] employees =
            //{
            //    new Employee(1,"Ali",5000),
            //    new Employee(2,"Aya",3000),
            //    new Employee(3,"Mai",5000),

            //};
            //int index1 = Helper.LinearSearch<Employee>(employees, new Employee(2, "Aya", 3000));
            //Console.WriteLine(index1);

            #endregion


            #region Part 06 Built-In Generic Interface (IEqualityComparer)

            Employee[] employees =
            {
                new Employee(1,"Ali",5000),
                new Employee(2,"Aya",3000),
                new Employee(3,"Mai",5000),
                

            };
            int index1 = Helper.LinearSearch<Employee>(employees, new Employee(6, "Aya", 7000),new EqualityIdComparer());
            Console.WriteLine(index1);
            
            index1 = Helper.LinearSearch<Employee>(employees, new Employee(6, "Adel", 7000), new EqualityNameComparer());
            Console.WriteLine(index1);

            #endregion


            #region Part 07 Generics - BubbleSort Example
            ////constraint 
            ////make code 
            //type safe
            //flexible

            int[] numbers = { 3, 2, 0,6 };
           Helper.BubbleMethod(numbers);

            foreach (int number in numbers)
            {
                Console.WriteLine(number);
            }
            #endregion


            #region Part 08 Apply Generic On Class
            //generic in stage of function we don't need to determine type of generic

            //Afeter apply generic in class
            double x = 0, y = 9;
            Helper<double>.Swap(ref x, ref y);

            //constratraints are not ap
            #endregion
        }
    }
}
