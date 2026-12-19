using Microsoft.Data.SqlClient;
using System.Data;
namespace _44Demo_Disconnected
{
    internal class Program
    {
        static void Main(string[] args)
        {
            string constr = "Data Source=(LocalDB)\\MSSQLLocalDB;Initial Catalog=IETDb;Integrated Security=True";

            #region Select SqlDatAdapter
            // SqlConnection conn = new SqlConnection(constr);
            //create connection obj

            // string selectQuery = "Select * from Emp";
            // sql Query that retrives all records

            // SqlDataAdapter da = new SqlDataAdapter(selectQuery, conn);
            // act like bridge between the database and datatable

            // SqlCommandBuilder builder = new SqlCommandBuilder(da);
            // SqlCommandBuilder is used to automatically generate the INSERT, UPDATE, and
            // DELETE SQL commands for a SqlDataAdapter based on its SELECT command.

           // DataTable dt = new DataTable("Emp");

            //this line will help DataAdaptor to fetch primary key column schema from Database and
            //apply it on DataTable respctive columns.
            // da.MissingSchemaAction = MissingSchemaAction.AddWithKey;

            //da.Fill(dt);

            //foreach (DataRow row in dt.Rows) 
            //{
            //    Console.WriteLine($"Id: {row["Id"]}, Name: {row["Name"]}, Address: {row["Address"]}");
            //}
            #endregion

            #region Select , SQLCommand with DataSet

            DataSet ds = new DataSet();
            DataTable dt = new DataTable("Emp");

            DataColumn col1 = new DataColumn("Id", typeof(int));
            DataColumn col2 = new DataColumn("Name", typeof(string));
            DataColumn col3 = new DataColumn("Address", typeof(string));

            dt.Columns.Add(col1);
            dt.Columns.Add(col2);   
            dt.Columns.Add(col3);
            dt.PrimaryKey = new DataColumn[] { col1 };

            SqlConnection conn = new SqlConnection(constr);
            SqlCommand cmd = new SqlCommand("Select * from Emp",conn);
            conn.Open();

            SqlDataReader reader = cmd.ExecuteReader();
            while (reader.Read()) {
                // we are asking DataTable to generate new DatRow class object as per already existing DataColumn Schema.Bcoz DataTable already has DataColumn collection.
                DataRow row = dt.NewRow();

                row["Id"] = Convert.ToInt32(reader["Id"]);
                row["Name"] = (reader["Name"]).ToString;
                row["Address"] = reader["Address"].ToString;

                dt.Rows.Add(row);
            }
            #endregion
            #region Insert

            DataRow newRow = dt.NewRow();
            Console.WriteLine("Enter Id: ");
            newRow["Id"] = Convert.ToInt32(Console.ReadLine());

            Console.WriteLine("Enter Name: ");
            newRow["Name"] = Convert.ToString(Console.ReadLine());
            
            Console.WriteLine("Enter Address");
            newRow["Address"] = Convert.ToString(Console.ReadLine());

            dt.Rows.Add(newRow);

            da.Update(dt);9k
            #endregion

            #region Update

            #endregion

        }

    }
}
