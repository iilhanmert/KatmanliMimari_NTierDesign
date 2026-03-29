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

namespace KatmanliMimari_NTierDesign.UI.Forms.Product
{
    public partial class FrmProductDetails : Form
    {
        public FrmProductDetails()
        {
            InitializeComponent();
        }

        int ListViewID = 0;

        //ctor + tab + tab
        public FrmProductDetails(int ListViewID) :this()
        {
               this.ListViewID = ListViewID;
        }


        private void FrmProductDetails_Load(object sender, EventArgs e)
        {
            lbl_Info.Text = Common_Messages.Info;

            SqlDataReader ProductDetails = BusinessLayer.Product.ProductDetails(ListViewID);

            while (ProductDetails.Read())
            {
                lbl_ProductID.Text = ProductDetails[0].ToString();
                lbl_ProductName.Text = ProductDetails[1].ToString();
                lbl_QuantityPerUnit.Text = ProductDetails[4].ToString();
                lbl_ReOrderLevel.Text = ProductDetails[8].ToString();
            }


        }

        private void lbl_ProductID_Click(object sender, EventArgs e)
        {

        }
    }
}
