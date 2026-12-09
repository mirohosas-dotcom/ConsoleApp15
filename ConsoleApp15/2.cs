
using System;

namespace ConsoleApp15
{
    class Magazine
    {
        private string name;
        private int year;
        private string description;
        private string phone;
        private string email;

        public string Name
        {
            get { return name; }
            set { name = value; }
        }

        public int Year
        {
            get { return year; }
            set { year = value; }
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
            Console.Write("Введіть назву журналу: ");
            Name = Console.ReadLine();

            Console.Write("Введіть рік заснування: ");
            Year = Convert.ToInt32(Console.ReadLine());

            Console.Write("Введіть опис журналу: ");
            Description = Console.ReadLine();

            Console.Write("Введіть контактний телефон: ");
            Phone = Console.ReadLine();

            Console.Write("Введіть контактний e-mail: ");
            Email = Console.ReadLine();
        }

        public override string ToString()
        {
            return "Назва журналу: " + Name +
                   "\nРік заснування: " + Year +
                   "\nОпис журналу: " + Description +
                   "\nКонтактний телефон: " + Phone +
                   "\nКонтактний e-mail: " + Email;
        }
    }

    internal class Program
    {
        static void Main(string[] args)
        {
            Magazine magazine = new Magazine();

            magazine.Input();

            Console.WriteLine("\nІнформація про журнал:");
            Console.WriteLine(magazine.ToString());
        }
    }
}
