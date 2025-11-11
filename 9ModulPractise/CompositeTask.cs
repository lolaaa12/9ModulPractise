using System;
using System.Collections.Generic;
using System.Linq;

namespace PatternsProject
{
    // Абстрактный компонент
    abstract class OrganizationComponent
    {
        public string Name { get; protected set; }
        public abstract void Display(int indent = 0);
        public abstract decimal GetBudget();
        public abstract int GetEmployeeCount();
        public virtual void Add(OrganizationComponent component) { }
        public virtual void Remove(OrganizationComponent component) { }

        // Поиск сотрудника по имени (опционально переопределяется)
        public virtual OrganizationComponent? FindEmployee(string name) => null;

        // Получить всех сотрудников в отделе и подотделах
        public virtual List<Employee> GetAllEmployees() => new();
    }

    // Лист: Сотрудник 
    class Employee : OrganizationComponent
    {
        public string Position { get; private set; }
        public decimal Salary { get; private set; }
        public bool IsContractor { get; private set; } //не включается в бюджет

        public Employee(string name, string position, decimal salary, bool isContractor = false)
        {
            Name = name;
            Position = position;
            Salary = salary;
            IsContractor = isContractor;
        }

        public void ChangeSalary(decimal newSalary)
        {
            Salary = newSalary;
        }

        public override void Display(int indent = 0)
        {
            string prefix = new string(' ', indent);
            Console.WriteLine($"{prefix}- {Position}: {Name} (зарплата: {Salary}{(IsContractor ? ", контрактор" : "")})");
        }

        public override decimal GetBudget() => IsContractor ? 0 : Salary;
        public override int GetEmployeeCount() => 1;

        public override OrganizationComponent? FindEmployee(string name)
        {
            return Name.Equals(name, StringComparison.OrdinalIgnoreCase) ? this : null;
        }

        public override List<Employee> GetAllEmployees()
        {
            return new List<Employee> { this };
        }
    }

    //Композит: Отдел 
    class Department : OrganizationComponent
    {
        private readonly List<OrganizationComponent> _components = new();

        public Department(string name)
        {
            Name = name;
        }

        public override void Add(OrganizationComponent component)
        {
            _components.Add(component);
        }

        public override void Remove(OrganizationComponent component)
        {
            _components.Remove(component);
        }

        public override void Display(int indent = 0)
        {
            string prefix = new string(' ', indent);
            Console.WriteLine($"{prefix}+ Отдел: {Name}");
            foreach (var c in _components)
                c.Display(indent + 4);
        }

        public override decimal GetBudget()
        {
            return _components.Sum(c => c.GetBudget());
        }

        public override int GetEmployeeCount()
        {
            return _components.Sum(c => c.GetEmployeeCount());
        }

        public override OrganizationComponent? FindEmployee(string name)
        {
            foreach (var c in _components)
            {
                var found = c.FindEmployee(name);
                if (found != null)
                    return found;
            }
            return null;
        }

        public override List<Employee> GetAllEmployees()
        {
            return _components.SelectMany(c => c.GetAllEmployees()).ToList();
        }
    }

    // клиентский код
    public class CompositeTask
    {
        public static void Run()
        {
            Console.WriteLine("\n Компоновщик: Корпоративная структура");

            // Создание сотрудников
            var emp1 = new Employee("Анель", "Разработчик", 400_000);
            var emp2 = new Employee("Данияр", "Тестировщик", 350_000);
            var emp3 = new Employee("Диас", "HR", 300_000);
            var emp4 = new Employee("Гульден", "Дизайнер", 320_000);
            var emp5 = new Employee("Умида", "Фрилансер", 200_000, isContractor: true);

            // Создание отделов
            var devDept = new Department("Разработка");
            devDept.Add(emp1);
            devDept.Add(emp2);
            devDept.Add(emp5); // контрактор

            var hrDept = new Department("HR");
            hrDept.Add(emp3);

            var designDept = new Department("Дизайн");
            designDept.Add(emp4);

            var mainDept = new Department("Главный офис");
            mainDept.Add(devDept);
            mainDept.Add(hrDept);
            mainDept.Add(designDept);

            // Вывод структуры
            Console.WriteLine("\n -Структура организации-");
            mainDept.Display();

            // Бюджет и количество сотрудников
            Console.WriteLine($"\nОбщий бюджет: {mainDept.GetBudget()}");
            Console.WriteLine($"Общее количество сотрудников: {mainDept.GetEmployeeCount()}");

            // Поиск сотрудника
            Console.WriteLine("\n- Поиск сотрудника -");
            var found = mainDept.FindEmployee("Алия");
            if (found != null) found.Display();

            // Изменение зарплаты и пересчёт
            Console.WriteLine("\n- Изменение зарплаты -");
            emp1.ChangeSalary(450_000);
            Console.WriteLine($"Новая зарплата Анели: {emp1.GetBudget()}");
            Console.WriteLine($"Новый бюджет отдела разработки: {devDept.GetBudget()}");

            // Список всех сотрудников
            Console.WriteLine("\n- Все сотрудники компании -");
            foreach (var e in mainDept.GetAllEmployees())
                Console.WriteLine($"- {e.Name} ({e.Position})");
        }
    }
}
