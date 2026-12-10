using Tyuiu.GlebovLA.Sprint6.Task2.V27.Lib;
namespace Tyuiu.GlebovLA.Sprint6.Task2.V27;
public partial class FormMain : Form
{
    public FormMain() { InitializeComponent(); }
    private void buttonDone_Click(object sender, EventArgs e)
    {
        if (!int.TryParse(textBoxStart.Text, out int start) || !int.TryParse(textBoxStop.Text, out int stop) || stop < start || (long)stop - start > 10000)
        {
            MessageBox.Show("Проверьте границы диапазона (не более 10001 значений).", "Ошибка", MessageBoxButtons.OK, MessageBoxIcon.Error);
            return;
        }
        DataService ds = new DataService();
        double[] values = ds.GetMassFunction(start, stop);
        dataGridViewResult.Rows.Clear();
        for (int i = 0; i < values.Length; i++)
            dataGridViewResult.Rows.Add(start + i, values[i]);
    }
    private void buttonHelp_Click(object sender, EventArgs e)
    {
        MessageBox.Show("Таск 2 выполнил студент группы ПКТБ-26-1 Глебов Леонид Александрович", "Сообщение", MessageBoxButtons.OK, MessageBoxIcon.Information);
    }
}
