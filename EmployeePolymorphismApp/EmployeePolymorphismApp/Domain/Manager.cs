using System;
using System.Diagnostics;
using EmployeePolymorphismApp.Domain;

namespace EmployeePolymorphismApp.Domain
{
     class Manager : Employee
    {
        private double _hra;
        private double _ta;
        private double _da;
        public Manager(int id, string name, double basicSalary) :base(id,name,basicSalary)
        {
            _hra = 0.5 * _basicSalary;
            _ta = 0.4 * _basicSalary;
             _da=0.3* _basicSalary;

        }
        public override double CalculateSalary()
        {
            return _basicSalary + _hra + _ta + _da;
        }
    }
}
