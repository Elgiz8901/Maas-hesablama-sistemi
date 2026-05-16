using System;

namespace MaasHesablamaSistemi.Models
{
    public class Employee
    {
        public string EmployeeId { get; private set; }
        public string FullName { get; set; }
        public double BaseSalary { get; set; }
        public int OvertimeHours { get; set; }

        public Employee(string fullName, double baseSalary, int overtimeHours)
        {
            Random rand = new Random();
            EmployeeId = "EMP-" + rand.Next(1000, 9999).ToString();

            FullName = fullName;
            BaseSalary = baseSalary;
            OvertimeHours = overtimeHours;
        }
    }
}