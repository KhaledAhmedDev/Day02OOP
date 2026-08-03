using System;
using System.Collections.Generic;
using System.Text;

namespace Demo02OOP.Inheritance
{
    internal class Person
    {
        #region Attrbiutes

        private string name = default!;


        #endregion


        #region Properties

        public int Id { get; set; }

        public int Age { get; set; }

        public string Name
        {
            get => name;
            set
            {
                if(string.IsNullOrWhiteSpace(value)||value.Length<3)
                {
                    Console.WriteLine("Invalid Name");
                    return;
                }

                name = value;
            }
        }
        #endregion


        #region Constructors

        public Person(int id,string name,int age)
        {
            Id= id;
            Name= name;
            Age= age;

            
        }
        #endregion

        #region Methods

        public int GetBirthYear()
        {
            return DateTime.Now.Year - Age;
        }

        public override string ToString()
        {
            

            return $"Data is :Id :{Id} and Name :{Name} and Age is {Age} years";
        }

        #endregion
    }
}
