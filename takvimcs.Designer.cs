namespace hackathonveinovasyongrup20
{
    partial class takvimcs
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
            navbar1 = new navbar();
            banner21 = new banner2();
            üst1 = new üst();
            monthCalendar1 = new MonthCalendar();
            listBox1 = new ListBox();
            parrotGradientPanel1 = new ReaLTaiizor.Controls.ParrotGradientPanel();
            parrotGradientPanel1.SuspendLayout();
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
            banner21.Location = new Point(172, 655);
            banner21.Name = "banner21";
            banner21.Size = new Size(1131, 117);
            banner21.TabIndex = 1;
            // 
            // üst1
            // 
            üst1.ForeColor = Color.FromArgb(1, 68, 140);
            üst1.Location = new Point(172, 0);
            üst1.Name = "üst1";
            üst1.Size = new Size(1142, 53);
            üst1.TabIndex = 2;
            // 
            // monthCalendar1
            // 
            monthCalendar1.CalendarDimensions = new Size(1, 2);
            monthCalendar1.Location = new Point(426, 73);
            monthCalendar1.Name = "monthCalendar1";
            monthCalendar1.TabIndex = 3;
            monthCalendar1.DateChanged += monthCalendar1_DateChanged;
            // 
            // listBox1
            // 
            listBox1.DrawMode = DrawMode.OwnerDrawFixed;
            listBox1.FormattingEnabled = true;
            listBox1.ItemHeight = 22;
            listBox1.Items.AddRange(new object[] { "(Burada Kayıtlı/ ", "eklenmiş", "Hackathonlar listelenir.)" });
            listBox1.Location = new Point(100, 73);
            listBox1.Name = "listBox1";
            listBox1.Size = new Size(262, 400);
            listBox1.TabIndex = 69;
            listBox1.DrawItem += listBox1_DrawItem;
            listBox1.SelectedIndexChanged += listBox1_SelectedIndexChanged;
            // 
            // parrotGradientPanel1
            // 
            parrotGradientPanel1.BottomLeft = Color.FromArgb(255, 192, 255);
            parrotGradientPanel1.BottomRight = Color.White;
            parrotGradientPanel1.CompositingQualityType = System.Drawing.Drawing2D.CompositingQuality.HighQuality;
            parrotGradientPanel1.Controls.Add(listBox1);
            parrotGradientPanel1.Controls.Add(monthCalendar1);
            parrotGradientPanel1.InterpolationType = System.Drawing.Drawing2D.InterpolationMode.HighQualityBilinear;
            parrotGradientPanel1.Location = new Point(237, 81);
            parrotGradientPanel1.Name = "parrotGradientPanel1";
            parrotGradientPanel1.PixelOffsetType = System.Drawing.Drawing2D.PixelOffsetMode.HighQuality;
            parrotGradientPanel1.PrimerColor = Color.White;
            parrotGradientPanel1.Size = new Size(800, 534);
            parrotGradientPanel1.SmoothingType = System.Drawing.Drawing2D.SmoothingMode.AntiAlias;
            parrotGradientPanel1.Style = ReaLTaiizor.Controls.ParrotGradientPanel.GradientStyle.Corners;
            parrotGradientPanel1.TabIndex = 94;
            parrotGradientPanel1.TextRenderingType = System.Drawing.Text.TextRenderingHint.ClearTypeGridFit;
            parrotGradientPanel1.TopLeft = Color.DeepSkyBlue;
            parrotGradientPanel1.TopRight = Color.Fuchsia;
            // 
            // takvimcs
            // 
            AutoScaleDimensions = new SizeF(8F, 20F);
            AutoScaleMode = AutoScaleMode.Font;
            ClientSize = new Size(1103, 758);
            Controls.Add(parrotGradientPanel1);
            Controls.Add(üst1);
            Controls.Add(banner21);
            Controls.Add(navbar1);
            Name = "takvimcs";
            Text = "takvimcs";
            Load += takvimcs_Load;
            parrotGradientPanel1.ResumeLayout(false);
            ResumeLayout(false);
        }

        #endregion

        private navbar navbar1;
        private banner2 banner21;
        private üst üst1;
        private MonthCalendar monthCalendar1;
        private ListBox listBox1;
        private ReaLTaiizor.Controls.ParrotGradientPanel parrotGradientPanel1;
    }
}