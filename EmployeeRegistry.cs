
using System;
using System.Collections.Generic;

public class EmployeeRegistry
{
  private readonly List<Employee> employees = new();

  public void AddEmployee(Employee employee)
  {
    employees.Add(employee);
  }

  public void DisplayEmployees()
  {
    if (employees.Count == 0)
    {
      Console.WriteLine("Det finns inga anställda i registret.");
      return;
    }

    Console.WriteLine("\n--- Personalregister ---");

    foreach (Employee employee in employees)
    {
      Console.WriteLine($"Name: {employee.Name}, Salary: {employee.Salary:N2} kr");
    }
  }
}
