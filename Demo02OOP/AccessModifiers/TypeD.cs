using AccessModifiers;
using System;
using System.Collections.Generic;
using System.Text;

namespace Demo02OOP.AccessModifiers
{
    internal class TypeD:TypeA
    {

        public TypeD()
        {
            // a = 1; // not inherited invalid [Not accessible]
            // b = 2; // Internal is not inheirted 
            c = 3; //Public is inherited   [public]

            //x = 10;  //invalid because private protected is not inherited outside project
            y = 20; // valid because protected is inherited in same and different assembly =>private
            z = 30; //valid because internal protected is inherited in same and different assembly => private

        }
    }
}
