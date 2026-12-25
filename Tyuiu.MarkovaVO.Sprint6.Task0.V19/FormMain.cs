using Tyuiu.MarkovaVO.Sprint6.Task0.V19.Lib;
using static System.Windows.Forms.VisualStyles.VisualStyleElement;

namespace Tyuiu.MarkovaVO.Sprint6.Task0.V19
{
    public partial class FormMain : Form
    {
        public FormMain()
        {
            InitializeComponent();
        }

        private void groupBox1_Enter(object sender, EventArgs e)
        {

        }

        private void FormMain_Load(object sender, EventArgs e)
        {

        }

        private void textBoxYsl_TextChanged(object sender, EventArgs e)
        {

        }
        private void textBoxVVod_TextChanged(object sender, EventArgs e)
        {

        }

        private void buttonV_Click(object sender, EventArgs e)
        {
            DataService ds = new DataService();
            try
            {
                textBoxVblv.Text = Convert.ToString(ds.Calculate(Convert.ToInt32(TextBox1VAR.Text)));
            }
            catch
            {
                MessageBox.Show("Введены неверные данные", "ошибка", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        private void textBoxVblv_TextChanged(object sender, EventArgs e)
        {

        }

        private void textBoxX(object sender, KeyPressEventArgs e)
        {
            if ((e.KeyChar <= 47 || e.KeyChar >= 58) && (e.KeyChar == '.') && (e.KeyChar != 8))
            {
                e.Handled = true;
            }
        }
    }
}
