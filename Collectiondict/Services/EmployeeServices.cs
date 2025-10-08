using Collectiondict.Models;
using System;
using System.Collections.Generic;
using System.ComponentModel.Design;
using System.Text;
using static Collectiondict.Models.Employee;

namespace Collectiondict.Services
{

    internal class EmployeeService : IEmpServices
    {
        private static List<Employee> _employeeList;

        public EmployeeService()
        {
            _employeeList = new List<Employee>(){
        new Employee {  Name = "Mary", Department = Dept.HR, Email = "mary@CDACtech.com" },
        new Employee {  Name = "John", Department = Dept.IT, Email = "john@CDACtech.com" },
        new Employee {  Name = "Sam", Department = Dept.IT, Email = "sam@CDACtech.com" },
              };
        }
        public Employee Add(Employee employee)
        {

            _employeeList.Add(employee);
            return employee;
        }
        public Employee Delete(int Id)
        {
            Employee employee = _employeeList.Find(e => e.Id == Id);

            if (employee != null)
            {
                _employeeList.Remove(employee);
            }
            return employee;
        }
        public IEnumerable<Employee> GetAllEmployee()
        {
            return _employeeList;
        }
        public Employee GetEmployee(int Id)
        {
            Employee employee = _employeeList.Find(e => e.Id == Id);
            return employee;

        }

        public IEnumerable<Employee> GetEmployee(string name)
        {
            return _employeeList.FindAll(e => e.Name == name);
        }
    }

}
