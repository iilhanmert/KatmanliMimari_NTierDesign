using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;
using KatmanliMimari_NTierDesign.BusinessLayer;
using KatmanliMimari_NTierDesign.TypeLayer;

namespace KatmanliMimari_NTierDesign.UI.Forms.Category
{
    public partial class FrmCategoryCreate : Form
    {
        public FrmCategoryCreate()
        {
            InitializeComponent();
        }

        //global alan
        //Cls_Category clasına ulasmak icin new ile nesne olusturdum
        BusinessLayer.Category cls_category = new BusinessLayer.Category();

        private void btn_Save_Click(object sender, EventArgs e)
        {
            //kullanıcıdan kategori adını aldık
            //CategoryName değişkenşne koyduk

            //kullanıcıdan aldığımız kategori adını, property'ye gönderdik
            cls_category.CategoryName = txt_CategoryName.Text;

            //Cls_Category clasındaki Save metoduna , kullanıcının girdiği kategori adını gönderdim

            //metodtan dönen sonucu answer değişkenine attım
            bool answer = cls_category.Save();

            if (answer == true)
            {
                txt_CategoryName.Text = "";
                MessageBox.Show(Common_Messages.CRUD_Message(Common_Messages.Find_TableName(label1.Text),true,"insert"));
                //this.text form adını yakalıyor
            }
            else
            {
                MessageBox.Show(Common_Messages.CRUD_Message(Common_Messages.Find_TableName(label1.Text), false, "insert"));

            }
        }




        private void txt_CategoryName_TextChanged(object sender, EventArgs e)
        {
            //txt_CategoryName textbox ına her karakter yazıldıgında buraya gelir
            if (txt_CategoryName.Text.Length > 0)
            {
                //textbox ici dolu
                btn_Save.Visible = true;
            }
            else
            {
                //textbox boş
                btn_Save.Visible = false;
            }
        }

        private void FrmCategoryCreate_Load(object sender, EventArgs e)
        {
            string TableName = Common_Messages.Find_TableName(label1.Text);
            btn_Save.Visible = false;
            lbl_Info.Text = Common_Messages.Info;
        }

        


        private void btn_Save_MouseHover(object sender, EventArgs e)
        {
            btn_Save.BackColor = Color.Red;
            ForeColor = Color.Yellow;
        }

        private void btn_Save_MouseLeave(object sender, EventArgs e)
        {
            btn_Save.BackColor = Color.Yellow;
            ForeColor = Color.Black;
        }

        private void txt_CategoryName_Click(object sender, EventArgs e)
        {
            txt_CategoryName.BackColor = Color.Red;
        }

        private void label2_Click(object sender, EventArgs e)
        {

        }

        private void label1_Click(object sender, EventArgs e)
        {

        }
    }
}
