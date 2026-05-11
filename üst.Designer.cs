namespace hackathonveinovasyongrup20
{
    partial class üst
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
            parrotBanner1 = new ReaLTaiizor.Controls.ParrotBanner();
            parrotBanner2 = new ReaLTaiizor.Controls.ParrotBanner();
            btn_admin = new ReaLTaiizor.Controls.DreamButton();
            SuspendLayout();
            // 
            // parrotBanner1
            // 
            parrotBanner1.BackColor = Color.Transparent;
            parrotBanner1.BannerColor = Color.FromArgb(230, 71, 89);
            parrotBanner1.BorderColor = Color.White;
            parrotBanner1.ForeColor = Color.White;
            parrotBanner1.Location = new Point(365, 61);
            parrotBanner1.Name = "parrotBanner1";
            parrotBanner1.PixelOffsetType = System.Drawing.Drawing2D.PixelOffsetMode.HighQuality;
            parrotBanner1.Size = new Size(8, 8);
            parrotBanner1.TabIndex = 0;
            parrotBanner1.TextRenderingType = System.Drawing.Text.TextRenderingHint.ClearTypeGridFit;
            // 
            // parrotBanner2
            // 
            parrotBanner2.BackColor = Color.Transparent;
            parrotBanner2.BannerColor = Color.FromArgb(84, 0, 82);
            parrotBanner2.BorderColor = Color.White;
            parrotBanner2.ForeColor = Color.White;
            parrotBanner2.Location = new Point(-17, 0);
            parrotBanner2.Name = "parrotBanner2";
            parrotBanner2.PixelOffsetType = System.Drawing.Drawing2D.PixelOffsetMode.HighQuality;
            parrotBanner2.Size = new Size(992, 55);
            parrotBanner2.TabIndex = 1;
            parrotBanner2.TextRenderingType = System.Drawing.Text.TextRenderingHint.ClearTypeGridFit;
            // 
            // btn_admin
            // 
            btn_admin.BackColor = Color.FromArgb(84, 0, 82);
            btn_admin.ColorA = Color.FromArgb(84, 0, 82);
            btn_admin.ColorB = Color.FromArgb(84, 0, 82);
            btn_admin.ColorC = Color.FromArgb(84, 0, 82);
            btn_admin.ColorD = Color.FromArgb(84, 0, 82);
            btn_admin.ColorE = Color.FromArgb(84, 0, 82);
            btn_admin.ForeColor = Color.FromArgb(40, 218, 255);
            btn_admin.Location = new Point(737, -3);
            btn_admin.Name = "btn_admin";
            btn_admin.Size = new Size(150, 50);
            btn_admin.TabIndex = 3;
            btn_admin.Text = "Admin";
            btn_admin.UseVisualStyleBackColor = false;
            btn_admin.Click += btn_admin_Click;
            // 
            // üst
            // 
            AutoScaleDimensions = new SizeF(8F, 20F);
            AutoScaleMode = AutoScaleMode.Font;
            Controls.Add(btn_admin);
            Controls.Add(parrotBanner2);
            Controls.Add(parrotBanner1);
            ForeColor = Color.FromArgb(1, 68, 140);
            Name = "üst";
            Size = new Size(914, 50);
            ResumeLayout(false);
        }

        #endregion

        private ReaLTaiizor.Controls.ParrotBanner parrotBanner1;
        private ReaLTaiizor.Controls.ParrotBanner parrotBanner2;
        private ReaLTaiizor.Controls.DreamButton btn_admin;
    }
}