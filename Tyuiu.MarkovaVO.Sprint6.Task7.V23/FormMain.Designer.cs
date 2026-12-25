namespace Tyuiu.MarkovaVO.Sprint6.Task7.V23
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
            components = new System.ComponentModel.Container();
            System.ComponentModel.ComponentResourceManager resources = new System.ComponentModel.ComponentResourceManager(typeof(FormMain));
            groupBoxKnoky_MVO = new GroupBox();
            buttonAbout_MVO = new Button();
            buttonSave_MVO = new Button();
            buttonDone_MVO = new Button();
            buttonOpen_MVO = new Button();
            groupBoxYsl_MVO = new GroupBox();
            textBoxYsl_MVO = new TextBox();
            groupBoxVVod_MVO = new GroupBox();
            dataGridViewVvod_MVO = new DataGridView();
            groupBoxVblv_MVO = new GroupBox();
            dataGridViewVblv = new DataGridView();
            openFileDialogTask = new OpenFileDialog();
            saveFileDialogMatrix = new SaveFileDialog();
            toolTipButton = new ToolTip(components);
            groupBoxKnoky_MVO.SuspendLayout();
            groupBoxYsl_MVO.SuspendLayout();
            groupBoxVVod_MVO.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)dataGridViewVvod_MVO).BeginInit();
            groupBoxVblv_MVO.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)dataGridViewVblv).BeginInit();
            SuspendLayout();
            // 
            // groupBoxKnoky_MVO
            // 
            groupBoxKnoky_MVO.Anchor = AnchorStyles.Top | AnchorStyles.Left | AnchorStyles.Right;
            groupBoxKnoky_MVO.Controls.Add(buttonAbout_MVO);
            groupBoxKnoky_MVO.Controls.Add(buttonSave_MVO);
            groupBoxKnoky_MVO.Controls.Add(buttonDone_MVO);
            groupBoxKnoky_MVO.Controls.Add(buttonOpen_MVO);
            groupBoxKnoky_MVO.Location = new Point(0, 0);
            groupBoxKnoky_MVO.Name = "groupBoxKnoky_MVO";
            groupBoxKnoky_MVO.Size = new Size(800, 70);
            groupBoxKnoky_MVO.TabIndex = 0;
            groupBoxKnoky_MVO.TabStop = false;
            // 
            // buttonAbout_MVO
            // 
            buttonAbout_MVO.Location = new Point(736, 14);
            buttonAbout_MVO.Name = "buttonAbout_MVO";
            buttonAbout_MVO.Size = new Size(52, 48);
            buttonAbout_MVO.TabIndex = 1;
            buttonAbout_MVO.Text = "?";
            buttonAbout_MVO.UseVisualStyleBackColor = true;
            buttonAbout_MVO.Click += buttonAbout_MVO_Click;
            buttonAbout_MVO.MouseEnter += buttonAbout_MVO_MouseEnter;
            // 
            // buttonSave_MVO
            // 
            buttonSave_MVO.Enabled = false;
            buttonSave_MVO.Location = new Point(166, 12);
            buttonSave_MVO.Name = "buttonSave_MVO";
            buttonSave_MVO.Size = new Size(76, 52);
            buttonSave_MVO.TabIndex = 2;
            buttonSave_MVO.Text = "Сохранить";
            buttonSave_MVO.UseVisualStyleBackColor = true;
            buttonSave_MVO.Click += buttonSave_MVO_Click;
            buttonSave_MVO.MouseEnter += buttonSave_MVO_MouseEnter;
            // 
            // buttonDone_MVO
            // 
            buttonDone_MVO.Enabled = false;
            buttonDone_MVO.Location = new Point(81, 12);
            buttonDone_MVO.Name = "buttonDone_MVO";
            buttonDone_MVO.Size = new Size(79, 52);
            buttonDone_MVO.TabIndex = 1;
            buttonDone_MVO.Text = "Выполнить";
            buttonDone_MVO.UseVisualStyleBackColor = true;
            buttonDone_MVO.Click += buttonDone_MVO_Click;
            buttonDone_MVO.MouseEnter += buttonDone_MVO_MouseEnter;
            // 
            // buttonOpen_MVO
            // 
            buttonOpen_MVO.Location = new Point(12, 12);
            buttonOpen_MVO.Name = "buttonOpen_MVO";
            buttonOpen_MVO.Size = new Size(63, 52);
            buttonOpen_MVO.TabIndex = 0;
            buttonOpen_MVO.Text = "Открыть файл";
            buttonOpen_MVO.UseVisualStyleBackColor = true;
            buttonOpen_MVO.Click += buttonOpen_MVO_Click;
            buttonOpen_MVO.MouseEnter += buttonOpen_MVO_MouseEnter;
            // 
            // groupBoxYsl_MVO
            // 
            groupBoxYsl_MVO.Controls.Add(textBoxYsl_MVO);
            groupBoxYsl_MVO.Location = new Point(0, 76);
            groupBoxYsl_MVO.Name = "groupBoxYsl_MVO";
            groupBoxYsl_MVO.Size = new Size(800, 90);
            groupBoxYsl_MVO.TabIndex = 0;
            groupBoxYsl_MVO.TabStop = false;
            groupBoxYsl_MVO.Text = "Условие";
            // 
            // textBoxYsl_MVO
            // 
            textBoxYsl_MVO.Anchor = AnchorStyles.Top | AnchorStyles.Left | AnchorStyles.Right;
            textBoxYsl_MVO.Location = new Point(6, 16);
            textBoxYsl_MVO.Multiline = true;
            textBoxYsl_MVO.Name = "textBoxYsl_MVO";
            textBoxYsl_MVO.ReadOnly = true;
            textBoxYsl_MVO.Size = new Size(788, 68);
            textBoxYsl_MVO.TabIndex = 0;
            textBoxYsl_MVO.Text = resources.GetString("textBoxYsl_MVO.Text");
            // 
            // groupBoxVVod_MVO
            // 
            groupBoxVVod_MVO.Anchor = AnchorStyles.Top | AnchorStyles.Bottom | AnchorStyles.Left | AnchorStyles.Right;
            groupBoxVVod_MVO.Controls.Add(dataGridViewVvod_MVO);
            groupBoxVVod_MVO.Location = new Point(0, 172);
            groupBoxVVod_MVO.Name = "groupBoxVVod_MVO";
            groupBoxVVod_MVO.Size = new Size(405, 281);
            groupBoxVVod_MVO.TabIndex = 1;
            groupBoxVVod_MVO.TabStop = false;
            groupBoxVVod_MVO.Text = "Ввод";
            // 
            // dataGridViewVvod_MVO
            // 
            dataGridViewVvod_MVO.Anchor = AnchorStyles.Top | AnchorStyles.Bottom | AnchorStyles.Left | AnchorStyles.Right;
            dataGridViewVvod_MVO.ColumnHeadersHeightSizeMode = DataGridViewColumnHeadersHeightSizeMode.AutoSize;
            dataGridViewVvod_MVO.Location = new Point(6, 19);
            dataGridViewVvod_MVO.Name = "dataGridViewVvod_MVO";
            dataGridViewVvod_MVO.Size = new Size(393, 256);
            dataGridViewVvod_MVO.TabIndex = 1;
            // 
            // groupBoxVblv_MVO
            // 
            groupBoxVblv_MVO.Anchor = AnchorStyles.Top | AnchorStyles.Bottom | AnchorStyles.Right;
            groupBoxVblv_MVO.Controls.Add(dataGridViewVblv);
            groupBoxVblv_MVO.Location = new Point(411, 172);
            groupBoxVblv_MVO.Name = "groupBoxVblv_MVO";
            groupBoxVblv_MVO.Size = new Size(389, 281);
            groupBoxVblv_MVO.TabIndex = 0;
            groupBoxVblv_MVO.TabStop = false;
            groupBoxVblv_MVO.Text = "Вывод";
            // 
            // dataGridViewVblv
            // 
            dataGridViewVblv.Anchor = AnchorStyles.Top | AnchorStyles.Bottom | AnchorStyles.Left | AnchorStyles.Right;
            dataGridViewVblv.ColumnHeadersHeightSizeMode = DataGridViewColumnHeadersHeightSizeMode.AutoSize;
            dataGridViewVblv.Location = new Point(6, 19);
            dataGridViewVblv.Name = "dataGridViewVblv";
            dataGridViewVblv.ReadOnly = true;
            dataGridViewVblv.Size = new Size(377, 256);
            dataGridViewVblv.TabIndex = 0;
            // 
            // openFileDialogTask
            // 
            openFileDialogTask.FileName = "openFileDialog1";
            // 
            // toolTipButton
            // 
            toolTipButton.IsBalloon = true;
            toolTipButton.ToolTipTitle = "Подсказка";
            // 
            // FormMain
            // 
            AutoScaleDimensions = new SizeF(7F, 15F);
            AutoScaleMode = AutoScaleMode.Font;
            ClientSize = new Size(800, 450);
            Controls.Add(groupBoxVblv_MVO);
            Controls.Add(groupBoxVVod_MVO);
            Controls.Add(groupBoxYsl_MVO);
            Controls.Add(groupBoxKnoky_MVO);
            Name = "FormMain";
            Text = "Sprint6 | task7 | V23 | Маркова В. О.";
            groupBoxKnoky_MVO.ResumeLayout(false);
            groupBoxYsl_MVO.ResumeLayout(false);
            groupBoxYsl_MVO.PerformLayout();
            groupBoxVVod_MVO.ResumeLayout(false);
            ((System.ComponentModel.ISupportInitialize)dataGridViewVvod_MVO).EndInit();
            groupBoxVblv_MVO.ResumeLayout(false);
            ((System.ComponentModel.ISupportInitialize)dataGridViewVblv).EndInit();
            ResumeLayout(false);
        }

        #endregion

        private GroupBox groupBoxKnoky_MVO;
        private GroupBox groupBoxYsl_MVO;
        private TextBox textBoxYsl_MVO;
        private GroupBox groupBoxVVod_MVO;
        private GroupBox groupBoxVblv_MVO;
        private Button buttonOpen_MVO;
        private Button buttonDone_MVO;
        private Button buttonSave_MVO;
        private DataGridView dataGridViewVvod_MVO;
        private DataGridView dataGridViewVblv;
        private OpenFileDialog openFileDialogTask;
        private SaveFileDialog saveFileDialogMatrix;
        private ToolTip toolTipButton;
        private Button buttonAbout_MVO;
    }
}
