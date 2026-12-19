namespace _03_Demo_Datatypes
{
    internal class Program
    {
        static void Main(string[] args)
        {
            int x = 10;
            Type x_type = x.GetType();
            Console.WriteLine(x + " " + x_type.ToString);

            int y = 20;
            Type y_type = y.GetType();
            Console.WriteLine(y + " " + y_type.ToString);

            string str = "Tejal KAtariya";
            Type str_type = str.GetType();
            Console.WriteLine(str+" "+ str_type.ToString);

            short num = 10;Console.WriteLine(num);
        }
        
    }
}
