using KatmanliMimari_NTierDesign.DataLayer;
using System;
using System.Collections.Generic;
using System.Data;
using System.Data.SqlClient;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace KatmanliMimari_NTierDesign.BusinessLayer
{
    public class Category
    {
        //ctrl + M + O = kapalı
        //ctrl + M + L = acık

        public int CategoryID { get; set; }
        public string CategoryName { get; set; }


        //kaydet metodu
        public bool Save()
        {
            try
            {
                SqlConnection sqlConnection = Connection.Connect;

                //string baglanti = cls_Connection.Baglanti();
                //DataLayer katmanından baglantı bilgilerini alacak
                //veritabanı derslerinde bir tabloya nasıl kayıt atılır,o sorguları öğreneceğiz.O sorguyu buraya yazacağız

                // string query = "insert into categories (CategoryName)values ('@CategoryName')";

                SqlCommand sqlCommand = new SqlCommand("insert into Categories (CategoryName) values (@CategoryName)", sqlConnection);

                //property'deki değeri, @CategoryName değişkenine veriyorum
                sqlCommand.Parameters.AddWithValue("@CategoryName", CategoryName);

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


        //kategori listesi getirir
        public SqlDataReader Select()
        {
            SqlConnection sqlConnection = Connection.Connect;

            SqlCommand sqlCommand = new SqlCommand("select * from Categories", sqlConnection);

            sqlConnection.Open();
            SqlDataReader sqlDataReader = sqlCommand.ExecuteReader();
            return sqlDataReader;

        }


        public int FindID(string CategoryName)
        {
            /*
            int CategoryID = 0;
            SqlConnection sqlConnection = Connection.Connect;
            SqlCommand sqlCommand = new SqlCommand("select CategoryID from 
            Categories where 
            CategoryName = '" + CategoryName + "'", sqlConnection);
            sqlConnection.Open();
            SqlDataReader sqlDataReader = sqlCommand.ExecuteReader();
 
            while (sqlDataReader.Read())
            {
             // CategoryID = Convert.ToInt32(sqlDataReader["CategoryID"]);
                CategoryID = Convert.ToInt32(sqlDataReader[0]);
            }
            sqlConnection.Close();
            return CategoryID;
            */

            var sqlConnection = Connection.Connect;
            var sqlCommand = new SqlCommand($"SELECT CategoryID FROM Categories WHERE CategoryName = @CategoryName", sqlConnection);
            sqlCommand.Parameters.AddWithValue("@CategoryName", CategoryName);
            sqlConnection.Open();

            var sqlDataReader = sqlCommand.ExecuteReader();
            sqlDataReader.Read();
            var categoryID = Convert.ToInt32(sqlDataReader[0]);
            sqlConnection.Close();
            return categoryID;
        }


        public bool Update()
        {
            try
            {
                SqlConnection sqlConnection = Connection.Connect;
                SqlCommand sqlCommand = new SqlCommand("update Categories set CategoryName=@CategoryName where CategoryID=@CategoryID", sqlConnection);

                //property'deki değeri, @CategoryName değişkenine veriyorum
                sqlCommand.Parameters.AddWithValue("@CategoryID", CategoryID);
                sqlCommand.Parameters.AddWithValue("@CategoryName", CategoryName);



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


        public bool Delete()
        {
            try
            {
                SqlConnection sqlConnection = Connection.Connect;
                SqlCommand sqlCommand = new SqlCommand("delete from Categories where CategoryID=@CategoryID", sqlConnection);

                sqlCommand.Parameters.AddWithValue("@CategoryID", CategoryID);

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




        //Update metodu - güncelle
        //Delete metodu - sil
        //Select metodu - listele
        //Select metodu - listele modele göre
        //Select metodu - listele fiyata göre
        //Details - Detay








    }
}
