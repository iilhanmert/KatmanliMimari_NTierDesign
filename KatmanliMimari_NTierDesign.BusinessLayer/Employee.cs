using KatmanliMimari_NTierDesign.DataLayer;
using System;
using System.Collections.Generic;
using System.Data.SqlClient;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace KatmanliMimari_NTierDesign.BusinessLayer
{
    public class Employee
    {
        public int EmployeeID { get; set; }
        public string EmployeeName { get; set; }

        public int Save()
        {
            try
            {
                
                string[] FirstName_LastName = EmployeeName.Split(' ');
                

                SqlConnection sqlConnection = Connection.Connect;


                SqlCommand sqlCommand = new SqlCommand("insert into Employees (FirstName, LastName) values (@FirstName, @LastName)", sqlConnection);

                sqlCommand.Parameters.AddWithValue("@FirstName", FirstName_LastName[0]);
                sqlCommand.Parameters.AddWithValue("@LastName", FirstName_LastName[1]);

                sqlConnection.Open();
                sqlCommand.ExecuteNonQuery();
                sqlConnection.Close();
                return 1;
            }
            catch (Exception)
            {
                return 0;
            }
        }

        public SqlDataReader Select()
        {
            SqlConnection sqlConnection = Connection.Connect;

            SqlCommand sqlCommand = new SqlCommand("select * from Employees", sqlConnection);

            sqlConnection.Open();
            SqlDataReader sqlDataReader = sqlCommand.ExecuteReader();
            return sqlDataReader;
        }

        public int FindID(string FirstNameLastName)
        {
            string[] FirstName_LastName = FirstNameLastName.Split(' ');
            var sqlConnection = Connection.Connect;
            var sqlCommand = new SqlCommand($"select EmployeeID from Employees where FirstName=@FirstName and LastName=@LastName", sqlConnection);
            
            
            sqlCommand.Parameters.AddWithValue("@FirstName", FirstName_LastName[0]);
            sqlCommand.Parameters.AddWithValue("@LastName", FirstName_LastName[1]);
            sqlConnection.Open();

            var sqlDataReader = sqlCommand.ExecuteReader();
            sqlDataReader.Read();
            var categoryID = Convert.ToInt32(sqlDataReader[0]);
            sqlConnection.Close();
            return categoryID;
        }



        public byte Update()
        {
            string[] FirstName_LastName = EmployeeName.Split(' ');

            try
            {
                SqlConnection sqlConnection = Connection.Connect;
                SqlCommand sqlCommand = new SqlCommand("update Employees set FirstName=@FirstName, LastName=@LastName where EmployeeID=@EmployeeID", sqlConnection);

                sqlCommand.Parameters.AddWithValue("@FirstName", FirstName_LastName[0]);
                sqlCommand.Parameters.AddWithValue("@LastName", FirstName_LastName[1]);
                sqlCommand.Parameters.AddWithValue("@EmployeeID", EmployeeID);
                

                sqlConnection.Open();
                sqlCommand.ExecuteNonQuery();
                sqlConnection.Close();
                return 1;
            }
            catch (Exception)
            {
                return 0;
            }
        }


        public bool Delete()
        {
            try
            {
                return true;
            }
            catch (Exception)
            {
                return false;
            }
        }



    }
}
