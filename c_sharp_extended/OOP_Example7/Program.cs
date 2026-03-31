class OOP_Example7
{
    static void Main()
    {
        /*
         
        OOP following some principles:

        - Encapsulation
        - Abstraction
        - Inheritance
        - Polymorphism

        Encapsulation:
        - Encapsulation is a concept of combining fields and methods as a single unit called object
        - This is implemented by creating classes with fields and methods
        - Fields are variables that stores the data,methods are functions that manipulates the data.

        Abstraction:
        - Abstraction is a concept of hiding implementation details and providing only necessary details to
          other classes.
        - This is implemented by creating private fields and public methods.

        Inheritance:
        - Inheritance is a concept of creating "parent-child" relationship among two or more classes.
        - As a result of inheritance all the members of parent class are accessible in child class.

        Polymorphism:
        - Polymorphism means decision making, which means the ability of a statement that calls different methods
        at different situations.

        Types of polymorphism:
        --------------------------------------------
        - Static polymorphism or Compile time polymorphism or early binding

        - Static polymorphism means method overloading.
        - Method overloading is a concept of creating multiple methods with the same name in the same class
         with different types of arguments.
         While calling the method, the matching method will be executed, depending on the arguments are passed.
        - The decision of which method is to be executed will be taken at compilation time by C#.net compiler.
          That's why it is called compile-time polymorphism.
        - Example: method overloading

        -------------------------------------------------

        Dynamic polymorphism or run time polymorphism or late binding

        - Dynamic polymorphism means method overriding.
        - Method overriding is a concept of creating 2 methods with the same name and same signature,
          one is in parent class and other one is in child class, bith methods have different code.
        - We will create a reference variable for the parent class or interface, assign the reference of
          chidl class's object and call the method.Then the current child class's method will be called.
        - The decision of which class's method is to be executed will be taken at run time by .net CLR.
          That's why it is called run time polymorphism.
        - Example - reference variable of interface type

           -------------------------------------------------


        Access Modifiers:
        --------------------
        - Access modifiers are also called as Access Specifiers which are used to specify
        the access privileges of a member of a class.
        - Access modifiers can be applicable to all types of members(such as Field,method,constructor,
        property etc) that tell which classes can access the member and which can't access.
        - Access Modifiers are used to create security for the member of a class.

        List of access modifiers:
        - private
        - protected
        - internal
        - protected internal
        - public

        - private: The private members are accessible only within the same class.
          These are not accessible in any other classes, private is the default access modifier in C#.net.
           That means if we dont specify any access modifier by default, private will be applied.


        - protected: The protected members are accessible within the same class and also wihtin the child classes
        at same project and child classes at other project.
         These are not accessible in any other classes.

        - internal- The internal members are accessible anywhere within the same project.
                    These are not accessible in any classes at other projects.

        - protected internal - Protected internal is a combination of protected and internal.
                      The protected internal members are accessible anywhere within the project and also
                   accessible wihtin the child classes at other projects.These are not accessible in other 
                classes at other projects.

        - public - The public members are accessible everywhere.


        */
    }
}