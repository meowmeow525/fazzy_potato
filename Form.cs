namespace Meow
{
    class Form
    {
        public static void GetForm()
        {
            System.Console.Write("Enter Login");
            string Login = Console.ReadLine();
            System.Console.Write("Enter Email");
            string Email = Console.ReadLine();
            System.Console.Write($"your name: {Login}\nE-mail: {Email}");
        }
    }
}