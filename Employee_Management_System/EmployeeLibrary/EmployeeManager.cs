using System.Collections.Generic;

namespace EmployeeLibrary
{
    public class EmployeeManager
    {
        public static List<Employee> Employees = new List<Employee>();

        public void Save(Employee emp)
        {
            Employees.Add(emp);
        }

        public List<Employee> GetAll()
        {
            return Employees;
        }

        public void Remove(string email)
        {
            Employee emp = Employees.Find(x => x.Email == email);

            if (emp != null)
            {
                Employees.Remove(emp);
            }
        }
    }
}