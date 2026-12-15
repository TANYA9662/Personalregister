
using System;

EmployeeRegistry registry = new EmployeeRegistry();

bool running = true;

while (running)
{
  Console.WriteLine("\n--- Personalregister ---");
  Console.WriteLine("1. Lägg till anställd");
  Console.WriteLine("2. Visa alla anställda");
  Console.WriteLine("3. Avsluta");

  Console.Write("Välj alternativ: ");
  string choice = Console.ReadLine() ?? "";

  switch (choice)
  {
    case "1":
      Console.Write("Ange namn: ");
      string name = Console.ReadLine() ?? "";

      if (string.IsNullOrWhiteSpace(name))
      {
        Console.WriteLine("Namnet får inte vara tomt.");
        break;
      }

      Console.Write("Ange lön: ");
      string salaryInput = Console.ReadLine() ?? "";

      if (decimal.TryParse(salaryInput, out decimal salary) && salary >= 0)
      {
        Employee employee = new Employee(name, salary);

        registry.AddEmployee(employee);

        Console.WriteLine("Anställd har lagts till!");
      }
      else
      {
        Console.WriteLine("Ogiltig lön. Ange ett giltigt belopp.");
      }

      break;

    case "2":
      registry.DisplayEmployees();
      break;

    case "3":
      Console.WriteLine("Programmet avslutas.");
      running = false;
      break;

    default:
      Console.WriteLine("Felaktigt val. Försök igen.");
      break;
  }
}
