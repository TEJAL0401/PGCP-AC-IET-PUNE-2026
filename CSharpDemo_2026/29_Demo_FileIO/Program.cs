namespace _29_Demo_FileIO
{
    internal class Program
    {
        static void Main(string[] args)
        {
            string filePath = "\"D:\\.Net\\CSharpDemo_2026\\29_Demo_FileIO\\Data\\data.txt.txt\"";

            FileStream fs = null;
            if (File.Exists(filePath))
            {
                fs = new FileStream(filePath);
            }
           
        }
        public class Emp
        {
            private int _Eid;
            private string _Ename;
            private string _Address;

       

            public int Eid
            {
                get { return _Eid; }
                set { _Eid = value; }
            }
            public string Ename
            {
                get { return Ename; }
                set { Ename = value; }
            }

            public string Address
            {
                get { return Address; }
                set { Address = value; }
            }

        }
    }
}
