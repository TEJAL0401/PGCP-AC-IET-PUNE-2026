using _38Demo_CSharpFeatures;

namespace _38Demo_CSharpFeatures
{
    internal class Program
    {
        static void Main(string[] args)
        {
            #region Partial Class


            CMath c2 = new CMath();

            c2.Sub(10, 2);
            c2.Add(10, 2);
            #endregion

            #region Nullable Operator

            //int? x = 10;
            //int? y = null;

            Nullable<int> x = null;
            Nullable<double> salary = null;

            double? sal = null;
            string str = Console.ReadLine();

            if (salary.HasValue)
            {

                Console.WriteLine($"Salary = {salary.Value}");
            }
            else
            {
                Console.WriteLine("Salary yet to be initilized..still null value");
            }
            #endregion
            #region Object Initializer

            Person p1 = new Person();

            Person p3 = new Person() { Id = 12, PName = "Tejal", City = "Nagar", PAge = 22};
            Console.WriteLine(p3.PAge);

            Person p2 = new Person(12, "Tejal");
            Console.WriteLine(p2);

            #endregion
        }

        public class Person
        {
            private int _Id;

            public int Id
            {
                get { return _Id; }
                set { _Id = value; }
            }

            private string _PName;

            public string PName
            {
                get { return _PName; }
                set { _PName = value; }
            }

            private string  _City;

            public string  City
            {
                get { return _City; }
                set { _City = value; }
            }

            private int _PAge;

            public Person(int v1, string v2)
            {
            }

            public Person()
            {
            }

            public int PAge
            {
                get { return _PAge; }
                set { _PAge = value; }
            }


        }

    }
    public partial class CMath
    {
        public void Add(int x, int y)
        {
            Console.WriteLine($"Add : {x + y}");
        }
    }
}
