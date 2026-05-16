using System;
using System.Collections.Generic;
using MaasHesablamaSistemi.Models;

namespace MaasHesablamaSistemi.Services
{
    public class SalaryService
    {
        private List<Employee> employees = new List<Employee>();

        public void AddEmployee(Employee emp)
        {
            employees.Add(emp);
            Console.WriteLine($"\nSistemə uğurla əlavə edildi! İşçi ID-si: {emp.EmployeeId}");
        }
        public void CalculateAndDisplaySalary(string empId)
        {
            
            Employee emp = employees.Find(e => e.EmployeeId == empId);

            if (emp == null)
            {
                Console.WriteLine("Xəta: Bu ID-yə uyğun işçi tapılmadı!");
                return;
            }

            
            double saatliqTarif = emp.BaseSalary / 160;
            double overtimePulu = saatliqTarif * emp.OvertimeHours * 2; 
            double brutMaas = emp.BaseSalary + overtimePulu;

            double gelirVergisi = brutMaas * 0.14; 
            double dsmf = brutMaas * 0.03;         
            double netMaas = brutMaas - (gelirVergisi + dsmf);

            
            Console.WriteLine("\n-------------------------------------------");
            Console.WriteLine($"   MAAŞ ÇEKİ (ID: {emp.EmployeeId})");
            Console.WriteLine("-------------------------------------------");
            Console.WriteLine($"Ad Soyad:          {emp.FullName.ToUpper()}");
            Console.WriteLine($"Əsas Maaş:         {emp.BaseSalary:F2} AZN");
            Console.WriteLine($"Əlavə İş Pulu:     {overtimePulu:F2} AZN (Saat: {emp.OvertimeHours})");
            Console.WriteLine($"Gəlir Vergisi (14%): {gelirVergisi:F2} AZN");
            Console.WriteLine($"DSMF Tutulması (3%): {dsmf:F2} AZN");
            Console.WriteLine("-------------------------------------------");
            Console.WriteLine($"NƏTİCƏ (Net Maaş):  {netMaas:F2} AZN");
            Console.WriteLine("-------------------------------------------");
        }
    }
}