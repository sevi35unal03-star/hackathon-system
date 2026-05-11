namespace hackathonveinovasyongrup20
{
    partial class banner2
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
            linklabel_yardım = new ReaLTaiizor.Controls.DungeonLinkLabel();
            linklabel_hakkimizda = new ReaLTaiizor.Controls.DungeonLinkLabel();
            btn_cikis = new ReaLTaiizor.Controls.NightButton();
            SuspendLayout();
            // 
            // parrotBanner1
            // 
            parrotBanner1.BackColor = Color.Transparent;
            parrotBanner1.BannerColor = Color.FromArgb(84, 0, 82);
            parrotBanner1.BorderColor = Color.White;
            parrotBanner1.ForeColor = Color.Wheat;
            parrotBanner1.Location = new Point(-19, 56);
            parrotBanner1.Name = "parrotBanner1";
            parrotBanner1.PixelOffsetType = System.Drawing.Drawing2D.PixelOffsetMode.HighQuality;
            parrotBanner1.Size = new Size(1015, 61);
            parrotBanner1.TabIndex = 0;
            parrotBanner1.TextRenderingType = System.Drawing.Text.TextRenderingHint.ClearTypeGridFit;
            // 
            // linklabel_yardım
            // 
            linklabel_yardım.ActiveLinkColor = Color.FromArgb(221, 72, 20);
            linklabel_yardım.AutoSize = true;
            linklabel_yardım.BackColor = Color.FromArgb(84, 0, 82);
            linklabel_yardım.Font = new Font("Segoe UI", 11F);
            linklabel_yardım.ForeColor = Color.White;
            linklabel_yardım.LinkBehavior = LinkBehavior.AlwaysUnderline;
            linklabel_yardım.LinkColor = Color.White;
            linklabel_yardım.Location = new Point(377, 70);
            linklabel_yardım.Name = "linklabel_yardım";
            linklabel_yardım.Size = new Size(70, 25);
            linklabel_yardım.TabIndex = 1;
            linklabel_yardım.TabStop = true;
            linklabel_yardım.Text = "Yardım";
            linklabel_yardım.VisitedLinkColor = Color.FromArgb(240, 119, 70);
            linklabel_yardım.LinkClicked += linklabel_yardım_LinkClicked;
            // 
            // linklabel_hakkimizda
            // 
            linklabel_hakkimizda.ActiveLinkColor = Color.FromArgb(221, 72, 20);
            linklabel_hakkimizda.AutoSize = true;
            linklabel_hakkimizda.BackColor = Color.FromArgb(84, 0, 82);
            linklabel_hakkimizda.Font = new Font("Segoe UI", 11F);
            linklabel_hakkimizda.LinkBehavior = LinkBehavior.AlwaysUnderline;
            linklabel_hakkimizda.LinkColor = Color.White;
            linklabel_hakkimizda.Location = new Point(472, 70);
            linklabel_hakkimizda.Name = "linklabel_hakkimizda";
            linklabel_hakkimizda.Size = new Size(109, 25);
            linklabel_hakkimizda.TabIndex = 2;
            linklabel_hakkimizda.TabStop = true;
            linklabel_hakkimizda.Text = "Hakkımızda";
            linklabel_hakkimizda.VisitedLinkColor = Color.FromArgb(240, 119, 70);
            linklabel_hakkimizda.LinkClicked += linklabel_hakkimizda_LinkClicked;
            // 
            // btn_cikis
            // 
            btn_cikis.BackColor = Color.Transparent;
            btn_cikis.DialogResult = DialogResult.None;
            btn_cikis.Font = new Font("Segoe UI", 10F);
            btn_cikis.ForeColor = Color.FromArgb(84, 0, 82);
            btn_cikis.HoverBackColor = Color.FromArgb(84, 0, 82);
            btn_cikis.HoverForeColor = Color.White;
            btn_cikis.InterpolationType = System.Drawing.Drawing2D.InterpolationMode.HighQualityBicubic;
            btn_cikis.Location = new Point(729, 3);
            btn_cikis.MinimumSize = new Size(144, 47);
            btn_cikis.Name = "btn_cikis";
            btn_cikis.NormalBackColor = Color.FromArgb(84, 0, 82);
            btn_cikis.PixelOffsetType = System.Drawing.Drawing2D.PixelOffsetMode.HighQuality;
            btn_cikis.PressedBackColor = Color.FromArgb(84, 0, 82);
            btn_cikis.PressedForeColor = Color.White;
            btn_cikis.Radius = 20;
            btn_cikis.Size = new Size(144, 47);
            btn_cikis.SmoothingType = System.Drawing.Drawing2D.SmoothingMode.AntiAlias;
            btn_cikis.TabIndex = 3;
            btn_cikis.Text = "Çıkış Yap";
            btn_cikis.Click += btn_cikis_Click;
            // 
            // banner2
            // 
            AutoScaleDimensions = new SizeF(8F, 20F);
            AutoScaleMode = AutoScaleMode.Font;
            Controls.Add(btn_cikis);
            Controls.Add(linklabel_hakkimizda);
            Controls.Add(linklabel_yardım);
            Controls.Add(parrotBanner1);
            Name = "banner2";
            Size = new Size(905, 107);
            ResumeLayout(false);
            PerformLayout();
        }

        #endregion

        private ReaLTaiizor.Controls.ParrotBanner parrotBanner1;
        private ReaLTaiizor.Controls.DungeonLinkLabel linklabel_yardım;
        private ReaLTaiizor.Controls.DungeonLinkLabel linklabel_hakkimizda;
        private ReaLTaiizor.Controls.NightButton btn_cikis;
    }
}