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
using static System.Windows.Forms.VisualStyles.VisualStyleElement;

namespace KatmanliMimari_NTierDesign.UI.Forms.Product
{
    public partial class FrmProduct_RUD : Form
    {
        public FrmProduct_RUD()
        {
            InitializeComponent();
        }

        BusinessLayer.Product cls_Product = new BusinessLayer.Product();
        BusinessLayer.Category cls_Category = new BusinessLayer.Category();
        BusinessLayer.Supplier cls_Supplier = new BusinessLayer.Supplier();

        private void btn_Delete_Click(object sender, EventArgs e)
        {
            if (ListviewID == 0)
            {
                MessageBox.Show(Common_Messages.Dont_Choose_From_List);
            }
            else
            {
                cls_Product.ProductID = ListviewID;

                string result = cls_Product.Delete();

                if (result == "Başarılı")
                {
                    Fill_Listview("load");
                    Clear();
                    MessageBox.Show(Common_Messages.CRUD_Message(Common_Messages.Find_TableName(label1.Text), true, "delete"));
                }
                else
                {
                    Fill_Listview("load");
                    Clear();
                    MessageBox.Show(Common_Messages.CRUD_Message(Common_Messages.Find_TableName(label1.Text), false, "delete"));
                }
            }
        }



        private void FrmProduct_RUD_Load(object sender, EventArgs e)
        {
            Fill_Listview("load");
            Fill_Sort_Combobox();
            Fill_Category_Combobox();
            Fill_Supplier_Combobox();
            lbl_Info.Text = Common_Messages.Info;
            cmb_CategoryID.DropDownStyle = ComboBoxStyle.DropDownList; //comboboxa yazı yazılmasını önler
        }

        void Fill_Category_Combobox()
        {
            cmb_CategoryID.Items.Clear();
            SqlDataReader categoryList = cls_Category.Select();
            cmb_SupplierID.DropDownStyle = ComboBoxStyle.DropDownList; //comboboxa yazı yazılmasını önler

            while (categoryList.Read())
            {
                cmb_CategoryID.Items.Add(categoryList[1]);
                //cmb_CategoryID.Items.Add(categoryList["CategoryName"]); böyle de çalışır
            }
        }

        void Fill_Supplier_Combobox()
        {
            cmb_SupplierID.Items.Clear();
            SqlDataReader supplierList = cls_Supplier.Select();


            while (supplierList.Read())
            {
                cmb_SupplierID.Items.Add(supplierList[1]);
            }

        }

        void Fill_Listview(string Text)
        {
            lst_ProductList.Items.Clear();
            SqlDataReader productList;
            int count = 0;

            if (Text == "load")
            {
                productList = cls_Product.Select();
            }
            else if (Text == "TextChanged")
            {
                //arama - search
                productList = cls_Product.Select(txt_Search.Text);
            }
            else
            {
                //sıralama combobox
                productList = cls_Product.Sort(Text);    
            }
                while (productList.Read())
                {
                    count++;
                    ListViewItem listViewItem = new ListViewItem();

                    listViewItem.Text = productList[0].ToString();
                    listViewItem.SubItems.Add(productList[1].ToString());
                    listViewItem.SubItems.Add(productList[2].ToString());
                    listViewItem.SubItems.Add(productList[3].ToString());
                    listViewItem.SubItems.Add(productList[4].ToString());
                    listViewItem.SubItems.Add(productList[5].ToString());

                    lst_ProductList.Items.Add(listViewItem);
                }
                lbl_Count.Text = count.ToString() + " ADET ÜRÜN";
        }
        

        int ListviewID = 0;

        private void lst_ProductList_Click(object sender, EventArgs e)
        {
            ListviewID = Convert.ToInt32(lst_ProductList.FocusedItem.SubItems[0].Text);

            txt_ProductName.Text = lst_ProductList.FocusedItem.SubItems[1].Text;

            txt_UnitsInStock.Text = lst_ProductList.FocusedItem.SubItems[2].Text;

            txt_UnitPrice.Text = lst_ProductList.FocusedItem.SubItems[3].Text;

            cmb_CategoryID.Text = lst_ProductList.FocusedItem.SubItems[4].Text;

            cmb_SupplierID.Text = lst_ProductList.FocusedItem.SubItems[5].Text;
        }

