using KatmanliMimari_NTierDesign.BusinessLayer;
using KatmanliMimari_NTierDesign.TypeLayer;
using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;

namespace KatmanliMimari_NTierDesign.UI.Forms.Supplier
{
    public partial class FrmSupplierCreate : Form
    {
        public FrmSupplierCreate()
        {
            InitializeComponent();
        }

        BusinessLayer.Supplier cls_Supplier = new BusinessLayer.Supplier();

        private void btn_Save_Click(object sender, EventArgs e)
        {
            //kullanıcıdan marka adını aldık
            //SupplierName değişkenine koyduk
            cls_Supplier.CompanyName = txt_SupplierName.Text;

            //Cls_Supplier clasındaki Save metoduna , kullanıcının girdiği marka adını gönderdim

            //metodtan dönen sonucu answer değişkenine attım
            bool answer = cls_Supplier.Save();

            if (answer == true)
            {
                txt_SupplierName.Text = "";
                MessageBox.Show(Common_Messages.CRUD_Message("Marka", true, "insert"));
            }
            else
            {
                MessageBox.Show(Common_Messages.CRUD_Message("Marka", true, "insert"));
            }
        }

        private void FrmSupplierCreate_Load(object sender, EventArgs e)
        {
            btn_Save.Visible = false;
            lbl_Info.Text = Common_Messages.Info;
        }

        private void txt_SupplierName_TextChanged(object sender, EventArgs e)
        {
            if (txt_SupplierName.Text.Length > 0)
            {
                btn_Save.Visible = true;
            }
            else
            {
                btn_Save.Visible = false;
            }
        }


    }
}
