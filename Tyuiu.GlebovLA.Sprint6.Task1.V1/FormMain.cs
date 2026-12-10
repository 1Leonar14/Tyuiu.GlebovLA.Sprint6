using Tyuiu.GlebovLA.Sprint6.Task1.V1.Lib;
namespace Tyuiu.GlebovLA.Sprint6.Task1.V1;
public partial class FormMain : Form
{
    public FormMain() { InitializeComponent(); }
    private void buttonDone_Click(object sender, EventArgs e)
    {
        try
        {
            int start = Convert.ToInt32(textBoxStart.Text);
            int stop = Convert.ToInt32(textBoxStop.Text);
            if (start > stop || (long)stop - start > 10000)
                throw new ArgumentException();
            double[] res = new DataService().GetMassFunction(start, stop);
            textBoxResult.Clear();
            textBoxResult.AppendText("X\tF(X)" + Environment.NewLine);
            for (int i = 0; i < res.Length; i++)
                textBoxResult.AppendText($"{start + i}\t{res[i]:F2}" + Environment.NewLine);
        }
        catch
        {
            MessageBox.Show("Введены неверные данные", "Ошибка", MessageBoxButtons.OK, MessageBoxIcon.Error);
        }
    }
    private void buttonHelp_Click(object sender, EventArgs e)
    {
        MessageBox.Show("Таск 1 выполнил студент группы ПКТБ-26-1 Глебов Леонид Александрович", "Сообщение", MessageBoxButtons.OK, MessageBoxIcon.Information);
    }
}
