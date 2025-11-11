using System;

namespace task14
{
 
    class Instrument
    {
        public virtual void Play() => Console.WriteLine("Играет музыка...");
    }
    class Guitar : Instrument
    {
        public override void Play() => Console.WriteLine("Брень-брень!");
    }

    class Drum : Instrument
    {
        public override void Play() => Console.WriteLine("Бум-бум!");
    }
    class Message
    {
        public virtual void Send() => Console.WriteLine("Сообщение отправлено.");
    }
    class Email : Message
    {
        public override void Send() => Console.WriteLine("Email отправлен");
    }
    class SMS : Message
    {
        public override void Send() => Console.WriteLine("SMS отправлено");
    }
    class Food
    {
        public virtual void Eat() => Console.WriteLine("Едим...");
    }
    class Pizza : Food
    {
        public override void Eat() => Console.WriteLine("Едим пиццу");
    }
    class Burger : Food
    {
        public override void Eat() => Console.WriteLine("Едим бургер!");
    }
    abstract class Shape
    {
        public abstract string Draw();
    }
    class Circle : Shape
    {
        public override string Draw() => "Рисую круг";
    }
    class Triangle : Shape
    {
        public override string Draw() => "Рисую треугольник";
    }
    class Player
    {
        public virtual void Attack() => Console.WriteLine("Атакую");
    }
    class Warrior : Player
    {
        public override void Attack() => Console.WriteLine("Рублю мечом");
    }

    class Archer : Player
    {
        public override void Attack() => Console.WriteLine("Стреляю из лука");
    }
    class Program
    {
        static void Main(string[] args)
        {
            Console.WriteLine("Музыкальные инструменты ");
            Instrument[] band = { new Guitar(), new Drum(), new Instrument() };
            foreach (var i in band) i.Play();
            Console.WriteLine();

            Console.WriteLine("Сообщения");
            Message[] messages = { new Email(), new SMS(), new Message() };
            foreach (var m in messages) m.Send();
            Console.WriteLine();

            Console.WriteLine("Еда");
            Food[] lunch = { new Pizza(), new Burger(), new Food() };
            foreach (var f in lunch) f.Eat();
            Console.WriteLine();

            Console.WriteLine("Фигуры ");
            Shape[] shapes = { new Circle(), new Triangle() };
            foreach (var s in shapes) Console.WriteLine(s.Draw());
            Console.WriteLine();

            Console.WriteLine("Игроки");
            Player[] team = { new Warrior(), new Archer(), new Player() };
            foreach (var p in team) p.Attack();
            Console.WriteLine();

            Console.ReadLine();
        }
    }
}