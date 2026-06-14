namespace ZipToMp4Converter
{
    partial class ZipToMp4Converter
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
            lstFiles = new ListBox();
            btnAddFiles = new Button();
            btnConvert = new Button();
            SuspendLayout();
            // 
            // lstFiles
            // 
            lstFiles.FormattingEnabled = true;
            lstFiles.ItemHeight = 15;
            lstFiles.Location = new Point(12, 12);
            lstFiles.Name = "lstFiles";
            lstFiles.Size = new Size(650, 199);
            lstFiles.TabIndex = 0;
            // 
            // btnAddFiles
            // 
            btnAddFiles.Location = new Point(12, 229);
            btnAddFiles.Name = "btnAddFiles";
            btnAddFiles.Size = new Size(75, 23);
            btnAddFiles.TabIndex = 1;
            btnAddFiles.Text = "Add Files";
            btnAddFiles.UseVisualStyleBackColor = true;
            btnAddFiles.Click += btnAddFiles_Click;
            // 
            // btnConvert
            // 
            btnConvert.Location = new Point(93, 229);
            btnConvert.Name = "btnConvert";
            btnConvert.Size = new Size(75, 23);
            btnConvert.TabIndex = 2;
            btnConvert.Text = "Convert";
            btnConvert.UseVisualStyleBackColor = true;
            btnConvert.Click += btnConvert_Click;
            // 
            // ZipToMp4Converter
            // 
            AutoScaleDimensions = new SizeF(7F, 15F);
            AutoScaleMode = AutoScaleMode.Font;
            ClientSize = new Size(674, 264);
            Controls.Add(btnConvert);
            Controls.Add(btnAddFiles);
            Controls.Add(lstFiles);
            Name = "ZipToMp4Converter";
            Text = "ZipToMp4Converter";
            ResumeLayout(false);
        }

        #endregion

        private ListBox lstFiles;
        private Button btnAddFiles;
        private Button btnConvert;
    }
}
