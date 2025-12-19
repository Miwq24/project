Car car = new();
Console.WriteLine($"{car.model} sound {car.Sound}");

Animal myAnimal = new Animal();  // Create a Animal object
Animal myPig = new Pig();  // Create a Pig object
Animal myDog = new Dog();  // Create a Dog object

myAnimal.animalSound();
myPig.animalSound();
myDog.animalSound();

Pig1 myPig1 = new Pig1(); // Create a Pig object
myPig1.animalSound();  // Call the abstract method
myPig1.sleep();  // Call the regular method

Pig2 myPig2 = new Pig2();  // Create a Pig object
myPig2.animalSound();

// Interface
interface IAnimal
{
    void animalSound(); // interface method (does not have a body)
}

// Pig "implements" the IAnimal interface
class Pig2 : IAnimal
{
    public void animalSound()
    {
        // The body of animalSound() is provided here
        Console.WriteLine("The pig says: wee wee");
    }
}


// Abstract class
abstract class Animal1
{
    // Abstract method (does not have a body)
    public abstract void animalSound();
    // Regular method
    public void sleep()
    {
        Console.WriteLine("Zzz");
    }
}

// Derived class (inherit from Animal)
class Pig1 : Animal1
{
    public override void animalSound()
    {
        // The body of animalSound() is provided here
        Console.WriteLine("The pig says: wee wee");
    }
}


class Vehicle 
{
    public string model = "Nissan";
}
class Car:Vehicle
{
    public void Sound()
    {
        Console.WriteLine("br br br");
    }
}

class Animal  // Base class (parent) 
{
    public virtual void animalSound()
    {
        Console.WriteLine("The animal makes a sound");
    }
}

class Pig : Animal  // Derived class (child) 
{
    public override void animalSound()
    {
        Console.WriteLine("The pig says: wee wee");
    }
}

class Dog : Animal  // Derived class (child) 
{
    public override void animalSound()
    {
        Console.WriteLine("The dog says: bow wow");
    }
}
