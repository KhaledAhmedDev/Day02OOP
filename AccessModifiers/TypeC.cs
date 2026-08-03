using System;
using System.Collections.Generic;
using System.Text;

namespace AccessModifiers
{
    internal class TypeC
    {

        public void Test()
        {
            TypeB typeB= new TypeB();
            typeB.b = 2; //valid internal [Accessible]
            typeB.c = 3; // valid [Public]

            // typeB.x=10// invalid [private protected] after inheritance => private
            //typeB.y=20// invalid [protected] after inheritance => private
            typeB.z = 30;// valid [interbal protected] after inheritance => internal
        }
    }
}
