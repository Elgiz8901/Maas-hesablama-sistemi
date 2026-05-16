using MaasHesablamaSistemi.Models;
using MaasHesablamaSistemi.Services;
using System;

namespace MaasHesablamaSistemi
{
    class Program
    {
        static void Main(string[] args)
        {
            Console.OutputEncoding = System.Text.Encoding.UTF8;

            Console.WriteLine("=== MAAŞ HESABLAMA SİSTEMİNƏ GİRİŞ ===");
            Console.Write("Sistem şifrəsini daxil edin: ");
            string sifre = Console.ReadLine();

            if (sifre != "elgiz123")
            {
                Console.WriteLine("Xeta: Yanlıs sifre! Giris bloklandı.");
                return;
            }

            
            SalaryService salarySystem = new SalaryService();

            Employee emp1 = new Employee("Elmin Ceferli", 1200, 10);
            Employee emp2 = new Employee("Vusal Elekberli", 1500, 0);
            salarySystem.AddEmployee(emp1);
            salarySystem.AddEmployee(emp2);

            bool davamEdir = true;
            while (davamEdir)
            {
                Console.WriteLine("\n=== ƏSAS MENYU ===");
                Console.WriteLine("1. Yeni İsci elave Et");
                Console.WriteLine("2. İscinin Maaşını Hesabla (ID ilə)");
                Console.WriteLine("3. Sistemdən Çıxıs");
                Console.Write("Seçiminiz: ");

                string secim = Console.ReadLine();

                switch (secim)
                {
                    case "1":
                        Console.Write("İşçinin Adı və Soyadı: ");
                        string ad = Console.ReadLine();
                        Console.Write("Aylıq Sabit (Gross) Maaşı: ");
                        double maas = Convert.ToDouble(Console.ReadLine());
                        Console.Write("Əlavə İş Saatı (Overtime): ");
                        int saat = Convert.ToInt32(Console.ReadLine());

                        Employee yeniIsci = new Employee(ad, maas, saat);
                        salarySystem.AddEmployee(yeniIsci);
                        break;

                    case "2":
                        Console.Write("Maaşını hesablamaq istədiyiniz işçinin ID-sini daxil edin (Məs: EMP-1024): ");
                        string id = Console.ReadLine();
                        salarySystem.CalculateAndDisplaySalary(id);
                        break;

                    case "3":
                        davamEdir = false;
                        Console.WriteLine("Sistemdən çıxılır... Uğurlar!");
                        break;

                    default:
                        Console.WriteLine("Yanlış seçim! Yenidən cəhd edin.");
                        break;
                }
            }
        }
    }
}