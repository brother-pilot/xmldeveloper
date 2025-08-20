namespace xmldeveloper.Models
{
    public class Salary
    {
        public decimal Amount { get; }
        public string Mount { get; }

        public Salary(decimal amount,string mount)
        {
            Amount = amount;
            Mount = mount;
        }
    }
}