using System;
using System.Collections.Generic;
using System.Text;

namespace Demo02OOP.Inheritance
{
    internal class Student:Person
    {

        #region Properties

        public string Major { get; set; } = default!;


        #endregion

        // Constructors in Child
        //if you don't create any user-dfined constructor in the child class
        //The C# Compiler will always generate empty paramreless Constructor for child Class
        //Any Constructor in child will chain always to the base class Constructor


        #region Constructor
        public Student(int id,string name,int age,string major): base(id,name,age)
        {
          
            Major= major;

           
        }

        #endregion


        #region Methods

        public override string ToString()
        {
            return $"{base.ToString()} , Major is:{Major}";
        }
        #endregion




    }
}
