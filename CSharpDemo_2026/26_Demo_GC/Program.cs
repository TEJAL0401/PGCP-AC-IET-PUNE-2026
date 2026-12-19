namespace _26_Demo_GC
{
    internal class Program
    {
        static void Main(string[] args)
        {
            MyClass obj = new MyClass();
            MyClass obj1 = new MyClass();

            obj.Dispose();
            obj1.Dispose();

            obj.show();

        }     
    }
    public class MyClass : IDisposable
    {
        public void Dispose()

            {
            Console.WriteLine("Dispose get method called");
            GC.SuppressFinalize(this);
        }

        public void show()
        {
            Console.WriteLine("show method of MyClass");
        }
    }
}