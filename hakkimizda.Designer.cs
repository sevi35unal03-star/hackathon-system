namespace hackathonveinovasyongrup20
{
    partial class hakkimizda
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
            System.ComponentModel.ComponentResourceManager resources = new System.ComponentModel.ComponentResourceManager(typeof(hakkimizda));
            navbar1 = new navbar();
            banner21 = new banner2();
            üst1 = new üst();
            parrotGradientPanel2 = new ReaLTaiizor.Controls.ParrotGradientPanel();
            headerLabel2 = new ReaLTaiizor.Controls.HeaderLabel();
            foxLabel2 = new ReaLTaiizor.Controls.FoxLabel();
            parrotGradientPanel2.SuspendLayout();
            SuspendLayout();
            // 
            // navbar1
            // 
            navbar1.Location = new Point(0, 0);
            navbar1.Name = "navbar1";
            navbar1.Size = new Size(181, 962);
            navbar1.TabIndex = 0;
            // 
            // banner21
            // 
            banner21.Location = new Point(171, 649);
            banner21.Name = "banner21";
            banner21.Size = new Size(1131, 134);
            banner21.TabIndex = 1;
            // 
            // üst1
            // 
            üst1.ForeColor = Color.FromArgb(1, 68, 140);
            üst1.Location = new Point(160, 0);
            üst1.Name = "üst1";
            üst1.Size = new Size(1142, 62);
            üst1.TabIndex = 2;
            // 
            // parrotGradientPanel2
            // 
            parrotGradientPanel2.BottomLeft = Color.FromArgb(255, 192, 255);
            parrotGradientPanel2.BottomRight = Color.White;
            parrotGradientPanel2.CompositingQualityType = System.Drawing.Drawing2D.CompositingQuality.HighQuality;
            parrotGradientPanel2.Controls.Add(headerLabel2);
            parrotGradientPanel2.Controls.Add(foxLabel2);
            parrotGradientPanel2.InterpolationType = System.Drawing.Drawing2D.InterpolationMode.HighQualityBilinear;
            parrotGradientPanel2.Location = new Point(260, 120);
            parrotGradientPanel2.Name = "parrotGradientPanel2";
            parrotGradientPanel2.PixelOffsetType = System.Drawing.Drawing2D.PixelOffsetMode.HighQuality;
            parrotGradientPanel2.PrimerColor = Color.White;
            parrotGradientPanel2.Size = new Size(730, 409);
            parrotGradientPanel2.SmoothingType = System.Drawing.Drawing2D.SmoothingMode.AntiAlias;
            parrotGradientPanel2.Style = ReaLTaiizor.Controls.ParrotGradientPanel.GradientStyle.Corners;
            parrotGradientPanel2.TabIndex = 12;
            parrotGradientPanel2.TextRenderingType = System.Drawing.Text.TextRenderingHint.ClearTypeGridFit;
            parrotGradientPanel2.TopLeft = Color.DeepSkyBlue;
            parrotGradientPanel2.TopRight = Color.Fuchsia;
            // 
            // headerLabel2
            // 
            headerLabel2.AutoSize = true;
            headerLabel2.BackColor = Color.Transparent;
            headerLabel2.Font = new Font("Segoe Print", 10.8F, FontStyle.Bold, GraphicsUnit.Point, 0);
            headerLabel2.ForeColor = Color.FromArgb(255, 255, 255);
            headerLabel2.Location = new Point(51, 69);
            headerLabel2.Name = "headerLabel2";
            headerLabel2.Size = new Size(591, 279);
            headerLabel2.TabIndex = 5;
            headerLabel2.Text = resources.GetString("headerLabel2.Text");
            // 
            // foxLabel2
            // 
            foxLabel2.BackColor = Color.Transparent;
            foxLabel2.Font = new Font("Segoe UI", 10F, FontStyle.Bold);
            foxLabel2.ForeColor = Color.FromArgb(76, 88, 100);
            foxLabel2.Location = new Point(301, 29);
            foxLabel2.Name = "foxLabel2";
            foxLabel2.Size = new Size(107, 24);
            foxLabel2.TabIndex = 6;
            foxLabel2.Text = "Hakkmızda";
            foxLabel2.Click += foxLabel2_Click;
            // 
            // hakkimizda
            // 
            AutoScaleDimensions = new SizeF(8F, 20F);
            AutoScaleMode = AutoScaleMode.Font;
            ClientSize = new Size(1103, 758);
            Controls.Add(parrotGradientPanel2);
            Controls.Add(üst1);
            Controls.Add(banner21);
            Controls.Add(navbar1);
            Name = "hakkimizda";
            Text = "hakkimizda";
            Load += hakkimizda_Load;
            parrotGradientPanel2.ResumeLayout(false);
            parrotGradientPanel2.PerformLayout();
            ResumeLayout(false);
        }

        #endregion

        private navbar navbar1;
        private banner2 banner21;
        private üst üst1;
        private ReaLTaiizor.Controls.ParrotGradientPanel parrotGradientPanel2;
        private ReaLTaiizor.Controls.HeaderLabel headerLabel2;
        private ReaLTaiizor.Controls.FoxLabel foxLabel2;
    }
}