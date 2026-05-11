namespace hackathonveinovasyongrup20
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
            label2 = new Label();
            foreverButton1 = new ReaLTaiizor.Controls.ForeverButton();
            crownLabel1 = new ReaLTaiizor.Controls.CrownLabel();
            crownLabel2 = new ReaLTaiizor.Controls.CrownLabel();
            dunsifretxt = new ReaLTaiizor.Controls.DungeonTextBox();
            dungeonLabel1 = new ReaLTaiizor.Controls.DungeonLabel();
            SuspendLayout();
            // 
            // label2
            // 
            label2.AutoSize = true;
            label2.Font = new Font("Arial", 12F, FontStyle.Bold);
            label2.ForeColor = Color.FromArgb(1, 68, 140);
            label2.Location = new Point(91, 237);
            label2.Name = "label2";
            label2.Size = new Size(0, 24);
            label2.TabIndex = 1;
            // 
            // foreverButton1
            // 
            foreverButton1.BackColor = Color.FromArgb(84, 0, 82);
            foreverButton1.BaseColor = Color.FromArgb(0, 8, 61, 148);
            foreverButton1.Font = new Font("Segoe UI", 12F);
            foreverButton1.Location = new Point(154, 331);
            foreverButton1.Name = "foreverButton1";
            foreverButton1.Rounded = false;
            foreverButton1.Size = new Size(150, 50);
            foreverButton1.TabIndex = 5;
            foreverButton1.Text = "Giriş Yap";
            foreverButton1.TextColor = Color.FromArgb(243, 243, 243);
            foreverButton1.Click += foreverButton1_Click;
            // 
            // crownLabel1
            // 
            crownLabel1.AutoSize = true;
            crownLabel1.Font = new Font("Arial", 12F, FontStyle.Bold, GraphicsUnit.Point, 162);
            crownLabel1.ForeColor = Color.FromArgb(1, 68, 140);
            crownLabel1.Location = new Point(91, 139);
            crownLabel1.Name = "crownLabel1";
            crownLabel1.Size = new Size(61, 24);
            crownLabel1.TabIndex = 6;
            crownLabel1.Text = "Mail :";
            // 
            // crownLabel2
            // 
            crownLabel2.AutoSize = true;
            crownLabel2.Font = new Font("Arial", 12F, FontStyle.Bold, GraphicsUnit.Point, 162);
            crownLabel2.ForeColor = Color.FromArgb(1, 68, 140);
            crownLabel2.Location = new Point(97, 233);
            crownLabel2.Name = "crownLabel2";
            crownLabel2.Size = new Size(67, 24);
            crownLabel2.TabIndex = 7;
            crownLabel2.Text = "Şifre :";
            // 
            // dunsifretxt
            // 
            dunsifretxt.BackColor = Color.Transparent;
            dunsifretxt.BorderColor = Color.FromArgb(180, 180, 180);
            dunsifretxt.EdgeColor = Color.White;
            dunsifretxt.Font = new Font("Tahoma", 11F);
            dunsifretxt.ForeColor = Color.Purple;
            dunsifretxt.Location = new Point(219, 228);
            dunsifretxt.MaxLength = 32767;
            dunsifretxt.Multiline = false;
            dunsifretxt.Name = "dunsifretxt";
            dunsifretxt.ReadOnly = false;
            dunsifretxt.Size = new Size(169, 33);
            dunsifretxt.TabIndex = 11;
            dunsifretxt.TextAlignment = HorizontalAlignment.Left;
            dunsifretxt.UseSystemPasswordChar = false;
            // 
            // dungeonLabel1
            // 
            dungeonLabel1.AutoSize = true;
            dungeonLabel1.BackColor = Color.Transparent;
            dungeonLabel1.Font = new Font("Segoe UI", 11F);
            dungeonLabel1.ForeColor = Color.Purple;
            dungeonLabel1.Location = new Point(219, 138);
            dungeonLabel1.Name = "dungeonLabel1";
            dungeonLabel1.Size = new Size(170, 25);
            dungeonLabel1.TabIndex = 12;
            dungeonLabel1.Text = "admin@gmail.com";
            dungeonLabel1.Click += dungeonLabel1_Click;
            // 
            // Form1
            // 
            AutoScaleDimensions = new SizeF(8F, 20F);
            AutoScaleMode = AutoScaleMode.Font;
            BackgroundImageLayout = ImageLayout.None;
            ClientSize = new Size(533, 519);
            Controls.Add(crownLabel1);
            Controls.Add(dungeonLabel1);
            Controls.Add(dunsifretxt);
            Controls.Add(crownLabel2);
            Controls.Add(foreverButton1);
            Controls.Add(label2);
            FormBorderStyle = FormBorderStyle.SizableToolWindow;
            Name = "Form1";
            Text = "GİRİŞ SAYFASI";
            Load += Form1_Load;
            ResumeLayout(false);
            PerformLayout();
        }

        #endregion
        private Label label2;
        private ReaLTaiizor.Controls.ForeverButton foreverButton1;
        private ReaLTaiizor.Controls.CrownLabel crownLabel1;
        private ReaLTaiizor.Controls.CrownLabel crownLabel2;
        private ReaLTaiizor.Controls.DungeonTextBox dunsifretxt;
        private ReaLTaiizor.Controls.DungeonLabel dungeonLabel1;
    }
}
