# SWE201_245060021
README

In this project, I am demonstrating how to define a simple C# class, create objects from it, and perform basic operations using those objects inside the Main function.

The Pet class represents a very simple model of a pet that could exist in a basic management or tracking system. In this example, each pet object stores its own name, age, and breed information. These values are implemented as auto-properties so that they can be accessed and updated safely from outside the class if or when necessary.

The class definition contains two constructors.
The first one is an empty constructor which assigns default values to all properties. This allows the program to create a pet object even if no information is provided at the time of creation.
The second constructor accepts the name, age, and breed values as arguments. This constructor enables the user to create more detailed objects directly.

In order to demonstrate how class functions operate, the Pet class includes two methods:

Bark()
This method prints a message based on the breed of the pet. Different breeds produce different outputs. This simple logic shows how functions inside a class can behave differently depending on the values stored in the object's properties.

CelebrateBirthday()
This method increases the age of the pet by one. It serves as an example of how object data can be modified through class functions rather than direct property manipulation.

The class definition also overrides the ToString() function.
In C#, every object has a default string representation, but it usually contains only the class name. By overriding ToString(), the program allows pet objects to provide a description of themselves when printed, showing their name, age, and breed in a clear format.

In the program code, two objects of the Pet class are created: one using the empty constructor and the other using the constructor with arguments. After creation, the program performs several operations such as calling the Bark() method and celebrating a birthday. Finally, the objects are printed to the screen using the overridden ToString() function, allowing the results to be viewed in a readable form.

This project demonstrates some elements of working with classes in C#:
constructors, properties, methods, and object manipulation.
