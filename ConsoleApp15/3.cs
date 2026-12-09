
using System;

namespace ConsoleAp15
{
    class Shop
    {
        private string name;
        private string address;
        private string description;
        private string phone;
        private string email;

        public string Name
        {
            get { return name; }
            set { name = value; }
        }

        public string Address
        {
            get { return address; }
            set { address = value; }
        }

        public string Description
        {
            get { return description; }
            set { description = value; }
        }

        public string Phone
        {
            get { return phone; }
            set { phone = value; }
        }

        public string Email
        {
            get { return email; }
            set { email = value; }
        }

        public void Input()
        {
            Console.Write("Введіть назву магазину: ");
            Name = Console.ReadLine();

            Console.Write("Введіть адресу магазину: ");
            Address = Console.ReadLine();

            Console.Write("Введіть опис профілю магазину: ");
            Description = Console.ReadLine();

            Console.Write("Введіть контактний телефон: ");
            Phone = Console.ReadLine();

            Console.Write("Введіть контактний e-mail: ");
            Email = Console.ReadLine();
        }

        public override string ToString()
        {
            return "Назва магазину: " + Name +
                   "\nАдреса магазину: " + Address +
                   "\nОпис профілю: " + Description +
                   "\nКонтактний телефон: " + Phone +
                   "\nКонтактний e-mail: " + Email;
        }
    }

    internal class Program
    {
        static void Main(string[] args)
        {
            Shop shop = new Shop();

            shop.Input();

            Console.WriteLine("\nІнформація про магазин:");
            Console.WriteLine(shop.ToString());
        }
    }
}
