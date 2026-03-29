using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace KatmanliMimari_NTierDesign.TypeLayer
{
    public class Common_Messages
    {

        public static string Dont_Choose_From_List = "LİSTEDEN SEÇİM YAPMADINIZ...";

        public static string Find_TableName(string TableName)
        {
            string answer = "";
            for (int i = 0; i < TableName.Length; i++)
            {
                answer += TableName[i];
                if (TableName[i] == ' ') break;
            }

            return answer;
        }

        //setting - adrestelefon
        //setting - logo
        //setting anasayfaadet
        public static string Info = "İakademi Holding - 5362372811";


        public static string CRUD_Message(string TableName,bool SuccessorFailure,string CRUD)
        {

            TableName = "***** " + TableName + " *****";
            //insert kaydet
            //update güncelleme
            //delete sil
            string messages = "";
            if (SuccessorFailure == true)
            {
                //başarılı
                if (CRUD == "insert")
                {
                    messages = TableName + " tablosuna başarıyla kaydedildi.";
                }
                else if (CRUD == "update")
                {
                    messages = TableName + " tablosu başarıyla güncellendi.";
                }
                else if (CRUD == "delete")
                {
                    messages = TableName + " tablosundan başarıyla silindi.";
                }
                else
                {
                    messages = TableName + " " + CRUD + " yanlış parametre";
                }
            }




            else
            {
                //başarısız   
                //başarılı
                if (CRUD == "insert")
                {
                    messages = TableName + " tablosuna kaydedilemedi.HATA";
                }
                else if (CRUD == "update")
                {
                    messages = TableName + " tablosu güncellenemedi. HATA";
                }
                else if (CRUD == "delete")
                {
                    messages = TableName + " tablosundan silinemedi.HATA";
                }
                else
                {
                    messages = TableName + " " + CRUD + " yanlış parametre";
                }
            }

            return messages.ToUpper();
        }
        



    }
}
