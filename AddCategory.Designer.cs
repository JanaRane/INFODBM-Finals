namespace INFODBM_Finals
{
    partial class AddCategory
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
            this.object_997cc333_4107_41bf_a460_3a93248f4189 = new System.Windows.Forms.Form();
            this.BUTNSAVE = new System.Windows.Forms.Button();
            this.label2 = new System.Windows.Forms.Label();
            this.textCategoryAdd = new System.Windows.Forms.TextBox();
            this.SuspendLayout();
            // 
            // object_997cc333_4107_41bf_a460_3a93248f4189
            // 
            this.object_997cc333_4107_41bf_a460_3a93248f4189.BackColor = System.Drawing.SystemColors.Control;
            this.object_997cc333_4107_41bf_a460_3a93248f4189.ClientSize = new System.Drawing.Size(305, 70);
            this.object_997cc333_4107_41bf_a460_3a93248f4189.Location = new System.Drawing.Point(15, 15);
            this.object_997cc333_4107_41bf_a460_3a93248f4189.Name = "object_997cc333_4107_41bf_a460_3a93248f4189";
            this.object_997cc333_4107_41bf_a460_3a93248f4189.Visible = false;
            // 
            // BUTNSAVE
            // 
            this.BUTNSAVE.Location = new System.Drawing.Point(15, 32);
            this.BUTNSAVE.Name = "BUTNSAVE";
            this.BUTNSAVE.Size = new System.Drawing.Size(122, 25);
            this.BUTNSAVE.TabIndex = 0;
            this.BUTNSAVE.Text = "Save";
            this.BUTNSAVE.UseVisualStyleBackColor = true;
            this.BUTNSAVE.Click += new System.EventHandler(this.BUTNSAVE_Click);
            // 
            // label2
            // 
            this.label2.AutoSize = true;
            this.label2.Location = new System.Drawing.Point(12, 9);
            this.label2.Name = "label2";
            this.label2.Size = new System.Drawing.Size(80, 13);
            this.label2.TabIndex = 1;
            this.label2.Text = "Category Name";
            // 
            // textCategoryAdd
            // 
            this.textCategoryAdd.Location = new System.Drawing.Point(98, 6);
            this.textCategoryAdd.Name = "textCategoryAdd";
            this.textCategoryAdd.Size = new System.Drawing.Size(171, 20);
            this.textCategoryAdd.TabIndex = 2;
            // 
            // AddCategory
            // 
            this.ClientSize = new System.Drawing.Size(279, 64);
            this.Controls.Add(this.textCategoryAdd);
            this.Controls.Add(this.label2);
            this.Controls.Add(this.BUTNSAVE);
            this.Name = "AddCategory";
            this.Text = "Add Category";
            this.ResumeLayout(false);
            this.PerformLayout();

        }

        #endregion

        private System.Windows.Forms.Label label1;
        private System.Windows.Forms.TextBox txtCategoryName;
        private System.Windows.Forms.Button btnSave;
        private System.Windows.Forms.Form object_997cc333_4107_41bf_a460_3a93248f4189;
        private System.Windows.Forms.Button BUTNSAVE;
        private System.Windows.Forms.Label label2;
        private System.Windows.Forms.TextBox textCategoryAdd;
    }
}