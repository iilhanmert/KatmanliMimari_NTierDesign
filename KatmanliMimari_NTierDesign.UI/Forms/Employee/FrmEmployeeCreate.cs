using KatmanliMimari_NTierDesign.BusinessLayer;
using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;

namespace KatmanliMimari_NTierDesign.UI.Forms.Employee
{
    public partial class FrmEmployeeCreate : Form
    {
        public FrmEmployeeCreate()
        {
            InitializeComponent();
        }

        BusinessLayer.Employee cls_Employee = new BusinessLayer.Employee();

        private void btn_Save_Click(object sender, EventArgs e)
        {
            //kullanıcıdan aldığımız verileri, property lere gönderdik
            cls_Employee.EmployeeName = txt_EmployeeName.Text;

            //save metodunu başlattık
            int answer = cls_Employee.Save();

            if (answer == 1)
            {
                MessageBox.Show("Ürün kaydedildi.");
            }
            else
            {
                MessageBox.Show("HATA!!! Ürün kaydedilemedi.");
            }
        }
    }
}
