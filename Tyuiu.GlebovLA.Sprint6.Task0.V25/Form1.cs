using Tyuiu.GlebovLA.Sprint6.Task0.V25.Lib;
namespace Tyuiu.GlebovLA.Sprint6.Task0.V25
{
    public partial class FormMain : Form
    {
        public FormMain()
        {
            InitializeComponent();
        }

        private void pictureBoxFormula_Click(object sender, EventArgs e)
        {

        }

        private void label1_Click(object sender, EventArgs e)
        {

        }

        private void buttonDone_Click(object sender, EventArgs e)
        {
            DataService ds = new DataService();

            try
            {
                int x = Convert.ToInt32(textBoxVarX.Text);

                textBoxResult.Text = Convert.ToString(ds.Calculate(x));
            }
            catch
            {
                MessageBox.Show("Введены неверные данные",
                    "Ошибка",
                    MessageBoxButtons.OK,
                    MessageBoxIcon.Error);
            }
        }

        private void buttonHelp_Click(object sender, EventArgs e)
        {
            MessageBox.Show(
        "Таск 0 выполнил студент группы ПКТБ-26-1 " +
        "Глебов Леонид Александрович",
        "Сообщение",
        MessageBoxButtons.OK,
        MessageBoxIcon.Information);
        }

        private void textBoxVarX_TextChanged(object sender, EventArgs e)
        {

        }

        private void textBoxVarX_KeyPress(object sender, KeyPressEventArgs e)
        {
            if (!char.IsDigit(e.KeyChar) &&
        e.KeyChar != '-' &&
        e.KeyChar != '\b')
            {
                e.Handled = true;
            }
        }
    }
}
