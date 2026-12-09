
using System;

namespace ConsoleApp15
{
    class Website
    {
        private string name;
        private string path;
        private string description;
        private string address;

        public string Name
        {
            get { return name; }
            set { name = value; }
        }

        public string Path
        {
            get { return path; }
            set { path = value; }
        }

        public string Description
        {
            get { return description; }
            set { description = value; }
        }

        public string Address
        {
            get { return address; }
            set { address = value; }
        }

        public void Input()
        {
            Console.Write("Введіть назву сайту: ");
            Name = Console.ReadLine();

            Console.Write("Введіть шлях до сайту: ");
            Path = Console.ReadLine();

            Console.Write("Введіть опис сайту: ");
            Description = Console.ReadLine();

            Console.Write("Введіть адресу сайту: ");
            Address = Console.ReadLine();
        }

        public override string ToString()
        {
            return "Назва сайту: " + Name +
                   "\nШлях до сайту: " + Path +
                   "\nОпис сайту: " + Description +
                   "\nАдреса сайту: " + Address;
        }
    }

    internal class Program
    {
        static void Main(string[] args)
        {
            Website site = new Website();

            site.Input();

            Console.WriteLine("\nІнформація про сайт:");
            Console.WriteLine(site.ToString());
        }
    }
}
