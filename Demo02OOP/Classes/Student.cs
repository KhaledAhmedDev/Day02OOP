using System;
using System.Collections.Generic;
using System.Text;

namespace Demo02OOP.Classes
{
    internal class Student
    {
        #region Attrbiutes
       
        private string name=null!;


        #endregion


        #region Constructor 
        public Student(int id,string name,int age,string major)
        {
            Id = id;
            Name = name;
            Age = age;
            Major = major;
            
        }

        //Constructor Overloading
        // Same name of constructir
        // Differenet Signature [count-type-order] of parameters



        //Constructor Chaining:
          // smaller constructors always chain on bigger one
        public Student(int id, string name, int age): this(id,name,age,"CS")
        {
           
        }


       
       



        #endregion


        #region Properties
        public int Id { get; set; }

        public string Name
        {
            get { return name; }
            set
            {
                if(string.IsNullOrWhiteSpace(value)||value.Length<3)
                {
                    Console.WriteLine("Invalid name Value");
                    return;
                }

                name = value;
            }
        }



        public int Age { get; set; }


        public string Major { get; set; }




        #endregion


        #region Methods

        public int GetBirthYear()
        {
            return DateTime.Now.Year - Age;  // 2026 -27 =>1999
        }
        public override string ToString()
        {
            return $"Student Data is :{Id} and Name :{Name} .Age is {Age} Years and Birth Year :{GetBirthYear()}";
        } 


        #endregion



    }
}
