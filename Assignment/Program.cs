using Assignment.Question01;
using System;
using System.Collections;
using System.Collections.Generic;
using System.Numerics;
using System.Runtime.InteropServices.Marshalling;
using System.Xml.Linq;
using static System.Runtime.InteropServices.JavaScript.JSType;
using Assignment.Question01;
using Assignment.Question02;
namespace Assignment
{
    internal class Program
    {
        static void Main(string[] args)
        {
            #region Question01
            //create a generic Range<T> class that represents a range of values from a
            //minimum value to a maximum value.The range should support basic
            //operations such as checking if a value is within the range and determining
            //the length of the range.
            //Requirements:
            //    1.Create a generic class named Range<T> where T represents the type of
            //    values.
            //        2. Implement a constructor that takes the minimum and maximum values
            //to define the range. 
            // 3.Implement a method IsInRange(T value) that returns true if the given
            //value is within the range, otherwise false.
            //4.Implement a method Length() that returns the length of the range(the
            //difference between the maximum and minimum values).
            //5.Note: You can assume that the type T used in the Range<T> class
            //implements the IComparable<T> interface to allow for comparisons

            //Range<int> range = new Range<int>(1, 10);

            //bool p = range.IsInRange(10);
            //Console.WriteLine(p);
            //Console.WriteLine(range.Length());

            //DurationTime d1 = new DurationTime(1, 10, 0);
            //DurationTime d2 = new DurationTime(1, 15, 0);
            //DurationTime d3 = new DurationTime(1,11 , 0);


            //Range<DurationTime> durationRange = new Range<DurationTime>(d1, d2);
            //Console.WriteLine(durationRange.Length());
            //Console.WriteLine(durationRange.IsInRange(d3));

            #endregion


            #region Question02

            //            2.You are given an ArrayList containing a sequence of elements. try to
            //reverse the order of elements in the ArrayList in-place(in the same
            //arrayList) without using the built-in Reverse.Implement a function that
            //takes the ArrayList as input and modifies it to have the reversed order of
            //elements.


            //ArrayList arrayList = new ArrayList() { "start", 1,-1,0,3.2,null,false, 2, 3, 4 };
            //arrayList.Add("End");
            //foreach (var i in arrayList)
            //{
            //    Console.Write(i + " ");
            //}
            //Console.WriteLine();

            //Console.WriteLine($"HashCode=>{arrayList.GetHashCode()}");
            //ReverseArrayList(ref arrayList);
            //Console.WriteLine();

            //Console.WriteLine("======After reverse=======");
            //Console.WriteLine();

            //Console.WriteLine($"HashCode=>{arrayList.GetHashCode()}");

            //foreach (var i in arrayList)
            //{
            //    Console.Write(i + " ");
            //}


            #endregion


            #region Question 03
            // . You are given a list of integers.Your task is to find and return a new list
            //containing only the even numbers from the given list.

            //List<int> numbers = new List<int>()
            //{
            //    1, -1,0,-2, 3, 4, 5, 6, 7, 8, 9, 10
            //}
            //;
            //List<int> evenNumbers = GetEvenIntegers(numbers);

            //foreach (int number in evenNumbers)
            //{
            //    Console.Write(number + " ");
            //}

            #endregion


            #region Question 04

            //            4.implement a custom list called FixedSizeList<T> with a predetermined
            //capacity.This list should not allow more elements than its capacity and
            //should provide clear messages if one tries to exceed it or access invalid
            //indices.
            //Requirements: 
            //1.Create a generic class named FixedSizeList<T>.
            //2. Implement a constructor that takes the fixed capacity of the list as a
            //parameter.
            //3.Implement an Add method that adds an element to the list, but throws
            //an exception if the list is already full. 
            //4.Implement a Get method that retrieves an element at a specific index in 
            //the list but throws an exception for invalid indices.

            //List<int> i=new List<int>();
            //i.Add(1);


            
            FixedSizeList<dynamic?> list = new FixedSizeList<dynamic?>(9);
            list.Add(1, 2, 3, "gg",new DurationTime (1,2,3), 5);
            list.Add("dd");
            list.Add(false);
            list.Add(3.3);
            for (int i = 0; i < list.Count; i++)
            {
                Console.Write(list.Get(i)+" \t");
            }


            //list.Add(2);
            //list.Add(3);





            //FixedSizeList<DurationTime> list2 = new FixedSizeList<DurationTime>(3);
            //list2.Add(null);
            /////////////testCases from ChatGPT

            //Console.WriteLine("=== FixedSizeList<int> Tests ===");
            //var intList = new FixedSizeList<int>(3);

            //// Add elements within capacity
            //intList.Add(10);
            //intList.Add(20);
            //intList.Add(30);

            //Console.WriteLine("Item at index 0: " + intList.Get(0)); // Expected: 10
            //Console.WriteLine("Item at index 1: " + intList.Get(1)); // Expected: 20
            //Console.WriteLine("Item at index 2: " + intList.Get(2)); // Expected: 30

            //// Try adding beyond capacity
            //try
            //{
            //    intList.Add(40);
            //}
            //catch (Exception ex)
            //{
            //    Console.WriteLine("Expected Exception (full list): " + ex.Message);
            //}

            //// Try accessing invalid index
            //try
            //{
            //    Console.WriteLine(intList.Get(5));
            //}
            //catch (Exception ex)
            //{
            //    Console.WriteLine("Expected Exception (invalid index): " + ex.Message);
            //}

            //Console.WriteLine("\n=== FixedSizeList<string> Tests ===");
            //var stringList = new FixedSizeList<string>(2);

            //// Add strings
            //stringList.Add("Hello");
            //stringList.Add("World");

            //Console.WriteLine("Item at index 0: " + stringList.Get(0)); // Expected: Hello
            //Console.WriteLine("Item at index 1: " + stringList.Get(1)); // Expected: World

            //// Try adding beyond capacity
            //try
            //{
            //    stringList.Add("!");
            //}
            //catch (Exception ex)
            //{
            //    Console.WriteLine("Expected Exception (full list): " + ex.Message);
            //}

            //// Try adding null (reference type)
            //try
            //{
            //    stringList.Add(null);
            //}
            //catch (Exception ex)
            //{
            //    Console.WriteLine("Expected Exception (null item): " + ex.Message);
            //}

            #endregion
        }
        public static void ReverseArrayList(ref ArrayList arrayList)
        {
            if(arrayList is null)
            {
                Console.WriteLine("Invalid Input");
                return;
            }
            object temp;
            int length= arrayList.Count;
            int index1, index2;
            for (int i =  length-1; i>=length/2 ; i--)
            {
                index1=i;
                index2 = length - i - 1;
                 temp = arrayList[index1];
                arrayList[index1] =arrayList[index2];
                arrayList[index2] =temp;
            }
        } 

        public static List<int> GetEvenIntegers(List<int> numbers)
        {
            if ( numbers is null)
            {
                Console.WriteLine("Invalid Input");
                return new List<int>() ;
            }
            else if (numbers.Count == 0)
            {
                Console.WriteLine("Invalid Input");
                return new List<int>();
            }
            List<int> evenNumbers = new List<int>();
            foreach (int number in numbers)
            {
                if(number%2==0) 
                    evenNumbers.Add(number);
            }
            return evenNumbers;
        }


    }
}
