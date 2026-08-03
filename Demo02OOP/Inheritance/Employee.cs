using System;
using System.Collections.Generic;
using System.Text;

namespace Demo02OOP.Inheritance
{
    internal class Employee:Person
    {

        #region Property

        public decimal Salary { get; set; }
        #endregion


        #region Constructor
        public Employee(int id, string name, int age, decimal salary) : base(id, name, age)
        {
            Salary = salary;
        }

        #endregion


        #region Methods

        public override string ToString()
        {
            return $"{base.ToString()}, Salary is:{Salary}";
        }
        #endregion




    }
}
