using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Bubble_sort
{
    public  class Employee:IComparable<Employee>,IComparer<Employee>    

    {
        #region Variables
        private int id;
        private string name;
        private int age;
        private double salary;
        #endregion

        #region Properties
         public int ID {  get { return id; } set { id = value; } }
        public string Name { get { return name; } set { name = value; } }
        public int Age { get { return age; } set { age = value; } }
        public double Salary { get { return salary; } set { salary = value; } }
        #endregion

        #region Constructors
        public Employee(int d,string nm,int ag,double sal) 
        { 
            this.ID = d;
            this.Name =nm;
            this.Age = ag;
            this.Salary = sal;
        
        }
        #endregion

        #region ToString
        public override string ToString()
        {
            return $"Employee ID IS :{ID}\n Employee Name IS :{Name}\n Employee Age IS :{Age}\n Employee Salary IS :{Salary}\n";
        }


        #endregion

        //by salary
        //public int CompareTo(Employee? other)
        //{
        //    return this.Salary.CompareTo(other?.Salary ?? 0);
        //}

        //by age
        public int CompareTo(Employee? other)
        {
            return this.Age.CompareTo(other?.Age ?? 0);
        }

        public int Compare(Employee? x, Employee? y)
        {
            return string.Compare(x?.Name,y?.Name);
        }
    }
}
