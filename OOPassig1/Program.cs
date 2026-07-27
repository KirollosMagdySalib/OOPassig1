using System.ComponentModel;

namespace OOPassig1
{
    class Student
    {
        public string Name = "Kiro";
        private int Age = 21;

        public void ShowAge()
        {
            Console.WriteLine(Age);
        }
    }
    class Person
    {
        public string Name;
    }
    struct Point
    {
        public int X;
    }
    internal class Program
    {
        static void Main(string[] args)
        {
            #region p1
            #region q1
            //Class is a reference type , Copying a class variable copies the reference so both variables point to the same object
            //Struct is a value typ , Copying a struct creates a new independent copy
            Person p1 = new Person();
            p1.Name = "Ali";
            Person p2 = p1;
            p2.Name = "Ahmed";

            Console.WriteLine(p1.Name);
            Point pt1 = new Point();
            pt1.X = 10;
            Point pt2 = pt1;
            pt2.X = 20;

            Console.WriteLine(pt1.X);


            #endregion
            #region q2
            //public: Can be accessed from anywhere
            //private: Can only be accessed inside the same class
            Student s = new Student();
            Console.WriteLine(s.Name);
            // Console.WriteLine(s.Age); // Error (private)
            #endregion
            #region q3
            //Create a new Class Library project
            //Add classes and methods to the library
            //Build the project to create the .dll file
            //Create or open another project
            //Add a Project Reference to the class library
            //Import its namespace using (using)
            #endregion
            #region q4
            //A class library is a collection of reusable classes, methods, and other code compiled into a DLL
            //we use it to
            //Reuse code in multiple projects.
            //Organize code better
            //Reduce duplication
            //Make applications easier to maintain and update
        #endregion

        #endregion

            //part 2 in another project
      
    }
    }
}
