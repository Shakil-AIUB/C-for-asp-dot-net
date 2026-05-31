using System;

namespace PolymorphismExample
{
    class Animal
    {
        public string name { get; set; }

        public Animal(string name)
        {
            this.name = name;
        }
        public virtual void Sound()
        {
            Console.WriteLine("Animal makes a sound");
        }
    }
    class Dog : Animal
    {
        public Dog(string name):base(name){
        }

        public override void Sound()
        {
            Console.WriteLine(name + " says: Bark Bark");
        }
    }

    // ==========================
    // Cat Class
    // ==========================
    class Cat : Animal
    {
        public Cat(string name): base(name)
        {
        }

        public override void Sound()
        {
            Console.WriteLine(name + " says: Meow Meow");
        }
    }

    class Cow : Animal
    {
        public Cow(string name)
            : base(name)
        {
        }

        public override void Sound()
        {
            Console.WriteLine(name + " says: Moo Moo");
        }
    }

    class Program
    {
        static void Main(string[] args)
        {
            Animal animal1 = new Dog("Tommy");

            Animal animal2 = new Cat("Kitty");

            Animal animal3 = new Cow("Rani");

            animal1.Sound();

            animal2.Sound();

            animal3.Sound();

            Console.ReadKey();
        }
    }
}