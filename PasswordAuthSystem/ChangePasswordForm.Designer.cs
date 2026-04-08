namespace PasswordAuthSystem
{
    partial class ChangePasswordForm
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
            label1 = new Label();
            txtOldPassword = new TextBox();
            label2 = new Label();
            txtNewPassword = new TextBox();
            label3 = new Label();
            txtConfirmPassword = new TextBox();
            label4 = new Label();
            btnChange = new Button();
            btnCancel = new Button();
            SuspendLayout();
            // 
            // label1
            // 
            label1.AutoSize = true;
            label1.Location = new Point(12, 47);
            label1.Name = "label1";
            label1.Size = new Size(117, 20);
            label1.TabIndex = 0;
            label1.Text = "Старий пароль:";
            // 
            // txtOldPassword
            // 
            txtOldPassword.Location = new Point(12, 70);
            txtOldPassword.Name = "txtOldPassword";
            txtOldPassword.Size = new Size(220, 27);
            txtOldPassword.TabIndex = 1;
            // 
            // label2
            // 
            label2.AutoSize = true;
            label2.Location = new Point(12, 100);
            label2.Name = "label2";
            label2.Size = new Size(113, 20);
            label2.TabIndex = 2;
            label2.Text = "Новий пароль:";
            // 
            // txtNewPassword
            // 
            txtNewPassword.Location = new Point(12, 123);
            txtNewPassword.Name = "txtNewPassword";
            txtNewPassword.Size = new Size(220, 27);
            txtNewPassword.TabIndex = 3;
            // 
            // label3
            // 
            label3.AutoSize = true;
            label3.Location = new Point(12, 153);
            label3.Name = "label3";
            label3.Size = new Size(119, 20);
            label3.TabIndex = 4;
            label3.Text = "Підтвердження:";
            // 
            // txtConfirmPassword
            // 
            txtConfirmPassword.Location = new Point(12, 176);
            txtConfirmPassword.Name = "txtConfirmPassword";
            txtConfirmPassword.Size = new Size(220, 27);
            txtConfirmPassword.TabIndex = 5;
            // 
            // label4
            // 
            label4.AutoSize = true;
            label4.ForeColor = SystemColors.MenuHighlight;
            label4.Location = new Point(12, 216);
            label4.Name = "label4";
            label4.Size = new Size(365, 20);
            label4.TabIndex = 6;
            label4.Text = "Вимоги: рядкові/прописні букви + розділові знаки";
            // 
            // btnChange
            // 
            btnChange.Location = new Point(12, 251);
            btnChange.Name = "btnChange";
            btnChange.Size = new Size(120, 35);
            btnChange.TabIndex = 7;
            btnChange.Text = "Змінити";
            btnChange.UseVisualStyleBackColor = true;
            btnChange.Click += new System.EventHandler(this.btnChange_Click);
            // 
            // btnCancel
            // 
            btnCancel.Location = new Point(162, 254);
            btnCancel.Name = "btnCancel";
            btnCancel.Size = new Size(120, 35);
            btnCancel.TabIndex = 8;
            btnCancel.Text = "Скасувати";
            btnCancel.UseVisualStyleBackColor = true;
            btnCancel.Click += new System.EventHandler(this.btnCancel_Click);
            // 
            // ChangePasswordForm
            // 
            AutoScaleDimensions = new SizeF(8F, 20F);
            AutoScaleMode = AutoScaleMode.Font;
            ClientSize = new Size(432, 303);
            Controls.Add(btnCancel);
            Controls.Add(btnChange);
            Controls.Add(label4);
            Controls.Add(txtConfirmPassword);
            Controls.Add(label3);
            Controls.Add(txtNewPassword);
            Controls.Add(label2);
            Controls.Add(txtOldPassword);
            Controls.Add(label1);
            Name = "ChangePasswordForm";
            StartPosition = FormStartPosition.CenterScreen;
            Text = "Зміна пароля";
            ResumeLayout(false);
            PerformLayout();
        }

        #endregion

        private Label label1;
        private TextBox txtOldPassword;
        private Label label2;
        private TextBox txtNewPassword;
        private Label label3;
        private TextBox txtConfirmPassword;
        private Label label4;
        private Button btnChange;
        private Button btnCancel;
    }
}