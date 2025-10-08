using Collectiondict.Models;
using System;
using System.Collections.Generic;
using System.Text;

namespace Collectiondict.Services
{
    internal interface IEmpServices
    {
        
        
            Employee GetEmployee(int Id);
            IEnumerable<Employee> GetEmployee(string name);
            IEnumerable<Employee> GetAllEmployee();
            Employee Add(Employee employee);
            Employee Delete(int Id);
        }

    }

