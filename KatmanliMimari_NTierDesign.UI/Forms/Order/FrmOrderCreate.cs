using Common_Project;
using KatmanliMimari_NTierDesign.BusinessLayer;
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

namespace KatmanliMimari_NTierDesign.UI.Forms.Order
{
    public partial class FrmOrderCreate : Form
    {
        public FrmOrderCreate()
        {
            InitializeComponent();
        }

        BusinessLayer.Order cls_order = new BusinessLayer.Order();
        BusinessLayer.Employee cls_Employee = new BusinessLayer.Employee();
        BusinessLayer.Product cls_Product = new BusinessLayer.Product();

        private void btn_Save_Click(object sender, EventArgs e)
        {

            cls_order.EmployeeID = cls_Employee.FindID(cmb_EmployeeID.SelectedItem.ToString());
            cls_order.ProductID = cmb_ProductID.SelectedIndex + 1;
            cls_order.Quantity = Convert.ToInt32(nud_Quantity.Value);

            byte result = cls_order.Save();

            if (result == 1)
            {
                MessageBox.Show("sipariş kaydedildi");
            }
            else
            {
                MessageBox.Show("sipariş kaydedilemedi");
            }
        }

        private void FrmOrderCreate_Load(object sender, EventArgs e)
        {
            Fill_Employee_Combobox();
            Fill_Product_Combobox();
        }

        void Fill_Employee_Combobox()
        {
            cmb_EmployeeID.Items.Clear();
            SqlDataReader employeeList = cls_Employee.Select();

            while (employeeList.Read())
            {
                cmb_EmployeeID.Items.Add(employeeList[2] + " " + employeeList[1]);
            }
        }


        void Fill_Product_Combobox()
        {
            cmb_ProductID.Items.Clear();
            SqlDataReader productList = cls_Product.Select();

            while (productList.Read())
            {
                cmb_ProductID.Items.Add(productList[1]);
            }
        }

    }
}
