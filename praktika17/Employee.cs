using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace praktika17
{
    enum EmploymentStatus { Active, OnLeave, Terminated}
     class Employee
     {
        public string Name;
        public DateTime? HireDate;
        public EmploymentStatus Status;
        public Employee(string name, DateTime? hireDate, EmploymentStatus status)
        {
            Name = name;
            HireDate = hireDate;
            Status = status;
        }
        public  int GetYearsWorked()
        {
            if(HireDate == null)
            return -1;

            DateTime today = DateTime.Today;
            int years = today.Year - HireDate.Value.Year;
            if(HireDate.Value.Date > today.AddYears(-years))
            years--;
            return years;
        }
        public override string ToString()
        {
            string expirience = (HireDate == null) ? "не указан" : $"{GetYearsWorked()} лет";
            return $"{Name}, статус: {Status}, стаж: {expirience}";
        }
     }
}
