namespace _40Demo_LINQ
{
    internal class Program
    {
        static void Main(string[] args)
        {
            IEnumerable<Emp> emps = new List<Emp>() { 
                new Emp() { Id = 1, Name = "Ganesh", Address = "Pune" },
                new Emp() { Id = 2, Name = "Mahesh", Address = "Puri" },
                new Emp() { Id = 3, Name = "Suresh", Address = "Mumbai" },
                new Emp() { Id = 4, Name = "Prathmesh", Address = "Pune" },
                new Emp() { Id = 5, Name = "Jignesh", Address = "Pune" },
                new Emp() { Id = 6, Name = "Naresh", Address = "Pune" }
        };

        #region MyWhere  with Predicate
        Predicate<Emp> Predicate = e => e.Address.StartsWith("p");

        #endregion
    }
    public class Emp //poco
        {
            public int Id { get; set; }
            public string Name { get; set; }
            public string Address { get; set; }

            public void DisplayEmpData()
            {
                Console.WriteLine($"Id: {Id}, Name: {Name}, Address: {Address}"),
        }

    }
}
