using Tyuiu.GlebovLA.Sprint6.Task3.V2.Lib;
namespace Tyuiu.GlebovLA.Sprint6.Task3.V2;
public partial class FormMain : Form
{
    public FormMain() { InitializeComponent(); }
    private void buttonDone_Click(object sender, EventArgs e)
    {
        int[,] matrix = { {-12,-4,-20,5,-5},{2,15,1,-20,7},{15,-15,2,11,5},{-19,-9,16,0,1},{17,16,5,12,-8} };
        int[,] result = new DataService().Calculate(matrix);
        dataGridViewResult.Rows.Clear();
        dataGridViewResult.ColumnCount = 5;
        dataGridViewResult.RowCount = 5;
        for (int i = 0; i < 5; i++)
            for (int j = 0; j < 5; j++)
                dataGridViewResult.Rows[i].Cells[j].Value = result[i,j];
    }
    private void buttonHelp_Click(object sender, EventArgs e)
    {
        MessageBox.Show("Таск 3 выполнил студент группы ПКТБ-26-1 Глебов Леонид Александрович", "Справка", MessageBoxButtons.OK, MessageBoxIcon.Information);
    }
}
