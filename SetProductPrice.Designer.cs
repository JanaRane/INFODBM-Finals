namespace INFODBM_Finals
{
    partial class SetProductPrice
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
            this.productCodeTxt = new System.Windows.Forms.TextBox();
            this.unitPriceTxt = new System.Windows.Forms.NumericUpDown();
            this.unitCostTxt = new System.Windows.Forms.NumericUpDown();
            this.label5 = new System.Windows.Forms.Label();
            this.label4 = new System.Windows.Forms.Label();
            this.saveBtn = new System.Windows.Forms.Button();
            ((System.ComponentModel.ISupportInitialize)(this.unitPriceTxt)).BeginInit();
            ((System.ComponentModel.ISupportInitialize)(this.unitCostTxt)).BeginInit();
            this.SuspendLayout();
            // 
            // label1
            // 
            this.label1.AutoSize = true;
            this.label1.Font = new System.Drawing.Font("Microsoft Sans Serif", 12F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.label1.Location = new System.Drawing.Point(277, 96);
            this.label1.Name = "label1";
            this.label1.Size = new System.Drawing.Size(265, 37);
            this.label1.TabIndex = 1;
            this.label1.Text = "Set Product Price";
            // 
            // label2
            // 
            this.label2.AutoSize = true;
            this.label2.Location = new System.Drawing.Point(135, 180);
            this.label2.Name = "label2";
            this.label2.Size = new System.Drawing.Size(143, 25);
            this.label2.TabIndex = 4;
            this.label2.Text = "Product Code";
            // 
            // productCodeTxt
            // 
            this.productCodeTxt.Location = new System.Drawing.Point(284, 177);
            this.productCodeTxt.Name = "productCodeTxt";
            this.productCodeTxt.Size = new System.Drawing.Size(434, 31);
            this.productCodeTxt.TabIndex = 3;
            // 
            // unitPriceTxt
            // 
            this.unitPriceTxt.DecimalPlaces = 2;
            this.unitPriceTxt.Location = new System.Drawing.Point(284, 298);
            this.unitPriceTxt.Maximum = new decimal(new int[] {
            1000000,
            0,
            0,
            0});
            this.unitPriceTxt.Name = "unitPriceTxt";
            this.unitPriceTxt.Size = new System.Drawing.Size(434, 31);
            this.unitPriceTxt.TabIndex = 24;
            // 
            // unitCostTxt
            // 
            this.unitCostTxt.DecimalPlaces = 2;
            this.unitCostTxt.Location = new System.Drawing.Point(284, 237);
            this.unitCostTxt.Maximum = new decimal(new int[] {
            1000000,
            0,
            0,
            0});
            this.unitCostTxt.Name = "unitCostTxt";
            this.unitCostTxt.Size = new System.Drawing.Size(434, 31);
            this.unitCostTxt.TabIndex = 23;
            // 
            // label5
            // 
            this.label5.AutoSize = true;
            this.label5.Location = new System.Drawing.Point(178, 239);
            this.label5.Name = "label5";
            this.label5.Size = new System.Drawing.Size(100, 25);
            this.label5.TabIndex = 22;
            this.label5.Text = "Unit Cost";
            // 
            // label4
            // 
            this.label4.AutoSize = true;
            this.label4.Location = new System.Drawing.Point(173, 300);
            this.label4.Name = "label4";
            this.label4.Size = new System.Drawing.Size(105, 25);
            this.label4.TabIndex = 21;
            this.label4.Text = "Unit Price";
            // 
            // saveBtn
            // 
            this.saveBtn.Location = new System.Drawing.Point(318, 386);
            this.saveBtn.Name = "saveBtn";
            this.saveBtn.Size = new System.Drawing.Size(188, 57);
            this.saveBtn.TabIndex = 25;
            this.saveBtn.Text = "Save";
            this.saveBtn.UseVisualStyleBackColor = true;
            this.saveBtn.Click += new System.EventHandler(this.saveBtn_Click);
            // 
            // SetProductPrice
            // 
            this.AutoScaleDimensions = new System.Drawing.SizeF(12F, 25F);
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
            this.ClientSize = new System.Drawing.Size(824, 550);
            this.Controls.Add(this.saveBtn);
            this.Controls.Add(this.unitPriceTxt);
            this.Controls.Add(this.unitCostTxt);
            this.Controls.Add(this.label5);
            this.Controls.Add(this.label4);
            this.Controls.Add(this.label2);
            this.Controls.Add(this.productCodeTxt);
            this.Controls.Add(this.label1);
            this.Name = "SetProductPrice";
            this.Text = "SetProductPrice";
            ((System.ComponentModel.ISupportInitialize)(this.unitPriceTxt)).EndInit();
            ((System.ComponentModel.ISupportInitialize)(this.unitCostTxt)).EndInit();
            this.ResumeLayout(false);
            this.PerformLayout();

        }

        #endregion

        private System.Windows.Forms.Label label1;
        private System.Windows.Forms.Label label2;
        private System.Windows.Forms.TextBox productCodeTxt;
        private System.Windows.Forms.NumericUpDown unitPriceTxt;
        private System.Windows.Forms.NumericUpDown unitCostTxt;
        private System.Windows.Forms.Label label5;
        private System.Windows.Forms.Label label4;
        private System.Windows.Forms.Button saveBtn;
    }
}