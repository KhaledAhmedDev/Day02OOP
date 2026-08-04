using AccessModifiers;
using Demo02OOP.AccessModifiers;
using Demo02OOP.Classes;
using Demo02OOP.Inheritance;

namespace Demo02OOP
{
    internal class Program
    {
        static void Main(string[] args)
        {
            #region Class Properties-Constructor
            // Student s1;
            //Declare for special variable [reference] from type named 'Student'
            //s1 is reference variable, refer to default value of any reference type is null [nothing]
            //s1 can carry address of data from type Student or any type inherit from student
            //CLR Will Allocate "4 bytes" for this reference in stack

            // s1 = new Student(1,"Khaled",27,"CS");

            //1-Allocate required number of bytes for this object in heap
            //2-Intialize all allocated bytes at heap with default value of each type
            //3-Call user-defined constructor [if exist]
            //4-Assign the address of the allocated object in heap to reference variable in stack

            //s1.Id = 1;
            //s1.Name = "Khaled";
            //s1.Age = 26;
            //s1.Major = "CS";

            // Student s2 = new (2, "Ahmed", 23);

            //Console.WriteLine(s2); 
            #endregion

            #region Reference Type Behavior

            //Student s1 = new Student(1, "Khaled", 27, "IS");
            //Student s2 = new Student(2,"Ahmed", 23, "SWE");  // unreachable object in heap

            //Console.WriteLine("Before Assignment");
            //Console.WriteLine(s1);
            //Console.WriteLine(s2);

            //s2 = s1; //Assignment of reference variable, now both s1 and s2 refer to the same object in heap

            //Console.WriteLine("After Assignment");
            //Console.WriteLine(s1);
            //Console.WriteLine(s2);

            //s2.Id = 100;
            //s2.Age = 30;

            //Console.WriteLine("After Modification in One Variable");
            //Console.WriteLine(s1);
            //Console.WriteLine(s2); 
            #endregion


            #region Inheritance
            //Inheritance.Student s1 = new Inheritance.Student(1, "Khaled", 26, "SWE");

            //Console.WriteLine(s1);


            //Employee emp1 = new Employee(10, "Ahmed", 30, 10000);
            //Console.WriteLine(emp1);

            //Person p1 = new Person(3, "ziad", 23);
            //Console.WriteLine(p1);

            //Person p1 = new Employee(1, "Mohsen", 28, 5000);
            //p1.Salary = 10000; //This line will produce compile time error because parent will refer to object from child and see only 3 properties [Id-age-name] =>inherited properties 
            #endregion


            #region Without inheritance
            //TypeA typeAObj = new TypeA();
            //typeAObj.c = 3; // Public is accessible Anywhere 
            #endregion


            #region With Inheritance

            //TypeB typeB = new TypeB();

            // typeB.a=1 // Invalid
            //typeB.b = 2;  //invalid because it is inherited as internal :accessible only within same project

            //  typeB.c = 3; //valid because it is inheritrted as public :accessible inside and ouside projec

            /*   typeB.x = 10;*/ //invalid because it is inherited as private :accessible only within same scope
            /*   typeB.y = 20;*/ //invalid because it is inherited as private :accessible within its scope only
            /*   typeB.z = 30;*/ //invalid because its is inherited as internal :accessible withinn scope and ouside scope same project


            // TypeD typeD = new TypeD();

            // typeD.c = 3; //Publis is inherited as public and accessible everywhere 
            #endregion


            #region Indexer

            //int[] nums = { 1, 2, 3 };
            //Console.WriteLine(nums[0]);
            //nums[0] = 10;
            //Console.WriteLine(nums[0]);

            //NoteBook nb01 = new NoteBook(3);

            //nb01.AddNewPerson(0, "Khaled", 012345);
            //nb01.AddNewPerson(1, "Amr", 33333);
            //nb01.AddNewPerson(2, "Ziad", 44444);

            //Console.WriteLine(nb01.GetNumber("Amr"));
            //nb01.SetNumber("Amr", 77777);
            //Console.WriteLine(nb01.GetNumber("Amr"));

            //Console.WriteLine(nb01["Amr"]);
            //nb01["Amr"] = 88888;
            //Console.WriteLine(nb01["Amr"]);


            //string name = "Khaled";

            //Console.WriteLine(name[0]);


            //for (int i = 0; i < nb01.Size; i++)
            //{
            //    Console.WriteLine(nb01[i]);  
            //}


            #endregion


        }
    }
}
