namespace WinFormsApp1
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
            btnLoadImage = new Button();
            picMain = new PictureBox();
            ((System.ComponentModel.ISupportInitialize)picMain).BeginInit();
            SuspendLayout();
            // 
            // btnLoadImage
            // 
            btnLoadImage.Location = new Point(425, 88);
            btnLoadImage.Name = "btnLoadImage";
            btnLoadImage.Size = new Size(75, 23);
            btnLoadImage.TabIndex = 0;
            btnLoadImage.Text = "加载图片";
            btnLoadImage.UseVisualStyleBackColor = true;
            btnLoadImage.Click += btnLoadImage_Click;
            // 
            // picMain
            // 
            picMain.BackColor = SystemColors.AppWorkspace;
            picMain.BackgroundImageLayout = ImageLayout.Center;
            picMain.BorderStyle = BorderStyle.FixedSingle;
            picMain.Location = new Point(416, 226);
            picMain.Name = "picMain";
            picMain.Size = new Size(100, 50);
            picMain.SizeMode = PictureBoxSizeMode.Zoom;
            picMain.TabIndex = 1;
            picMain.TabStop = false;
            picMain.Click += picMain_Click;
            // 
            // Form1
            // 
            AutoScaleDimensions = new SizeF(7F, 17F);
            AutoScaleMode = AutoScaleMode.Font;
            ClientSize = new Size(800, 450);
            Controls.Add(picMain);
            Controls.Add(btnLoadImage);
            Name = "Form1";
            Text = "Form1";
            ((System.ComponentModel.ISupportInitialize)picMain).EndInit();
            ResumeLayout(false);
        }

        #endregion

        private Button btnLoadImage;
        private PictureBox picMain;
    }
}
