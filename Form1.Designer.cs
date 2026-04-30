namespace SimplePaint
{
    partial class fmAppName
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
            System.ComponentModel.ComponentResourceManager resources = new System.ComponentModel.ComponentResourceManager(typeof(fmAppName));
            lblAppName = new Label();
            picCanvas = new PictureBox();
            gbDiagram = new GroupBox();
            btnCircle = new Button();
            btnLine = new Button();
            btnRectangle = new Button();
            gbColor = new GroupBox();
            cmbColor = new ComboBox();
            gbLineWidth = new GroupBox();
            trbLineWidth = new TrackBar();
            btnOpenFile = new Button();
            btnSaveFile = new Button();
            panelCanvas = new Panel();
            btnZoomIn = new Button();
            btnZoomOut = new Button();
            ((System.ComponentModel.ISupportInitialize)picCanvas).BeginInit();
            gbDiagram.SuspendLayout();
            gbColor.SuspendLayout();
            gbLineWidth.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)trbLineWidth).BeginInit();
            panelCanvas.SuspendLayout();
            SuspendLayout();
            // 
            // lblAppName
            // 
            lblAppName.AutoSize = true;
            lblAppName.Font = new Font("맑은 고딕", 25.875F, FontStyle.Bold, GraphicsUnit.Point, 129);
            lblAppName.ForeColor = Color.FromArgb(0, 192, 0);
            lblAppName.Location = new Point(24, 9);
            lblAppName.Name = "lblAppName";
            lblAppName.Size = new Size(452, 92);
            lblAppName.TabIndex = 0;
            lblAppName.Text = "Simple Paint";
            // 
            // picCanvas
            // 
            picCanvas.BackColor = Color.White;
            picCanvas.BorderStyle = BorderStyle.FixedSingle;
            picCanvas.Location = new Point(0, 0);
            picCanvas.Name = "picCanvas";
            picCanvas.Size = new Size(1432, 595);
            picCanvas.SizeMode = PictureBoxSizeMode.StretchImage;
            picCanvas.TabIndex = 1;
            picCanvas.TabStop = false;
            picCanvas.Paint += picCanvas_Paint;
            picCanvas.MouseDown += picCanvas_MouseDown;
            picCanvas.MouseMove += picCanvas_MouseMove;
            picCanvas.MouseUp += picCanvas_MouseUp;
            // 
            // gbDiagram
            // 
            gbDiagram.Controls.Add(btnCircle);
            gbDiagram.Controls.Add(btnLine);
            gbDiagram.Controls.Add(btnRectangle);
            gbDiagram.Location = new Point(24, 130);
            gbDiagram.Name = "gbDiagram";
            gbDiagram.Size = new Size(431, 164);
            gbDiagram.TabIndex = 2;
            gbDiagram.TabStop = false;
            gbDiagram.Text = "도형 선택";
            gbDiagram.Enter += groupBox1_Enter;
            // 
            // btnCircle
            // 
            btnCircle.Image = Properties.Resources.KakaoTalk_20260430_100205471_01;
            btnCircle.ImageAlign = ContentAlignment.TopCenter;
            btnCircle.Location = new Point(281, 56);
            btnCircle.Name = "btnCircle";
            btnCircle.Size = new Size(125, 102);
            btnCircle.TabIndex = 6;
            btnCircle.Text = "원";
            btnCircle.TextAlign = ContentAlignment.BottomCenter;
            btnCircle.UseVisualStyleBackColor = true;
            btnCircle.Click += btnCircle_Click;
            // 
            // btnLine
            // 
            btnLine.Image = (Image)resources.GetObject("btnLine.Image");
            btnLine.ImageAlign = ContentAlignment.TopCenter;
            btnLine.Location = new Point(16, 56);
            btnLine.Name = "btnLine";
            btnLine.Size = new Size(119, 102);
            btnLine.TabIndex = 4;
            btnLine.Text = "직선";
            btnLine.TextAlign = ContentAlignment.BottomCenter;
            btnLine.UseVisualStyleBackColor = true;
            btnLine.Click += btnLine_Click;
            // 
            // btnRectangle
            // 
            btnRectangle.Image = (Image)resources.GetObject("btnRectangle.Image");
            btnRectangle.ImageAlign = ContentAlignment.TopCenter;
            btnRectangle.Location = new Point(151, 56);
            btnRectangle.Name = "btnRectangle";
            btnRectangle.Size = new Size(115, 102);
            btnRectangle.TabIndex = 5;
            btnRectangle.Text = "사각형";
            btnRectangle.TextAlign = ContentAlignment.BottomCenter;
            btnRectangle.UseVisualStyleBackColor = true;
            btnRectangle.Click += btnRectangle_Click;
            // 
            // gbColor
            // 
            gbColor.Controls.Add(cmbColor);
            gbColor.Location = new Point(480, 130);
            gbColor.Name = "gbColor";
            gbColor.Size = new Size(259, 164);
            gbColor.TabIndex = 3;
            gbColor.TabStop = false;
            gbColor.Text = "색 선택";
            // 
            // cmbColor
            // 
            cmbColor.FormattingEnabled = true;
            cmbColor.Items.AddRange(new object[] { "Black 검정", "Red 빨강", "Blue 파랑", "Green 녹색" });
            cmbColor.Location = new Point(26, 68);
            cmbColor.Name = "cmbColor";
            cmbColor.Size = new Size(209, 40);
            cmbColor.TabIndex = 7;
            cmbColor.SelectedIndexChanged += cmbColor_SelectedIndexChanged;
            // 
            // gbLineWidth
            // 
            gbLineWidth.Controls.Add(trbLineWidth);
            gbLineWidth.Location = new Point(765, 130);
            gbLineWidth.Name = "gbLineWidth";
            gbLineWidth.Size = new Size(323, 164);
            gbLineWidth.TabIndex = 3;
            gbLineWidth.TabStop = false;
            gbLineWidth.Text = "선 두께";
            // 
            // trbLineWidth
            // 
            trbLineWidth.Location = new Point(30, 68);
            trbLineWidth.Name = "trbLineWidth";
            trbLineWidth.Size = new Size(260, 90);
            trbLineWidth.TabIndex = 8;
            trbLineWidth.ValueChanged += trbLineWidth_ValueChanged;
            // 
            // btnOpenFile
            // 
            btnOpenFile.BackColor = Color.MediumSeaGreen;
            btnOpenFile.Font = new Font("맑은 고딕", 16.125F, FontStyle.Bold, GraphicsUnit.Point, 129);
            btnOpenFile.Location = new Point(1144, 174);
            btnOpenFile.Name = "btnOpenFile";
            btnOpenFile.Size = new Size(129, 114);
            btnOpenFile.TabIndex = 5;
            btnOpenFile.Text = "열기";
            btnOpenFile.UseVisualStyleBackColor = false;
            btnOpenFile.Click += btnOpenFile_Click;
            // 
            // btnSaveFile
            // 
            btnSaveFile.BackColor = Color.IndianRed;
            btnSaveFile.Font = new Font("맑은 고딕", 16.125F, FontStyle.Bold, GraphicsUnit.Point, 129);
            btnSaveFile.Location = new Point(1297, 174);
            btnSaveFile.Name = "btnSaveFile";
            btnSaveFile.Size = new Size(135, 114);
            btnSaveFile.TabIndex = 6;
            btnSaveFile.Text = "저장";
            btnSaveFile.UseVisualStyleBackColor = false;
            btnSaveFile.Click += btnSaveFile_Click;
            // 
            // panelCanvas
            // 
            panelCanvas.AutoScroll = true;
            panelCanvas.Controls.Add(picCanvas);
            panelCanvas.Location = new Point(24, 355);
            panelCanvas.Name = "panelCanvas";
            panelCanvas.Size = new Size(1432, 595);
            panelCanvas.TabIndex = 7;
            // 
            // btnZoomIn
            // 
            btnZoomIn.BackColor = Color.Silver;
            btnZoomIn.Location = new Point(1356, 300);
            btnZoomIn.Name = "btnZoomIn";
            btnZoomIn.Size = new Size(51, 49);
            btnZoomIn.TabIndex = 8;
            btnZoomIn.Text = "+";
            btnZoomIn.UseVisualStyleBackColor = false;
            btnZoomIn.Click += btnZoomIn_Click;
            // 
            // btnZoomOut
            // 
            btnZoomOut.BackColor = SystemColors.ButtonShadow;
            btnZoomOut.Location = new Point(1413, 300);
            btnZoomOut.Name = "btnZoomOut";
            btnZoomOut.Size = new Size(51, 49);
            btnZoomOut.TabIndex = 9;
            btnZoomOut.Text = "-";
            btnZoomOut.UseVisualStyleBackColor = false;
            btnZoomOut.Click += btnZoomOut_Click;
            // 
            // fmAppName
            // 
            AutoScaleDimensions = new SizeF(14F, 32F);
            AutoScaleMode = AutoScaleMode.Font;
            ClientSize = new Size(1485, 981);
            Controls.Add(btnZoomOut);
            Controls.Add(btnZoomIn);
            Controls.Add(panelCanvas);
            Controls.Add(btnSaveFile);
            Controls.Add(btnOpenFile);
            Controls.Add(gbColor);
            Controls.Add(gbLineWidth);
            Controls.Add(gbDiagram);
            Controls.Add(lblAppName);
            Name = "fmAppName";
            Text = "SimplePaint";
            ((System.ComponentModel.ISupportInitialize)picCanvas).EndInit();
            gbDiagram.ResumeLayout(false);
            gbColor.ResumeLayout(false);
            gbLineWidth.ResumeLayout(false);
            gbLineWidth.PerformLayout();
            ((System.ComponentModel.ISupportInitialize)trbLineWidth).EndInit();
            panelCanvas.ResumeLayout(false);
            ResumeLayout(false);
            PerformLayout();
        }

        #endregion

        private Label lblAppName;
        private PictureBox picCanvas;
        private GroupBox gbDiagram;
        private GroupBox gbColor;
        private GroupBox gbLineWidth;
        private Button btnLine;
        private Button btnRectangle;
        private Button btnCircle;
        private Button btnOpenFile;
        private Button btnSaveFile;
        private ComboBox cmbColor;
        private TrackBar trbLineWidth;
        private Panel panelCanvas;
        private Button btnZoomOut;
        private Button btnZoomIn;
    }
}
