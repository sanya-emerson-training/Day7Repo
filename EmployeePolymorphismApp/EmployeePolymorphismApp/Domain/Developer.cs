using System;

namespace EmployeePolymorphismApp.Domain
{
    class Developer : Employee
    {
        private double _hra;
        private double _pa;
        public Developer(int id, string name, double basicSalary) : base(id, name, basicSalary)
        {
            _hra = 0.4 * _basicSalary;
            _pa = 0.3 * _basicSalary;

        }
        public override double CalculateSalary()
        {
            return _basicSalary + _hra + _pa;
        }
    }
}
