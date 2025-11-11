using System;

namespace PatternsProject
{
    class Program
    {
        static void Main()
        {
            Console.WriteLine("Выберите задание:");
            Console.WriteLine("1 - Фасад (HotelFacade)");
            Console.WriteLine("2 - Компоновщик (CompositeTask)");

            Console.Write("Ваш выбор: ");
            string? choice = Console.ReadLine();

            switch (choice)
            {
                case "1":
                    HotelFacadeTask.Run();
                    break;
                case "2":
                    CompositeTask.Run();
                    break;
                default:
                    Console.WriteLine("Некорректный выбор.");
                    break;
            }

            Console.WriteLine("\nНажмите любую клавишу для выхода...");
            Console.ReadKey();
        }
    }
}

