using KatmanliMimari_NTierDesign.DataLayer;
using System;
using System.Collections.Generic;
using System.ComponentModel.Design;
using System.Data.SqlClient;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace KatmanliMimari_NTierDesign.BusinessLayer
{
    public class Product
    {
        public int ProductID { get; set; }

        //encapsulation = kapsülleme
        private string _ProductName { get; set; }
        public string ProductName { 
            get { return _ProductName; } 
            set {  _ProductName = value.ToUpper(); }
        }

        private int _UnitsInStock { get; set; }
        public int UnitsInStock {
            get { return _UnitsInStock; }
            set {
                if (value > 0)
                {
                    _UnitsInStock = value;
                }
                else
                {
                    _UnitsInStock = Math.Abs(value);
                }
            } 
        }

        public decimal UnitPrice { get; set; }
        public int CategoryID { get; set; }
        public int SupplierID { get; set; }

        public string Save()
        {
            try
            {
                SqlConnection sqlConnection = Connection.Connect;

                SqlCommand sqlCommand = new SqlCommand("insert into Products (ProductName, UnitsInStock, UnitPrice, CategoryID, SupplierID) values (@ProductName, @UnitsInStock, @UnitPrice, @CategoryID, @SupplierID)", sqlConnection);

                sqlCommand.Parameters.AddWithValue("@ProductName", _ProductName);
                sqlCommand.Parameters.AddWithValue("@UnitsInStock", _UnitsInStock);
                sqlCommand.Parameters.AddWithValue("@UnitPrice", UnitPrice);
                sqlCommand.Parameters.AddWithValue("@CategoryID", CategoryID);
                sqlCommand.Parameters.AddWithValue("@SupplierID", SupplierID);


                sqlConnection.Open();
                sqlCommand.ExecuteNonQuery();
                sqlConnection.Close();
                return "Başarılı";
            }
            catch (Exception)
            {
                return "Başarısız";
            }
        }


        public SqlDataReader Select()
        {
            SqlConnection sqlConnection = Connection.Connect;

            SqlCommand sqlCommand = new SqlCommand("select * from VW_productList", sqlConnection);

            sqlConnection.Open();
            SqlDataReader sqlDataReader = sqlCommand.ExecuteReader();
            return sqlDataReader;
        }

        public int Select(int number)
        {
            return 100;
        }

        //metod overload 
        //ürün formunda , arama yaparken
        public SqlDataReader Select(string Text)
        {
            SqlConnection sqlConnection = Connection.Connect;

            SqlCommand sqlCommand = new SqlCommand("select * from VW_productList where ProductName like '%"+Text+"%'", sqlConnection);

            sqlConnection.Open();
            SqlDataReader sqlDataReader = sqlCommand.ExecuteReader();
            return sqlDataReader;
        }

        //metod overload 
        //aynı classta,aynı isimli metodu,farklı parametre sırasıyla yazmak 
        //bir metodu birden fazla yazma işlemi


        public SqlDataReader Sort(string Text)
        {
            SqlConnection sqlConnection = Connection.Connect;

            SqlCommand sqlCommand = new SqlCommand("select * from VW_productList order by " + Text , sqlConnection);

            sqlConnection.Open();
            SqlDataReader sqlDataReader = sqlCommand.ExecuteReader();
            return sqlDataReader;
        }

        public string Delete()
        {
            try
            {
                SqlConnection sqlConnection = Connection.Connect;
                SqlCommand sqlCommand = new SqlCommand("delete from Products where ProductID=@ProductID", sqlConnection);

                sqlCommand.Parameters.AddWithValue("@ProductID", ProductID);


                sqlConnection.Open();
                sqlCommand.ExecuteNonQuery();
                sqlConnection.Close();
                return "Başarılı";
            }
            catch (Exception)
            {
                return "Başarısız";
            }
        }


        public bool Update()
        {
            try
            {
                SqlConnection sqlConnection = Connection.Connect;
                SqlCommand sqlCommand = new SqlCommand("update Products set ProductName=@ProductName, UnitsInStock=@UnitsInStock, UnitPrice=@UnitPrice, CategoryID=@CategoryID, SupplierID=@SupplierID where ProductID=@ProductID", sqlConnection);

                sqlCommand.Parameters.AddWithValue("@ProductName", _ProductName);
                sqlCommand.Parameters.AddWithValue("@UnitsInStock", _UnitsInStock);
                sqlCommand.Parameters.AddWithValue("@UnitPrice", UnitPrice);
                sqlCommand.Parameters.AddWithValue("@CategoryID", CategoryID);
                sqlCommand.Parameters.AddWithValue("@SupplierID", SupplierID);
                sqlCommand.Parameters.AddWithValue("@ProductID", ProductID);


                sqlConnection.Open();
                sqlCommand.ExecuteNonQuery();
                sqlConnection.Close();
                return true;
            }
            catch (Exception)
            {
                return false;
            }
        }

        public static SqlDataReader ProductDetails(int ProductID)
        {
            SqlConnection sqlConnection = Connection.Connect;
            SqlCommand sqlCommand = new SqlCommand("select * from Products where ProductID = @ProductID", sqlConnection);

            sqlCommand.Parameters.AddWithValue("@ProductID", ProductID);

            sqlConnection.Open();
            SqlDataReader sqlDataReader = sqlCommand.ExecuteReader();
            return sqlDataReader;
        }





    }
}
