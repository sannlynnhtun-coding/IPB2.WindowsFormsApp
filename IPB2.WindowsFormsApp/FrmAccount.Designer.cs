namespace IPB2.WindowsFormsApp
{
    partial class FrmAccount
    {
        /// <summary>
        ///  Required designer variable.
        /// </summary>
        private System.ComponentModel.IContainer components = null;

        /// <summary>
        ///  Clean up any resources being used.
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
        ///  Required method for Designer support - do not modify
        ///  the contents of this method with the code editor.
        /// </summary>
        private void InitializeComponent()
        {
            btnSave = new Button();
            lblName = new Label();
            txtName = new TextBox();
            txtMobileNo = new TextBox();
            label1 = new Label();
            txtPassword = new TextBox();
            label2 = new Label();
            txtBalance = new TextBox();
            label3 = new Label();
            btnCancel = new Button();
            SuspendLayout();
            // 
            // btnSave
            // 
            btnSave.Location = new Point(83, 382);
            btnSave.Name = "btnSave";
            btnSave.Size = new Size(150, 46);
            btnSave.TabIndex = 0;
            btnSave.Text = "&Save";
            btnSave.UseVisualStyleBackColor = true;
            btnSave.Click += btnSave_Click;
            // 
            // lblName
            // 
            lblName.AutoSize = true;
            lblName.Location = new Point(83, 57);
            lblName.Name = "lblName";
            lblName.Size = new Size(78, 32);
            lblName.TabIndex = 1;
            lblName.Text = "Name";
            // 
            // txtName
            // 
            txtName.Location = new Point(83, 92);
            txtName.Name = "txtName";
            txtName.Size = new Size(358, 39);
            txtName.TabIndex = 2;
            // 
            // txtMobileNo
            // 
            txtMobileNo.Location = new Point(83, 169);
            txtMobileNo.Name = "txtMobileNo";
            txtMobileNo.Size = new Size(358, 39);
            txtMobileNo.TabIndex = 4;
            // 
            // label1
            // 
            label1.AutoSize = true;
            label1.Location = new Point(83, 134);
            label1.Name = "label1";
            label1.Size = new Size(128, 32);
            label1.TabIndex = 3;
            label1.Text = "Mobile No";
            // 
            // txtPassword
            // 
            txtPassword.Location = new Point(83, 246);
            txtPassword.Name = "txtPassword";
            txtPassword.Size = new Size(358, 39);
            txtPassword.TabIndex = 6;
            txtPassword.UseSystemPasswordChar = true;
            // 
            // label2
            // 
            label2.AutoSize = true;
            label2.Location = new Point(83, 211);
            label2.Name = "label2";
            label2.Size = new Size(111, 32);
            label2.TabIndex = 5;
            label2.Text = "Password";
            // 
            // txtBalance
            // 
            txtBalance.Location = new Point(83, 323);
            txtBalance.Name = "txtBalance";
            txtBalance.Size = new Size(358, 39);
            txtBalance.TabIndex = 8;
            txtBalance.TextAlign = HorizontalAlignment.Right;
            txtBalance.KeyPress += txtBalance_KeyPress;
            // 
            // label3
            // 
            label3.AutoSize = true;
            label3.Location = new Point(83, 288);
            label3.Name = "label3";
            label3.Size = new Size(96, 32);
            label3.TabIndex = 7;
            label3.Text = "Balance";
            // 
            // btnCancel
            // 
            btnCancel.Location = new Point(239, 382);
            btnCancel.Name = "btnCancel";
            btnCancel.Size = new Size(150, 46);
            btnCancel.TabIndex = 9;
            btnCancel.Text = "&Cancel";
            btnCancel.UseVisualStyleBackColor = true;
            btnCancel.Click += btnCancel_Click;
            // 
            // FrmAccount
            // 
            AutoScaleDimensions = new SizeF(13F, 32F);
            AutoScaleMode = AutoScaleMode.Font;
            ClientSize = new Size(548, 517);
            Controls.Add(btnCancel);
            Controls.Add(txtBalance);
            Controls.Add(label3);
            Controls.Add(txtPassword);
            Controls.Add(label2);
            Controls.Add(txtMobileNo);
            Controls.Add(label1);
            Controls.Add(txtName);
            Controls.Add(lblName);
            Controls.Add(btnSave);
            Name = "FrmAccount";
            StartPosition = FormStartPosition.CenterScreen;
            Text = "Account";
            ResumeLayout(false);
            PerformLayout();
        }

        #endregion

        private Button btnSave;
        private Label lblName;
        private TextBox txtName;
        private TextBox txtMobileNo;
        private Label label1;
        private TextBox txtPassword;
        private Label label2;
        private TextBox txtBalance;
        private Label label3;
        private Button btnCancel;
    }
}
