namespace xmldeveloper.Models
{
    public class Employee
    {
        public string Name { get;  }
        public string SurName { get; }
        public List<Salary> Salary { get; }

        public Employee(string name,string surName)
        {
            Name = name;
            SurName = surName;
            Salary = new List<Salary>();
        }

        public void AddSal(Salary item) 
        { 
            Salary.Add(item);
        }

        public decimal SumSalary 
        {
            get 
            { 
                return Salary.Sum(x=>x.Amount);
            }
        }    
    }
}
