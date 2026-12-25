namespace Tyuiu.MarkovaVO.Sprint6.Task7.V23
{
    partial class FormAbout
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
            About = new Label();
            SuspendLayout();
            // 
            // About
            // 
            About.AutoSize = true;
            About.Location = new Point(12, 9);
            About.Name = "About";
            About.Size = new Size(236, 75);
            About.TabIndex = 0;
            About.Text = "Разработчик: Маркова Варвара Олеговна\r\nГруппа: Пинб26-1\r\nSprint6\r\nTask7\r\nV23";
            // 
            // FormAbout
            // 
            AutoScaleDimensions = new SizeF(7F, 15F);
            AutoScaleMode = AutoScaleMode.Font;
            ClientSize = new Size(320, 125);
            Controls.Add(About);
            Name = "FormAbout";
            Text = "FormAbout";
            Load += FormAbout_Load;
            ResumeLayout(false);
            PerformLayout();
        }

        #endregion

        private Label About;
    }
}