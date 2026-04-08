namespace PasswordAuthSystem
{
    partial class AdminForm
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
            listBoxUsers = new ListBox();
            btnAddUser = new Button();
            btnBlockUser = new Button();
            btnToggleRestrictions = new Button();
            btnChangePassword = new Button();
            btnExit = new Button();
            menuStrip1 = new MenuStrip();
            довідкаToolStripMenuItem = new ToolStripMenuItem();
            aboutToolStripMenuItem = new ToolStripMenuItem();
            menuStrip1.SuspendLayout();
            SuspendLayout();
            // 
            // label1
            // 
            label1.AutoSize = true;
            label1.Location = new Point(12, 52);
            label1.Name = "label1";
            label1.Size = new Size(156, 20);
            label1.TabIndex = 0;
            label1.Text = "Список користувачів:";
            // 
            // listBoxUsers
            // 
            listBoxUsers.FormattingEnabled = true;
            listBoxUsers.Location = new Point(12, 75);
            listBoxUsers.Name = "listBoxUsers";
            listBoxUsers.Size = new Size(350, 284);
            listBoxUsers.TabIndex = 1;
            // 
            // btnAddUser
            // 
            btnAddUser.Location = new Point(4, 365);
            btnAddUser.Name = "btnAddUser";
            btnAddUser.Size = new Size(170, 35);
            btnAddUser.TabIndex = 2;
            btnAddUser.Text = "Додати користувача";
            btnAddUser.UseVisualStyleBackColor = true;
            btnAddUser.Click += new System.EventHandler(this.btnAddUser_Click);
            // 
            // btnBlockUser
            // 
            btnBlockUser.Location = new Point(4, 406);
            btnBlockUser.Name = "btnBlockUser";
            btnBlockUser.Size = new Size(170, 35);
            btnBlockUser.TabIndex = 3;
            btnBlockUser.Text = "Блокувати/Розблокувати";
            btnBlockUser.UseVisualStyleBackColor = true;
            btnBlockUser.Click += new System.EventHandler(this.btnBlockUser_Click);
            // 
            // btnToggleRestrictions
            // 
            btnToggleRestrictions.Location = new Point(192, 368);
            btnToggleRestrictions.Name = "btnToggleRestrictions";
            btnToggleRestrictions.Size = new Size(170, 35);
            btnToggleRestrictions.TabIndex = 4;
            btnToggleRestrictions.Text = "Обмеження пароля";
            btnToggleRestrictions.UseVisualStyleBackColor = true;
            btnToggleRestrictions.Click += new System.EventHandler(this.btnToggleRestrictions_Click);
            // 
            // btnChangePassword
            // 
            btnChangePassword.Location = new Point(192, 406);
            btnChangePassword.Name = "btnChangePassword";
            btnChangePassword.Size = new Size(170, 35);
            btnChangePassword.TabIndex = 5;
            btnChangePassword.Text = "Змінити пароль";
            btnChangePassword.UseVisualStyleBackColor = true;
            btnChangePassword.Click += new System.EventHandler(this.btnChangePassword_Click);
            // 
            // btnExit
            // 
            btnExit.Location = new Point(400, 406);
            btnExit.Name = "btnExit";
            btnExit.Size = new Size(170, 35);
            btnExit.TabIndex = 6;
            btnExit.Text = "Вихід";
            btnExit.UseVisualStyleBackColor = true;
            btnExit.Click += new System.EventHandler(this.btnExit_Click);
            // 
            // menuStrip1
            // 
            menuStrip1.ImageScalingSize = new Size(20, 20);
            menuStrip1.Items.AddRange(new ToolStripItem[] { довідкаToolStripMenuItem });
            menuStrip1.Location = new Point(0, 0);
            menuStrip1.Name = "menuStrip1";
            menuStrip1.Size = new Size(582, 28);
            menuStrip1.TabIndex = 7;
            menuStrip1.Text = "menuStrip1";
            // 
            // довідкаToolStripMenuItem
            // 
            довідкаToolStripMenuItem.DropDownItems.AddRange(new ToolStripItem[] { aboutToolStripMenuItem });
            довідкаToolStripMenuItem.Name = "довідкаToolStripMenuItem";
            довідкаToolStripMenuItem.Size = new Size(77, 24);
            довідкаToolStripMenuItem.Text = "Довідка";
            // 
            // aboutToolStripMenuItem
            // 
            aboutToolStripMenuItem.Name = "aboutToolStripMenuItem";
            aboutToolStripMenuItem.Size = new Size(224, 26);
            aboutToolStripMenuItem.Text = "Про програму";
            aboutToolStripMenuItem.Click += new System.EventHandler(this.aboutToolStripMenuItem_Click);
            // 
            // AdminForm
            // 
            AutoScaleDimensions = new SizeF(8F, 20F);
            AutoScaleMode = AutoScaleMode.Font;
            ClientSize = new Size(582, 453);
            Controls.Add(btnExit);
            Controls.Add(btnChangePassword);
            Controls.Add(btnToggleRestrictions);
            Controls.Add(btnBlockUser);
            Controls.Add(btnAddUser);
            Controls.Add(listBoxUsers);
            Controls.Add(label1);
            Controls.Add(menuStrip1);
            MainMenuStrip = menuStrip1;
            Name = "AdminForm";
            StartPosition = FormStartPosition.CenterScreen;
            Text = "Панель адміністратора";
            menuStrip1.ResumeLayout(false);
            menuStrip1.PerformLayout();
            ResumeLayout(false);
            PerformLayout();
        }

        #endregion

        private Label label1;
        private ListBox listBoxUsers;
        private Button btnAddUser;
        private Button btnBlockUser;
        private Button btnToggleRestrictions;
        private Button btnChangePassword;
        private Button btnExit;
        private MenuStrip menuStrip1;
        private ToolStripMenuItem довідкаToolStripMenuItem;
        internal ToolStripMenuItem aboutToolStripMenuItem;
        private ToolStripMenuItem проПрограмуToolStripMenuItem;


    }
}