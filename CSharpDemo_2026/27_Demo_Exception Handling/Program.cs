namespace _27_Demo_Exception_Handling
{
    internal class Program
    {
        static void Main(string[] args)
        {
            int x = 10;
            int y = 0;

            try
            {
                if (y == 0)
                {
                    throw new DivideByZeroException("Divisor Never Zero");
                }
                int div = x/ y;
                Console.WriteLine($"Div Result : {div}");
            }
            catch(DivideByZeroException ex)
            {
                Console.WriteLine(ex.Message);
            }
            catch(MyCustomException ex)
            {
                Console.WriteLine(ex.Message);
            }
            catch (Exception ex)
            {
                Console.WriteLine(ex.Message);
            }
        }
        public class MyCustomException : Exception
        {
            public MyCustomException(string message) : base(message)
            {

            }

        }
    }
}
