namespace Tyuiu.MarkovaVO.Sprint6.Task0.V19
{
    partial class FormMain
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
            System.ComponentModel.ComponentResourceManager resources = new System.ComponentModel.ComponentResourceManager(typeof(FormMain));
            groupBoxYslovie = new GroupBox();
            pictureBoxForm = new PictureBox();
            textBoxYsl = new TextBox();
            groupBox2 = new GroupBox();
            groupBoxVvod = new GroupBox();
            TextBox1VAR = new TextBox();
            groupBoxVblvod = new GroupBox();
            buttonV = new Button();
            textBoxVblv = new TextBox();
            groupBoxYslovie.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)pictureBoxForm).BeginInit();
            groupBoxVvod.SuspendLayout();
            groupBoxVblvod.SuspendLayout();
            SuspendLayout();
            // 
            // groupBoxYslovie
            // 
            groupBoxYslovie.Controls.Add(pictureBoxForm);
            groupBoxYslovie.Controls.Add(textBoxYsl);
            groupBoxYslovie.Location = new Point(27, 25);
            groupBoxYslovie.Name = "groupBoxYslovie";
            groupBoxYslovie.Size = new Size(743, 221);
            groupBoxYslovie.TabIndex = 0;
            groupBoxYslovie.TabStop = false;
            groupBoxYslovie.Text = "Условие";
            // 
            // pictureBoxForm
            // 
            pictureBoxForm.Image = (Image)resources.GetObject("pictureBoxForm.Image");
            pictureBoxForm.Location = new Point(508, 22);
            pictureBoxForm.Name = "pictureBoxForm";
            pictureBoxForm.Size = new Size(207, 59);
            pictureBoxForm.TabIndex = 1;
            pictureBoxForm.TabStop = false;
            // 
            // textBoxYsl
            // 
            textBoxYsl.AccessibleName = " ";
            textBoxYsl.AutoCompleteMode = AutoCompleteMode.Append;
            textBoxYsl.ForeColor = SystemColors.InactiveCaption;
            textBoxYsl.Location = new Point(3, 19);
            textBoxYsl.Multiline = true;
            textBoxYsl.Name = "textBoxYsl";
            textBoxYsl.ReadOnly = true;
            textBoxYsl.Size = new Size(479, 196);
            textBoxYsl.TabIndex = 0;
            textBoxYsl.Text = "Вычеслить значение по формуле.\r\nОкруглить до 3 знвков после запятой. ";
            textBoxYsl.TextChanged += textBoxYsl_TextChanged;
            // 
            // groupBox2
            // 
            groupBox2.Location = new Point(302, 359);
            groupBox2.Name = "groupBox2";
            groupBox2.Size = new Size(8, 8);
            groupBox2.TabIndex = 1;
            groupBox2.TabStop = false;
            groupBox2.Text = "groupBox2";
            // 
            // groupBoxVvod
            // 
            groupBoxVvod.Controls.Add(TextBox1VAR);
            groupBoxVvod.Location = new Point(27, 262);
            groupBoxVvod.Name = "groupBoxVvod";
            groupBoxVvod.Size = new Size(462, 161);
            groupBoxVvod.TabIndex = 2;
            groupBoxVvod.TabStop = false;
            groupBoxVvod.Text = "Ввод";
            // 
            // TextBox1VAR
            // 
            TextBox1VAR.Location = new Point(17, 28);
            TextBox1VAR.Multiline = true;
            TextBox1VAR.Name = "TextBox1VAR";
            TextBox1VAR.Size = new Size(100, 31);
            TextBox1VAR.TabIndex = 0;
            TextBox1VAR.TextChanged += textBoxVVod_TextChanged;
            // 
            // groupBoxVblvod
            // 
            groupBoxVblvod.Controls.Add(buttonV);
            groupBoxVblvod.Controls.Add(textBoxVblv);
            groupBoxVblvod.Location = new Point(512, 262);
            groupBoxVblvod.Name = "groupBoxVblvod";
            groupBoxVblvod.Size = new Size(258, 161);
            groupBoxVblvod.TabIndex = 3;
            groupBoxVblvod.TabStop = false;
            groupBoxVblvod.Text = "Вывод";
            // 
            // buttonV
            // 
            buttonV.Location = new Point(143, 28);
            buttonV.Name = "buttonV";
            buttonV.Size = new Size(87, 31);
            buttonV.TabIndex = 2;
            buttonV.Text = "Выполнить";
            buttonV.UseVisualStyleBackColor = true;
            buttonV.Click += buttonV_Click;
            // 
            // textBoxVblv
            // 
            textBoxVblv.Location = new Point(23, 28);
            textBoxVblv.Multiline = true;
            textBoxVblv.Name = "textBoxVblv";
            textBoxVblv.ReadOnly = true;
            textBoxVblv.Size = new Size(100, 31);
            textBoxVblv.TabIndex = 1;
            textBoxVblv.TextChanged += textBoxVblv_TextChanged;
            // 
            // FormMain
            // 
            AutoScaleDimensions = new SizeF(7F, 15F);
            AutoScaleMode = AutoScaleMode.Font;
            ClientSize = new Size(804, 450);
            Controls.Add(groupBoxVblvod);
            Controls.Add(groupBoxVvod);
            Controls.Add(groupBox2);
            Controls.Add(groupBoxYslovie);
            FormBorderStyle = FormBorderStyle.FixedSingle;
            MaximizeBox = false;
            Name = "FormMain";
            StartPosition = FormStartPosition.CenterScreen;
            Text = "Sprint 6 | Task0 | V19 | Макова В.О.";
            Load += FormMain_Load;
            groupBoxYslovie.ResumeLayout(false);
            groupBoxYslovie.PerformLayout();
            ((System.ComponentModel.ISupportInitialize)pictureBoxForm).EndInit();
            groupBoxVvod.ResumeLayout(false);
            groupBoxVvod.PerformLayout();
            groupBoxVblvod.ResumeLayout(false);
            groupBoxVblvod.PerformLayout();
            ResumeLayout(false);
        }

        #endregion

        private GroupBox groupBoxYslovie;
        private GroupBox groupBox2;
        private GroupBox groupBoxVvod;
        private GroupBox groupBoxVblvod;
        private TextBox textBoxYsl;
        private PictureBox pictureBoxForm;
        private TextBox TextBox1VAR;
        private Button buttonV;
        private TextBox textBoxVblv;
    }
}
