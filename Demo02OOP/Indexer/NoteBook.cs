using System;
using System.Collections.Generic;
using System.Security.Cryptography;
using System.Text;

namespace Demo02OOP.Indexer
{
    internal class NoteBook
    {
        #region Attrbiutes
        private string[] names;
        private int[] numbers;

        #endregion

        #region Constructor
        public NoteBook(int size)
        {
            Size = size;
            names = new string[Size];
            numbers = new int[Size];

        }
        #endregion

        #region Setters and Getters

        //Get Number
        public int GetNumber(string name)
        {
         
                for(int i=0;i<Size;i++)
                {
                    if (names[i] == name)
                        return numbers[i];
                }
            

            return -1; //Not Found
        }


        public void SetNumber(string name, int newNumber)
        {
           
                for (int i = 0; i < Size; i++)
                {
                    if (names[i] == name)
                    {
                        numbers[i] = newNumber;
                        break;
                    }
                }
            
        }




        #endregion

        #region Properties
        public int Size { get; }
        #endregion

        #region Indexer Properties

        public int this[string name]
        {
            get
            {

             
                    for (int i = 0; i < Size; i++)
                    {
                        if (names[i] == name)
                            return numbers[i];
                    }
                

                return -1; //Not Found
            }

            set
            {
              
                    for (int i = 0; i < Size; i++)
                    {
                        if (names[i] == name)
                        {
                            numbers[i] = value;
                            break;
                        }
                    }
                
            }
        }

        //Indexer overloading

        public string this[int index]
        {
            get
            {
               
                    return $"{names?[index]}=====>{numbers?[index]}";

               
            }
        }


        #endregion

        #region Methods

        public void AddNewPerson(int position,string name,int number)
        {
          
                if(position <Size)// index out of range exception
                {
                    names[position] = name;
                    numbers[position] = number;

                }
            
        }
        #endregion

    }
}
