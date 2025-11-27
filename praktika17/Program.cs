using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace praktika17
{
    internal class Program
    {
        static void Main(string[] args)
        {
            // задание 1
            var c1 = new Color(255, 128, 0);
            var c2 = c1;
            c1.R = 100;
            Console.WriteLine(c2);
            Console.WriteLine(c1);
            // задание 2
            var o1 = new Order ( 1001, 1500.50m );
            var o2 = o1;
            o2.Total = 2000.00m;
            Console.WriteLine(o1.Total);
            // задание 3
            var f = new File { Permission = FileAccess.Read | FileAccess.Write };
            Console.WriteLine(f.CanRead());
            Console.WriteLine(f.CanWrite());
            // задание 4
            var w1 = new Weather { City = "Владимир",Temperature = 5 };
            var w2 = new Weather { City = "Москва", Temperature = null };
            Console.WriteLine(w1);
            Console.WriteLine(w2);
            // задание 5
            var emp = new Employee ("Пётр", new DateTime(2020, 3, 15), EmploymentStatus.Active );
            Console.WriteLine(emp.GetYearsWorked());
            emp.HireDate = null;
            Console.WriteLine(emp.GetYearsWorked());
            Console.WriteLine(emp);
        }
    }
}
