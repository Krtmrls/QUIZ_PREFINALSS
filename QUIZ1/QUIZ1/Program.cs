using System;
using Accounts;

namespace QUIZ1
{
    class Program
    {
      
        public static double getCircleDiameter(double radius)
        {
            return radius * 2;
        }

        static void Main(string[] args)
        {
         
            Console.WriteLine(getCircleDiameter(5)); 

            Product p = new Product("P001", "Laptop", 45000);
            Console.WriteLine($"{p.Code} - {p.Description} - {p.Price}");

            
            Person person = new Person();
            Console.WriteLine(person.FullName); 

            
            Account acc = new Account("12345");
            Console.WriteLine(acc.AccountNumber); 
        }
    }
}