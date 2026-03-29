namespace KatmanliMimari_NTierDesign.UI.Forms.Product
{
    partial class FrmProductDetails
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
            this.lbl_ProductID = new System.Windows.Forms.Label();
            this.label2 = new System.Windows.Forms.Label();
            this.lbl_ProductName = new System.Windows.Forms.Label();
            this.label3 = new System.Windows.Forms.Label();
            this.lbl_ReOrderLevel = new System.Windows.Forms.Label();
            this.label4 = new System.Windows.Forms.Label();
            this.lbl_QuantityPerUnit = new System.Windows.Forms.Label();
            this.lbl_Info = new System.Windows.Forms.Label();
            this.SuspendLayout();
            // 
            // label1
            // 
            this.label1.AutoSize = true;
            this.label1.Font = new System.Drawing.Font("Microsoft Sans Serif", 20F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(162)));
            this.label1.Location = new System.Drawing.Point(261, 58);
            this.label1.Name = "label1";
            this.label1.Size = new System.Drawing.Size(42, 31);
            this.label1.TabIndex = 0;
            this.label1.Text = "ID";
            // 
            // lbl_ProductID
            // 
            this.lbl_ProductID.AutoSize = true;
            this.lbl_ProductID.Font = new System.Drawing.Font("Microsoft Sans Serif", 20F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(162)));
            this.lbl_ProductID.Location = new System.Drawing.Point(512, 58);
            this.lbl_ProductID.Name = "lbl_ProductID";
            this.lbl_ProductID.Size = new System.Drawing.Size(29, 31);
            this.lbl_ProductID.TabIndex = 1;
            this.lbl_ProductID.Text = "0";
            this.lbl_ProductID.Click += new System.EventHandler(this.lbl_ProductID_Click);
            // 
            // label2
            // 
            this.label2.AutoSize = true;
            this.label2.Font = new System.Drawing.Font("Microsoft Sans Serif", 20F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(162)));
            this.label2.Location = new System.Drawing.Point(223, 118);
            this.label2.Name = "label2";
            this.label2.Size = new System.Drawing.Size(147, 31);
            this.label2.TabIndex = 0;
            this.label2.Text = "ÜRÜN ADI";
            // 
            // lbl_ProductName
            // 
            this.lbl_ProductName.AutoSize = true;
            this.lbl_ProductName.Font = new System.Drawing.Font("Microsoft Sans Serif", 20F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(162)));
            this.lbl_ProductName.Location = new System.Drawing.Point(512, 118);
            this.lbl_ProductName.Name = "lbl_ProductName";
            this.lbl_ProductName.Size = new System.Drawing.Size(29, 31);
            this.lbl_ProductName.TabIndex = 1;
            this.lbl_ProductName.Text = "0";
            // 
            // label3
            // 
            this.label3.AutoSize = true;
            this.label3.Font = new System.Drawing.Font("Microsoft Sans Serif", 20F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(162)));
            this.label3.Location = new System.Drawing.Point(155, 195);
            this.label3.Name = "label3";
            this.label3.Size = new System.Drawing.Size(263, 31);
            this.label3.TabIndex = 0;
            this.label3.Text = "SİPARİŞTEKİ ADET";
            // 
            // lbl_ReOrderLevel
            // 
            this.lbl_ReOrderLevel.AutoSize = true;
            this.lbl_ReOrderLevel.Font = new System.Drawing.Font("Microsoft Sans Serif", 20F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(162)));
            this.lbl_ReOrderLevel.Location = new System.Drawing.Point(512, 195);
            this.lbl_ReOrderLevel.Name = "lbl_ReOrderLevel";
            this.lbl_ReOrderLevel.Size = new System.Drawing.Size(29, 31);
            this.lbl_ReOrderLevel.TabIndex = 1;
            this.lbl_ReOrderLevel.Text = "0";
            // 
            // label4
            // 
            this.label4.AutoSize = true;
            this.label4.Font = new System.Drawing.Font("Microsoft Sans Serif", 20F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(162)));
            this.label4.Location = new System.Drawing.Point(201, 258);
            this.label4.Name = "label4";
            this.label4.Size = new System.Drawing.Size(229, 31);
            this.label4.TabIndex = 0;
            this.label4.Text = "STOKTAKİ ADET";
            // 
            // lbl_QuantityPerUnit
            // 
            this.lbl_QuantityPerUnit.AutoSize = true;
            this.lbl_QuantityPerUnit.Font = new System.Drawing.Font("Microsoft Sans Serif", 20F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(162)));
            this.lbl_QuantityPerUnit.Location = new System.Drawing.Point(512, 258);
            this.lbl_QuantityPerUnit.Name = "lbl_QuantityPerUnit";
            this.lbl_QuantityPerUnit.Size = new System.Drawing.Size(29, 31);
            this.lbl_QuantityPerUnit.TabIndex = 1;
            this.lbl_QuantityPerUnit.Text = "0";
            // 
            // lbl_Info
            // 
            this.lbl_Info.AutoSize = true;
            this.lbl_Info.Font = new System.Drawing.Font("Microsoft Sans Serif", 15F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(162)));
            this.lbl_Info.Location = new System.Drawing.Point(12, 416);
            this.lbl_Info.Name = "lbl_Info";
            this.lbl_Info.Size = new System.Drawing.Size(23, 25);
            this.lbl_Info.TabIndex = 5;
            this.lbl_Info.Text = "0";
            // 
            // FrmProductDetails
            // 
            this.AutoScaleDimensions = new System.Drawing.SizeF(6F, 13F);
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
            this.ClientSize = new System.Drawing.Size(800, 450);
            this.Controls.Add(this.lbl_Info);
            this.Controls.Add(this.lbl_QuantityPerUnit);
            this.Controls.Add(this.label4);
            this.Controls.Add(this.lbl_ReOrderLevel);
            this.Controls.Add(this.label3);
            this.Controls.Add(this.lbl_ProductName);
            this.Controls.Add(this.label2);
            this.Controls.Add(this.lbl_ProductID);
            this.Controls.Add(this.label1);
            this.Name = "FrmProductDetails";
            this.Text = "FrmProductDetails";
            this.Load += new System.EventHandler(this.FrmProductDetails_Load);
            this.ResumeLayout(false);
            this.PerformLayout();

        }

        #endregion

        private System.Windows.Forms.Label label1;
        private System.Windows.Forms.Label lbl_ProductID;
        private System.Windows.Forms.Label label2;
        private System.Windows.Forms.Label lbl_ProductName;
        private System.Windows.Forms.Label label3;
        private System.Windows.Forms.Label lbl_ReOrderLevel;
        private System.Windows.Forms.Label label4;
        private System.Windows.Forms.Label lbl_QuantityPerUnit;
        private System.Windows.Forms.Label lbl_Info;
    }
}