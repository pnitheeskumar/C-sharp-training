using System;
public class Salary
{
    public class Employee
    {
        public int Calculatesalary(int basic)
        {
            return basic;
        }
        public int Calculatesalary(int basic,int allowance)
        {
            return basic + allowance;
        }
        public int Calculatesalary(int basic,int allowance, int bonus)
        {
            return basic + allowance + bonus;
        }
    }
    public static void Main(String[] args)
    {
        Employee e = new Employee();
        Console.WriteLine("Salary of employee with basic salary:"+e.Calculatesalary(50000));
        Console.WriteLine("Salary of employee with basic salary and allowance:"+e.Calculatesalary(50000, 10000));
        Console.WriteLine("Salary of employee with basic salary, allowance and bonus:"+e.Calculatesalary(50000, 10000, 5000));
    }
}