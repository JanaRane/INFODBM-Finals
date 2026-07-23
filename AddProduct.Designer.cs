namespace INFODBM_Finals
{
    partial class AddProduct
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
            this.productCodeTxt = new System.Windows.Forms.TextBox();
            this.label2 = new System.Windows.Forms.Label();
            this.label3 = new System.Windows.Forms.Label();
            this.label6 = new System.Windows.Forms.Label();
            this.label7 = new System.Windows.Forms.Label();
            this.label8 = new System.Windows.Forms.Label();
            this.unitTxt = new System.Windows.Forms.TextBox();
            this.label9 = new System.Windows.Forms.Label();
            this.descriptionTxt = new System.Windows.Forms.TextBox();
            this.saveBtn = new System.Windows.Forms.Button();
            this.stocksTxt = new System.Windows.Forms.NumericUpDown();
            this.reorderLevelTxt = new System.Windows.Forms.NumericUpDown();
            this.categoryCbo = new System.Windows.Forms.ComboBox();
            ((System.ComponentModel.ISupportInitialize)(this.stocksTxt)).BeginInit();
            ((System.ComponentModel.ISupportInitialize)(this.reorderLevelTxt)).BeginInit();
            this.SuspendLayout();
            // 
            // label1
            // 
            this.label1.AutoSize = true;
            this.label1.Font = new System.Drawing.Font("Microsoft Sans Serif", 12F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.label1.Location = new System.Drawing.Point(321, 91);
            this.label1.Name = "label1";
            this.label1.Size = new System.Drawing.Size(195, 37);
            this.label1.TabIndex = 0;
            this.label1.Text = "Add Product";
            // 
            // productCodeTxt
            // 
            this.productCodeTxt.Location = new System.Drawing.Point(328, 193);
            this.productCodeTxt.Name = "productCodeTxt";
            this.productCodeTxt.Size = new System.Drawing.Size(434, 31);
            this.productCodeTxt.TabIndex = 1;
            // 
            // label2
            // 
            this.label2.AutoSize = true;
            this.label2.Location = new System.Drawing.Point(179, 196);
            this.label2.Name = "label2";
            this.label2.Size = new System.Drawing.Size(143, 25);
            this.label2.TabIndex = 2;
            this.label2.Text = "Product Code";
            // 
            // label3
            // 
            this.label3.AutoSize = true;
            this.label3.Location = new System.Drawing.Point(175, 490);
            this.label3.Name = "label3";
            this.label3.Size = new System.Drawing.Size(147, 25);
            this.label3.TabIndex = 4;
            this.label3.Text = "Reorder Level";
            // 
            // label6
            // 
            this.label6.AutoSize = true;
            this.label6.Location = new System.Drawing.Point(223, 428);
            this.label6.Name = "label6";
            this.label6.Size = new System.Drawing.Size(99, 25);
            this.label6.TabIndex = 10;
            this.label6.Text = "Category";
            // 
            // label7
            // 
            this.label7.AutoSize = true;
            this.label7.Location = new System.Drawing.Point(245, 369);
            this.label7.Name = "label7";
            this.label7.Size = new System.Drawing.Size(77, 25);
            this.label7.TabIndex = 12;
            this.label7.Text = "Stocks";
            // 
            // label8
            // 
            this.label8.AutoSize = true;
            this.label8.Location = new System.Drawing.Point(272, 309);
            this.label8.Name = "label8";
            this.label8.Size = new System.Drawing.Size(50, 25);
            this.label8.TabIndex = 14;
            this.label8.Text = "Unit";
            // 
            // unitTxt
            // 
            this.unitTxt.Location = new System.Drawing.Point(328, 306);
            this.unitTxt.Name = "unitTxt";
            this.unitTxt.Size = new System.Drawing.Size(434, 31);
            this.unitTxt.TabIndex = 13;
            // 
            // label9
            // 
            this.label9.AutoSize = true;
            this.label9.Location = new System.Drawing.Point(202, 250);
            this.label9.Name = "label9";
            this.label9.Size = new System.Drawing.Size(120, 25);
            this.label9.TabIndex = 16;
            this.label9.Text = "Description";
            // 
            // descriptionTxt
            // 
            this.descriptionTxt.Location = new System.Drawing.Point(328, 247);
            this.descriptionTxt.Name = "descriptionTxt";
            this.descriptionTxt.Size = new System.Drawing.Size(434, 31);
            this.descriptionTxt.TabIndex = 15;
            // 
            // saveBtn
            // 
            this.saveBtn.Location = new System.Drawing.Point(328, 575);
            this.saveBtn.Name = "saveBtn";
            this.saveBtn.Size = new System.Drawing.Size(188, 57);
            this.saveBtn.TabIndex = 17;
            this.saveBtn.Text = "Save";
            this.saveBtn.UseVisualStyleBackColor = true;
            this.saveBtn.Click += new System.EventHandler(this.saveBtn_Click);
            // 
            // stocksTxt
            // 
            this.stocksTxt.Location = new System.Drawing.Point(328, 367);
            this.stocksTxt.Maximum = new decimal(new int[] {
            9999,
            0,
            0,
            0});
            this.stocksTxt.Name = "stocksTxt";
            this.stocksTxt.Size = new System.Drawing.Size(434, 31);
            this.stocksTxt.TabIndex = 18;
            // 
            // reorderLevelTxt
            // 
            this.reorderLevelTxt.Location = new System.Drawing.Point(328, 488);
            this.reorderLevelTxt.Maximum = new decimal(new int[] {
            9999,
            0,
            0,
            0});
            this.reorderLevelTxt.Name = "reorderLevelTxt";
            this.reorderLevelTxt.Size = new System.Drawing.Size(434, 31);
            this.reorderLevelTxt.TabIndex = 21;
            // 
            // categoryCbo
            // 
            this.categoryCbo.FormattingEnabled = true;
            this.categoryCbo.Location = new System.Drawing.Point(328, 425);
            this.categoryCbo.Name = "categoryCbo";
            this.categoryCbo.Size = new System.Drawing.Size(434, 33);
            this.categoryCbo.TabIndex = 22;
            // 
            // AddProduct
            // 
            this.AutoScaleDimensions = new System.Drawing.SizeF(12F, 25F);
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
            this.ClientSize = new System.Drawing.Size(848, 733);
            this.Controls.Add(this.categoryCbo);
            this.Controls.Add(this.reorderLevelTxt);
            this.Controls.Add(this.stocksTxt);
            this.Controls.Add(this.saveBtn);
            this.Controls.Add(this.label9);
            this.Controls.Add(this.descriptionTxt);
            this.Controls.Add(this.label8);
            this.Controls.Add(this.unitTxt);
            this.Controls.Add(this.label7);
            this.Controls.Add(this.label6);
            this.Controls.Add(this.label3);
            this.Controls.Add(this.label2);
            this.Controls.Add(this.productCodeTxt);
            this.Controls.Add(this.label1);
            this.Name = "AddProduct";
            this.Text = "AddProduct";
            ((System.ComponentModel.ISupportInitialize)(this.stocksTxt)).EndInit();
            ((System.ComponentModel.ISupportInitialize)(this.reorderLevelTxt)).EndInit();
            this.ResumeLayout(false);
            this.PerformLayout();

        }

        #endregion

        private System.Windows.Forms.Label label1;
        private System.Windows.Forms.TextBox productCodeTxt;
        private System.Windows.Forms.Label label2;
        private System.Windows.Forms.Label label3;
        private System.Windows.Forms.Label label6;
        private System.Windows.Forms.Label label7;
        private System.Windows.Forms.Label label8;
        private System.Windows.Forms.TextBox unitTxt;
        private System.Windows.Forms.Label label9;
        private System.Windows.Forms.TextBox descriptionTxt;
        private System.Windows.Forms.Button saveBtn;
        private System.Windows.Forms.NumericUpDown stocksTxt;
        private System.Windows.Forms.NumericUpDown reorderLevelTxt;
        private System.Windows.Forms.ComboBox categoryCbo;
    }
}