        private void btn_Update_Click(object sender, EventArgs e)
        {
            if (ListviewID == 0)
            {
                MessageBox.Show(Common_Messages.Dont_Choose_From_List);
            }
            else
            {
                cls_Product.ProductID = ListviewID;
                cls_Product.ProductName = txt_ProductName.Text;
                cls_Product.UnitsInStock =Convert.ToInt32(txt_UnitsInStock.Text);
                cls_Product.UnitPrice = Convert.ToDecimal(txt_UnitPrice.Text);
                cls_Product.CategoryID = cls_Category.FindID(cmb_CategoryID.SelectedItem.ToString());
                cls_Product.SupplierID = cls_Supplier.FindID(cmb_SupplierID.SelectedItem.ToString());

                bool result = cls_Product.Update();

                if (result == true)
                {
                    Fill_Listview("load");
                    Clear();
                    MessageBox.Show(Common_Messages.CRUD_Message(Common_Messages.Find_TableName(label1.Text), true, "update"));
                }
                else
                {
                    MessageBox.Show(Common_Messages.CRUD_Message(Common_Messages.Find_TableName(label1.Text), false, "update"));

                }
            }
        }

        void Clear()
        {
            txt_ProductName.Text = txt_UnitPrice.Text = txt_UnitsInStock.Text = "";
            cmb_CategoryID.SelectedIndex = cmb_SupplierID.SelectedIndex = -1;
        }

        private void txt_Search_TextChanged(object sender, EventArgs e)
        {
            Fill_Listview("TextChanged");
        }


        void Fill_Sort_Combobox()
        {
            cmb_Sort.Items.Add("Ada Göre A-Z");
            cmb_Sort.Items.Add("Ada Göre Z-A");
            cmb_Sort.Items.Add("Fiyata Göre A-Z");
            cmb_Sort.Items.Add("Fiyata Göre Z-A");
            cmb_Sort.Items.Add("stoğa Göre A-Z");
            cmb_Sort.Items.Add("Stoğa Göre Z-A");
        }

        private void cmb_Sort_SelectedIndexChanged(object sender, EventArgs e)
        {
            // string productList = cls_Product.Select();
            //SqlDataReader productList;

            if (cmb_Sort.Text == "Ada Göre A-Z")
            {
                Fill_Listview("ProductName");
            }
            else if(cmb_Sort.Text == "Ada Göre Z-A")
            {
                Fill_Listview("ProductName desc");
            }
            else if (cmb_Sort.Text == "Fiyata Göre A-Z")
            {
                Fill_Listview("UnitPrice");
            }
            else if (cmb_Sort.Text == "Fiyata Göre Z-A")
            {
                Fill_Listview("UnitPrice desc");
            }
            else if (cmb_Sort.Text == "stoğa Göre A-Z")
            {
                Fill_Listview("UnitsInStock");
            }
            else if (cmb_Sort.Text == "stoğa Göre Z-A")
            {
                Fill_Listview("UnitsInStock desc");
            }
            else 
            {
                Fill_Listview("ProductID");
            }

            //while (productList.Read())
            //{
            /*
            lst_ProductList.Items.Clear();

            ListViewItem listViewItem = new ListViewItem();
                listViewItem.Text = "1"; //1 kolon
                listViewItem.SubItems.Add("Televizyon"); //2 kolon
                listViewItem.SubItems.Add("100");
                listViewItem.SubItems.Add("30000");
                listViewItem.SubItems.Add("Beyaz Eşya");
                listViewItem.SubItems.Add("Vestel");
                lst_ProductList.Items.Add(listViewItem);
            //}
            */
        }

        private void btn_Details_Click(object sender, EventArgs e)
        {
            if (ListviewID > 0)
            {
                FrmProductDetails frmProductDetails = new FrmProductDetails(ListviewID);
                frmProductDetails.ShowDialog();
            }
            else
            {
                MessageBox.Show(Common_Messages.Dont_Choose_From_List);
            }
        }




        private void cmb_CategoryID_SelectedIndexChanged(object sender, EventArgs e)
        {

        }
    }
}
