namespace INFODBM_Finals
{
    partial class EditPurchaseOrder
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
            this.orderDateTxt = new System.Windows.Forms.DateTimePicker();
            this.quantityTxt = new System.Windows.Forms.NumericUpDown();
            this.saveBtn = new System.Windows.Forms.Button();
            this.label9 = new System.Windows.Forms.Label();
            this.productTxt = new System.Windows.Forms.TextBox();
            this.label8 = new System.Windows.Forms.Label();
            this.label7 = new System.Windows.Forms.Label();
            this.label2 = new System.Windows.Forms.Label();
            this.supplierTxt = new System.Windows.Forms.TextBox();
            this.label1 = new System.Windows.Forms.Label();
            this.label3 = new System.Windows.Forms.Label();
            this.statusCbo = new System.Windows.Forms.ComboBox();
            ((System.ComponentModel.ISupportInitialize)(this.quantityTxt)).BeginInit();
            this.SuspendLayout();
            // 
            // orderDateTxt
            // 
            this.orderDateTxt.Location = new System.Drawing.Point(272, 381);
            this.orderDateTxt.Name = "orderDateTxt";
            this.orderDateTxt.Size = new System.Drawing.Size(434, 31);
            this.orderDateTxt.TabIndex = 50;
            // 
            // quantityTxt
            // 
            this.quantityTxt.Location = new System.Drawing.Point(272, 327);
            this.quantityTxt.Maximum = new decimal(new int[] {
            9999,
            0,
            0,
            0});
            this.quantityTxt.Name = "quantityTxt";
            this.quantityTxt.Size = new System.Drawing.Size(434, 31);
            this.quantityTxt.TabIndex = 49;
            // 
            // saveBtn
            // 
            this.saveBtn.Location = new System.Drawing.Point(308, 513);
            this.saveBtn.Name = "saveBtn";
            this.saveBtn.Size = new System.Drawing.Size(188, 57);
            this.saveBtn.TabIndex = 48;
            this.saveBtn.Text = "Save";
            this.saveBtn.UseVisualStyleBackColor = true;
            this.saveBtn.Click += new System.EventHandler(this.saveBtn_Click);
            // 
            // label9
            // 
            this.label9.AutoSize = true;
            this.label9.Location = new System.Drawing.Point(180, 267);
            this.label9.Name = "label9";
            this.label9.Size = new System.Drawing.Size(86, 25);
            this.label9.TabIndex = 47;
            this.label9.Text = "Product";
            // 
            // productTxt
            // 
            this.productTxt.Location = new System.Drawing.Point(272, 264);
            this.productTxt.Name = "productTxt";
            this.productTxt.Size = new System.Drawing.Size(434, 31);
            this.productTxt.TabIndex = 46;
            // 
            // label8
            // 
            this.label8.AutoSize = true;
            this.label8.Location = new System.Drawing.Point(174, 329);
            this.label8.Name = "label8";
            this.label8.Size = new System.Drawing.Size(92, 25);
            this.label8.TabIndex = 45;
            this.label8.Text = "Quantity";
            // 
            // label7
            // 
            this.label7.AutoSize = true;
            this.label7.Location = new System.Drawing.Point(149, 386);
            this.label7.Name = "label7";
            this.label7.Size = new System.Drawing.Size(117, 25);
            this.label7.TabIndex = 44;
            this.label7.Text = "Order Date";
            // 
            // label2
            // 
            this.label2.AutoSize = true;
            this.label2.Location = new System.Drawing.Point(175, 213);
            this.label2.Name = "label2";
            this.label2.Size = new System.Drawing.Size(91, 25);
            this.label2.TabIndex = 43;
            this.label2.Text = "Supplier";
            // 
            // supplierTxt
            // 
            this.supplierTxt.Location = new System.Drawing.Point(272, 210);
            this.supplierTxt.Name = "supplierTxt";
            this.supplierTxt.Size = new System.Drawing.Size(434, 31);
            this.supplierTxt.TabIndex = 42;
            // 
            // label1
            // 
            this.label1.AutoSize = true;
            this.label1.Font = new System.Drawing.Font("Microsoft Sans Serif", 12F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.label1.Location = new System.Drawing.Point(265, 108);
            this.label1.Name = "label1";
            this.label1.Size = new System.Drawing.Size(307, 37);
            this.label1.TabIndex = 41;
            this.label1.Text = "Edit Purchase Order";
            // 
            // label3
            // 
            this.label3.AutoSize = true;
            this.label3.Location = new System.Drawing.Point(180, 443);
            this.label3.Name = "label3";
            this.label3.Size = new System.Drawing.Size(73, 25);
            this.label3.TabIndex = 52;
            this.label3.Text = "Status";
            // 
            // statusCbo
            // 
            this.statusCbo.FormattingEnabled = true;
            this.statusCbo.Location = new System.Drawing.Point(272, 440);
            this.statusCbo.Name = "statusCbo";
            this.statusCbo.Size = new System.Drawing.Size(434, 33);
            this.statusCbo.TabIndex = 53;
            // 
            // EditPurchaseOrder
            // 
            this.AutoScaleDimensions = new System.Drawing.SizeF(12F, 25F);
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
            this.ClientSize = new System.Drawing.Size(852, 647);
            this.Controls.Add(this.statusCbo);
            this.Controls.Add(this.label3);
            this.Controls.Add(this.orderDateTxt);
            this.Controls.Add(this.quantityTxt);
            this.Controls.Add(this.saveBtn);
            this.Controls.Add(this.label9);
            this.Controls.Add(this.productTxt);
            this.Controls.Add(this.label8);
            this.Controls.Add(this.label7);
            this.Controls.Add(this.label2);
            this.Controls.Add(this.supplierTxt);
            this.Controls.Add(this.label1);
            this.Name = "EditPurchaseOrder";
            this.Text = "EditPurchaseOrder";
            ((System.ComponentModel.ISupportInitialize)(this.quantityTxt)).EndInit();
            this.ResumeLayout(false);
            this.PerformLayout();

        }

        #endregion

        private System.Windows.Forms.DateTimePicker orderDateTxt;
        private System.Windows.Forms.NumericUpDown quantityTxt;
        private System.Windows.Forms.Button saveBtn;
        private System.Windows.Forms.Label label9;
        private System.Windows.Forms.TextBox productTxt;
        private System.Windows.Forms.Label label8;
        private System.Windows.Forms.Label label7;
        private System.Windows.Forms.Label label2;
        private System.Windows.Forms.TextBox supplierTxt;
        private System.Windows.Forms.Label label1;
        private System.Windows.Forms.Label label3;
        private System.Windows.Forms.ComboBox statusCbo;
    }
}