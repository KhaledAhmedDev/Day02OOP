using System;
using System.Collections.Generic;
using System.Diagnostics.Contracts;
using System.Text;

namespace AccessModifiers
{
    public class TypeB:TypeA
    {

        #region Without Inheritance
        //public void Access()
        //{
        //    TypeA typeAObj=new TypeA(); ;

        //    // typeAObj.a = 1; // private is invalid :accessible only within its scope [Class-Struct]
        //    typeAObj.b = 2; // internal is valid:accessible within same scope and outside scope in same project
        //    typeAObj.c=3; // public is valid:accessible anywhere

        //    //typeAObj.x = 10; // private protected is invalid :accessible within its scope only without inheritance
        //    //typeAObj.y = 20; // protected is invalid :accessible within its scope only without inheritance

        //    typeAObj.z = 30; //protected internal is valid :accessible within its scope and outside scope in same project


        //} 
        #endregion


        public TypeB()
        {

            //a = 1; // invalid [a is privaate inherited but not accessible]
            b = 2; //valid [b is internal inherited and accessible within same project] => internal
            c=3;// valid [c is public inherited and accessible within same project] => Public

            x = 10;  //valid [x is private protected inherited and accessible]  =>private
            y = 20; // valid [y is protected inherited and accessible] => private
            z = 30;  //valid [z is protected internal inherited and accessible] => internal 
            
        }
    }
}
