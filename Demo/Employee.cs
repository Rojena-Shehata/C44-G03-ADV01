using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Demo
{
    public class Employee:IEquatable<Employee>,IComparable<Employee>
    {
        public Employee(int id, string name, decimal salary)
        {
            Id = id;
            Name = name;
            Salary = salary;
        }

        public int Id { get; set; }
        public string Name { get; set; }
        public decimal Salary { get; set; }

        public override string ToString()
        {
            return $"Id = {Id}, Name={Name}, salary= {Salary}";
        }




        #region Part 04 Is & As Casting Operators




        public override bool Equals(object? obj)
        { 
        #region Unsafe Casting_Explicit Casting
        //    //Employee employee = (Employee)obj;
        //    //if (employee != null)
        //    //{
        //    //    return employee.Id == Id && employee.Name == Name && employee.Salary == Salary;

        //    //}
        //    //else
        //    //    return false;
        #endregion


        #region Safe Casting_ Is Operator

        //    //if (obj is Employee employee)
        //    //{
        //    //    return employee.Id == Id && employee.Name == Name && employee.Salary == Salary;
        //    //}
        //    //else return false;

        #endregion


        #region Safe Casting_ as Operator
        Employee? employee = obj as Employee; // prefered to make it nullable

        if(employee is not null)
        {
            return employee.Id == Id && employee.Name == Name && employee.Salary == Salary;

        }
        else 
            return false;
        #endregion
        }
        #endregion


        #region MyRegion
        public bool Equals(Employee? employee)
        {
            if (employee != null)
            {
                return employee.Id == Id && employee.Name == Name && employee.Salary == Salary;

            }
            else
                return false;
        }

        public int CompareTo(Employee? other)
        {
            if (other is null) return 1;
            else return Salary.CompareTo(other.Salary);
        }
        #endregion

    }
}
