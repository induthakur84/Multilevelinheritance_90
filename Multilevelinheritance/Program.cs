using System;

namespace MultileverInhertiance
{

    //Base class 1   (or parent class)
    class Animal
    {
        public void eat()
        {
            Console.WriteLine("Eating...");
        }
    }


    //Base class 2  

    //this class inheritance from the animal class(parent class)    


    class Dog : Animal
    {
        public void bark()
        {
            Console.WriteLine("Barking...");
        }
    }

    // this class inherit from the dog class (which is the child class of the animal)
    class BabyDog : Dog
    {
        public void weep()
        {
            Console.WriteLine("Weeping...");
        }
    }


    class Program
    {
        static void Main(string[] args)
        {
            BabyDog d = new BabyDog();
            d.eat();
            d.bark();
            d.weep();
        }
    }
}

//base class   -> parent class --- child class