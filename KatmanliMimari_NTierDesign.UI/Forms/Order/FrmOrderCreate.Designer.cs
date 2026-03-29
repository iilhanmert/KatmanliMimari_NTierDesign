namespace KatmanliMimari_NTierDesign.UI.Forms.Order
{
    partial class FrmOrderCreate
    {
        /// <summary>
        /// Required designer variable.
        /// </summary>
        private System.ComponentModel.IContainer components = null;

        /// <summary>
        /// Clean up any resources being used.
        /// </summary>
        /// <param name="disposing">true if managed resources should be disposed; otherwise, false.</param>
        protected override void Dispose(bool disposing)
        {
            if (disposing && (components != null))
            {
                components.Dispose();
            }
            base.Dispose(disposing);
        }

        #region Windows Form Designer generated code

        /// <summary>
        /// Required method for Designer support - do not modify
        /// the contents of this method with the code editor.
        /// </summary>
        private void InitializeComponent()
        {
            this.label1 = new System.Windows.Forms.Label();
            this.label2 = new System.Windows.Forms.Label();
            this.cmb_EmployeeID = new System.Windows.Forms.ComboBox();
            this.label3 = new System.Windows.Forms.Label();
            this.cmb_ProductID = new System.Windows.Forms.ComboBox();
            this.label4 = new System.Windows.Forms.Label();
            this.nud_Quantity = new System.Windows.Forms.NumericUpDown();
            this.btn_Save = new System.Windows.Forms.Button();
            ((System.ComponentModel.ISupportInitialize)(this.nud_Quantity)).BeginInit();
            this.SuspendLayout();
            // 
            // label1
            // 
            this.label1.AutoSize = true;
            this.label1.Font = new System.Drawing.Font("Microsoft Sans Serif", 20F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(162)));
            this.label1.Location = new System.Drawing.Point(352, 36);
            this.label1.Margin = new System.Windows.Forms.Padding(4, 0, 4, 0);
            this.label1.Name = "label1";
            this.label1.Size = new System.Drawing.Size(391, 39);
            this.label1.TabIndex = 0;
            this.label1.Text = "SİPARİŞ GİRİŞ FORMU";
            // 
            // label2
            // 
            this.label2.AutoSize = true;
            this.label2.Font = new System.Drawing.Font("Microsoft Sans Serif", 15F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(162)));
            this.label2.Location = new System.Drawing.Point(100, 140);
            this.label2.Margin = new System.Windows.Forms.Padding(4, 0, 4, 0);
            this.label2.Name = "label2";
            this.label2.Size = new System.Drawing.Size(153, 29);
            this.label2.TabIndex = 1;
            this.label2.Text = "Kullanıcı Adı";
            // 
            // cmb_EmployeeID
            // 
            this.cmb_EmployeeID.FormattingEnabled = true;
            this.cmb_EmployeeID.Location = new System.Drawing.Point(360, 144);
            this.cmb_EmployeeID.Margin = new System.Windows.Forms.Padding(4, 4, 4, 4);
            this.cmb_EmployeeID.Name = "cmb_EmployeeID";
            this.cmb_EmployeeID.Size = new System.Drawing.Size(351, 24);
            this.cmb_EmployeeID.TabIndex = 2;
            // 
            // label3
            // 
            this.label3.AutoSize = true;
            this.label3.Font = new System.Drawing.Font("Microsoft Sans Serif", 15F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(162)));
            this.label3.Location = new System.Drawing.Point(100, 203);
            this.label3.Margin = new System.Windows.Forms.Padding(4, 0, 4, 0);
            this.label3.Name = "label3";
            this.label3.Size = new System.Drawing.Size(111, 29);
            this.label3.TabIndex = 1;
            this.label3.Text = "Ürün Adı";
            // 
            // cmb_ProductID
            // 
            this.cmb_ProductID.FormattingEnabled = true;
            this.cmb_ProductID.Location = new System.Drawing.Point(360, 207);
            this.cmb_ProductID.Margin = new System.Windows.Forms.Padding(4, 4, 4, 4);
            this.cmb_ProductID.Name = "cmb_ProductID";
            this.cmb_ProductID.Size = new System.Drawing.Size(351, 24);
            this.cmb_ProductID.TabIndex = 2;
            // 
            // label4
            // 
            this.label4.AutoSize = true;
            this.label4.Font = new System.Drawing.Font("Microsoft Sans Serif", 15F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(162)));
            this.label4.Location = new System.Drawing.Point(120, 279);
            this.label4.Margin = new System.Windows.Forms.Padding(4, 0, 4, 0);
            this.label4.Name = "label4";
            this.label4.Size = new System.Drawing.Size(65, 29);
            this.label4.TabIndex = 3;
            this.label4.Text = "Adet";
            // 
            // nud_Quantity
            // 
            this.nud_Quantity.Location = new System.Drawing.Point(360, 279);
            this.nud_Quantity.Margin = new System.Windows.Forms.Padding(4, 4, 4, 4);
            this.nud_Quantity.Minimum = new decimal(new int[] {
            1,
            0,
            0,
            0});
            this.nud_Quantity.Name = "nud_Quantity";
            this.nud_Quantity.Size = new System.Drawing.Size(352, 22);
            this.nud_Quantity.TabIndex = 4;
            this.nud_Quantity.TextAlign = System.Windows.Forms.HorizontalAlignment.Center;
            this.nud_Quantity.Value = new decimal(new int[] {
            1,
            0,
            0,
            0});
            // 
            // btn_Save
            // 
            this.btn_Save.Font = new System.Drawing.Font("Microsoft Sans Serif", 15F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(162)));
            this.btn_Save.Location = new System.Drawing.Point(379, 366);
            this.btn_Save.Margin = new System.Windows.Forms.Padding(4, 4, 4, 4);
            this.btn_Save.Name = "btn_Save";
            this.btn_Save.Size = new System.Drawing.Size(213, 52);
            this.btn_Save.TabIndex = 5;
            this.btn_Save.Text = "KAYDET";
            this.btn_Save.UseVisualStyleBackColor = true;
            this.btn_Save.Click += new System.EventHandler(this.btn_Save_Click);
            // 
            // FrmOrderCreate
            // 
            this.AutoScaleDimensions = new System.Drawing.SizeF(8F, 16F);
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
            this.ClientSize = new System.Drawing.Size(1067, 554);
            this.Controls.Add(this.btn_Save);
            this.Controls.Add(this.nud_Quantity);
            this.Controls.Add(this.label4);
            this.Controls.Add(this.cmb_ProductID);
            this.Controls.Add(this.label3);
            this.Controls.Add(this.cmb_EmployeeID);
            this.Controls.Add(this.label2);
            this.Controls.Add(this.label1);
            this.Margin = new System.Windows.Forms.Padding(4, 4, 4, 4);
            this.Name = "FrmOrderCreate";
            this.Text = "FrmOrderCreate";
            this.Load += new System.EventHandler(this.FrmOrderCreate_Load);
            ((System.ComponentModel.ISupportInitialize)(this.nud_Quantity)).EndInit();
            this.ResumeLayout(false);
            this.PerformLayout();

        }

        #endregion

        private System.Windows.Forms.Label label1;
        private System.Windows.Forms.Label label2;
        private System.Windows.Forms.ComboBox cmb_EmployeeID;
        private System.Windows.Forms.Label label3;
        private System.Windows.Forms.ComboBox cmb_ProductID;
        private System.Windows.Forms.Label label4;
        private System.Windows.Forms.NumericUpDown nud_Quantity;
        private System.Windows.Forms.Button btn_Save;
    }
}