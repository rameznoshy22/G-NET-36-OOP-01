namespace OOP1
{
    internal class Program
    {
        static void Main(string[] args)
        {

            #region A1-1
            //Explain with code example how class and struct behave differently??

            //Class
            // it is a reference type (reference in stack, object in heap)
            // if we use a parameterized constructor,the compiler will not create a default constructor for us, so we have to create it ourselves if we want to use it.
            //it is a reference type , so when we assign one variable to another, they will point to the same object in memory, and any changes made to one variable will affect the other variable as well.
            //supports inheritance 

            Student student1 = new Student("John", 20, "A");
            Student student2 = student1; // student2 points to the same object as student1
            Console.WriteLine($"Student1: {student1.Name}, {student1.Age}, {student1.Grade}");//John
            Console.WriteLine($"Student2: {student2.Name}, {student2.Age}, {student2.Grade}");//John
            student2.Name="Ramez";
            Console.WriteLine("after changing"); 
            Console.WriteLine($"Student1: {student1.Name}, {student1.Age}, {student1.Grade}");//Ramez
            Console.WriteLine($"Student2: {student2.Name}, {student2.Age}, {student2.Grade}");//Ramez

            //Student student3 = new Student();//Error because we have a parameterized constructor and we didn't create a default constructor

            //Struct
            // it is a value type (stored in stack)
            // if we use a parameterized constructor,the compiler will create a default constructor for us, so we can use it without creating it ourselves.
            //it is a value type , so when we assign one variable to another, they will point to different objects in memory, and any changes made to one variable will not affect the other variable.
            //does not support inheritance
            // new here doesn't create an object in heap but it initializes the struct and assigns default values to its properties
            // if there are fields in the struct, they will be initialized to their default values (0 for int, null for string, etc.) when we create an instance of the struct using the default constructor and we don't need to use new keyword to create an instance of the struct, we can simply declare a variable of the struct type and it will be initialized with default values for its fields.
            //if there are properties in the struct, they will not be initialized to their default values when we create an instance of the struct using the default constructor, and we need to use new keyword to create an instance of the struct and initialize its properties.
            Point point1 = new Point(10, 20);
            Point point2 = point1; // point2 points to a different object than point1
            Console.WriteLine($"Point1: {point1.X1}, {point1.Y1}");//10, 20
            Console.WriteLine($"Point2: {point2.X1}, {point2.Y1}");//10, 20
            point2.X1 = 30;
            Console.WriteLine("after changing");
            Console.WriteLine($"Point1: {point1.X1}, {point1.Y1}");//10, 20
            Console.WriteLine($"Point2: {point2.X1}, {point2.Y1}");//30, 20

            Point point3; // point3 is initialized with default values (0 for X1 and Y1)
            //point3.X1 = 40; // invalid because we need to use new keyword to create an instance of the struct and initialize its properties
            point3._z=15; // valid because _z is a field and it will be initialized to its default value (0) when we create an instance of the struct using the default constructor, and we can assign a value to it without using new keyword



            #endregion
            #region A1-2
            //: Explain the difference between public and private access modifiers with an example??

            // Public access modifier allows the member to be accessed from anywhere
            // Private access modifier allows the member to be accessed only within the same class with its members

            Student student4 = new Student("Alice", 22, "B");
            Console.WriteLine($"Student4: {student4.Name}, {student4.Age}, {student4.Grade}");
            //student4.Password="123456"; // Error because Password is a private member and it can only be accessed within the Student class
            #endregion
            #region A1-3
            //Describe the steps to create and use a class library in VisualStudio
            //1. Open Visual Studio and create a new project.
            //2. Select "Class Library" from the list of project templates and click "Next".
            //3. Enter a name and location for the project and click "Create".
            //4. Add classes, methods, and other members to the class library project.
            //5. Build the project to generate the DLL file.
            //6. In another project, add a reference to the DLL file to use the class library.
            //7. Import the namespace of the class library in the project where you want to use it by using the "using" .
            //Classes and method prefered to be public in the class library so they can be accessed from other projects, while fields and properties can be private to encapsulate the data and prevent direct access from outside the class library.

            #endregion
            #region A1-4
            //What is a class library? Why do we use class libraries?
            //A class library is a collection of pre-written classes, methods, and other code that can be used by other programs. 
            //We use class libraries to promote code reuse, modularity, and maintainability. By using class libraries, we can avoid writing the same code multiple times and can easily update or fix bugs in one place.

            #endregion
        }
    }
}
