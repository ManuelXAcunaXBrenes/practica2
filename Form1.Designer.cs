namespace practica2
{
    partial class Form1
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
            System.ComponentModel.ComponentResourceManager resources = new System.ComponentModel.ComponentResourceManager(typeof(Form1));
            groupBox1 = new GroupBox();
            cmb_country = new ComboBox();
            label3 = new Label();
            txt_password = new TextBox();
            txt_name = new TextBox();
            btn_login = new Button();
            label1 = new Label();
            label2 = new Label();
            pictureBox1 = new PictureBox();
            groupBox1.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)pictureBox1).BeginInit();
            SuspendLayout();
            // 
            // groupBox1
            // 
            groupBox1.BackColor = Color.White;
            groupBox1.Controls.Add(cmb_country);
            groupBox1.Controls.Add(label3);
            groupBox1.Controls.Add(txt_password);
            groupBox1.Controls.Add(txt_name);
            groupBox1.Controls.Add(btn_login);
            groupBox1.Location = new Point(128, 129);
            groupBox1.Name = "groupBox1";
            groupBox1.Size = new Size(351, 371);
            groupBox1.TabIndex = 0;
            groupBox1.TabStop = false;
            groupBox1.Text = "USUARIO";
            // 
            // cmb_country
            // 
            cmb_country.FormattingEnabled = true;
            cmb_country.Items.AddRange(new object[] { "MEXICO", "COSTA RICA", "NICARAGUA", "PANAMA", "EL SALVADOR", "HONDURAS", "BELICE" });
            cmb_country.Location = new Point(34, 241);
            cmb_country.Name = "cmb_country";
            cmb_country.Size = new Size(122, 23);
            cmb_country.TabIndex = 5;
            // 
            // label3
            // 
            label3.AutoSize = true;
            label3.Location = new Point(34, 211);
            label3.Name = "label3";
            label3.Size = new Size(99, 15);
            label3.TabIndex = 3;
            label3.Text = "Seleccione el país";
            // 
            // txt_password
            // 
            txt_password.BackColor = SystemColors.ControlLightLight;
            txt_password.BorderStyle = BorderStyle.FixedSingle;
            txt_password.CharacterCasing = CharacterCasing.Upper;
            txt_password.Font = new Font("Segoe UI", 14.25F, FontStyle.Regular, GraphicsUnit.Point, 0);
            txt_password.Location = new Point(34, 147);
            txt_password.MinimumSize = new Size(0, 50);
            txt_password.Name = "txt_password";
            txt_password.Size = new Size(282, 50);
            txt_password.TabIndex = 2;
            // 
            // txt_name
            // 
            txt_name.BackColor = SystemColors.HighlightText;
            txt_name.BorderStyle = BorderStyle.FixedSingle;
            txt_name.CharacterCasing = CharacterCasing.Upper;
            txt_name.Font = new Font("Segoe UI", 14.25F, FontStyle.Regular, GraphicsUnit.Point, 0);
            txt_name.Location = new Point(34, 68);
            txt_name.MinimumSize = new Size(0, 50);
            txt_name.Name = "txt_name";
            txt_name.Size = new Size(282, 50);
            txt_name.TabIndex = 1;
            // 
            // btn_login
            // 
            btn_login.BackColor = Color.FromArgb(255, 128, 0);
            btn_login.Font = new Font("Segoe UI", 12F, FontStyle.Bold, GraphicsUnit.Point, 0);
            btn_login.Location = new Point(34, 283);
            btn_login.Name = "btn_login";
            btn_login.Size = new Size(282, 59);
            btn_login.TabIndex = 0;
            btn_login.Text = "LOGIN";
            btn_login.UseVisualStyleBackColor = false;
            btn_login.Click += btn_login_Click;
            // 
            // label1
            // 
            label1.AutoSize = true;
            label1.Font = new Font("Segoe UI", 14.25F, FontStyle.Bold | FontStyle.Italic, GraphicsUnit.Point, 0);
            label1.Location = new Point(278, 42);
            label1.Name = "label1";
            label1.Size = new Size(91, 25);
            label1.TabIndex = 1;
            label1.Text = "MANUEL";
            // 
            // label2
            // 
            label2.AutoSize = true;
            label2.Font = new Font("Segoe UI", 18F, FontStyle.Bold | FontStyle.Italic, GraphicsUnit.Point, 0);
            label2.ForeColor = Color.FromArgb(255, 128, 0);
            label2.Location = new Point(278, 67);
            label2.Name = "label2";
            label2.Size = new Size(195, 32);
            label2.TabIndex = 2;
            label2.Text = "ACUÑA BRENES";
            // 
            // pictureBox1
            // 
            pictureBox1.Image = (Image)resources.GetObject("pictureBox1.Image");
            pictureBox1.Location = new Point(162, 18);
            pictureBox1.Name = "pictureBox1";
            pictureBox1.Size = new Size(110, 93);
            pictureBox1.SizeMode = PictureBoxSizeMode.CenterImage;
            pictureBox1.TabIndex = 3;
            pictureBox1.TabStop = false;
            // 
            // Form1
            // 
            AutoScaleDimensions = new SizeF(7F, 15F);
            AutoScaleMode = AutoScaleMode.Font;
            ClientSize = new Size(623, 530);
            Controls.Add(pictureBox1);
            Controls.Add(label2);
            Controls.Add(label1);
            Controls.Add(groupBox1);
            Name = "Form1";
            Text = "Form1";
            groupBox1.ResumeLayout(false);
            groupBox1.PerformLayout();
            ((System.ComponentModel.ISupportInitialize)pictureBox1).EndInit();
            ResumeLayout(false);
            PerformLayout();
        }

        #endregion

        private GroupBox groupBox1;
        private TextBox txt_password;
        private TextBox txt_name;
        private Button btn_login;
        private Label label1;
        private Label label2;
        private PictureBox pictureBox1;
        private Label label3;
        private ComboBox cmb_country;
    }
}
