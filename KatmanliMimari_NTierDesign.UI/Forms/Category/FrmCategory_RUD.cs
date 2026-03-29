using KatmanliMimari_NTierDesign.BusinessLayer;
using KatmanliMimari_NTierDesign.TypeLayer;
using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Data.SqlClient;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;

namespace KatmanliMimari_NTierDesign.UI.Forms.Category
{
    public partial class FrmCategory_RUD : Form
    {
        public FrmCategory_RUD()
        {
            InitializeComponent();
        }
        //new ile nesne olusturdum.
        BusinessLayer.Category cls_Category = new BusinessLayer.Category();
        int ListviewID = 0; //global değişken,bu formdaki heryer buna erişebilir

        private void FrmCategory_RUD_Load(object sender, EventArgs e)
        {
            Fill_Listview();
            lbl_Info.Text = Common_Messages.Info;
        }

        void Fill_Listview()
        {
            //tip(string) degiskenadı(categoryList)=değer(cls_Category.Select())
            /*
            string categoryList = cls_Category.Select();

            ListViewItem listViewItem = new ListViewItem();
            listViewItem.Text = "3"; //1 kolon
            listViewItem.SubItems.Add("Beyaz Eşya"); //2 kolon
            lst_CategoryList.Items.Add(listViewItem);*/

            lst_CategoryList.Items.Clear();
            SqlDataReader categoryList = cls_Category.Select();

            while (categoryList.Read())
            {
                ListViewItem listViewItem = new ListViewItem();

                listViewItem.Text = categoryList[0].ToString(); //1. kolon
                listViewItem.SubItems.Add(categoryList[1].ToString()); //2. kolon

                lst_CategoryList.Items.Add(listViewItem);
            }

        }


        //listview events click eventi tıkladım
        private void lst_CategoryList_Click(object sender, EventArgs e)
        {
ListviewID = Convert.ToInt32(lst_CategoryList.FocusedItem.SubItems[0].Text);
txt_CategoryName.Text = lst_CategoryList.FocusedItem.SubItems[1].Text;
        }

        private void btn_Update_Click(object sender, EventArgs e)
        {
            if (ListviewID == 0)
            {
                MessageBox.Show(Common_Messages.Dont_Choose_From_List);
            }
            else
            {
                cls_Category.CategoryID = ListviewID;
                cls_Category.CategoryName = txt_CategoryName.Text;
            
                bool result = cls_Category.Update();

                if (result == true)
                {
                    Fill_Listview();
                    txt_CategoryName.Text = "";
                    MessageBox.Show(Common_Messages.CRUD_Message("Kategori", true, "update"));
                }
                else
                {
                    MessageBox.Show(Common_Messages.CRUD_Message("Kategori", false, "update"));
                }
            }
        }

        private void btn_Delete_Click(object sender, EventArgs e)
        {
            if (ListviewID == 0)
            {
                MessageBox.Show(Common_Messages.Dont_Choose_From_List);
            }
            else
            {
                cls_Category.CategoryID = ListviewID;

                bool result = cls_Category.Delete();

                if (result == true)
                {
                    Fill_Listview();
                    MessageBox.Show(Common_Messages.CRUD_Message("Kategori", true, "delete"));
                    txt_CategoryName.Text = "";
                }
                else
                {
                    MessageBox.Show(Common_Messages.CRUD_Message("Kategori", false, "delete"));
                }
            }
        }


    }
}
