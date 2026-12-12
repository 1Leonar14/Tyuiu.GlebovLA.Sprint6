namespace Tyuiu.GlebovLA.Sprint6.Task3.V2;
partial class FormMain
{
    private GroupBox groupBoxCondition;
    private GroupBox groupBoxResult;
    private Label labelCondition;
    private DataGridView dataGridViewResult;
    private Button buttonDone;
    private Button buttonHelp;
    private void InitializeComponent()
    {
        groupBoxCondition = new GroupBox();
        groupBoxResult = new GroupBox();
        labelCondition = new Label();
        dataGridViewResult = new DataGridView();
        buttonDone = new Button();
        buttonHelp = new Button();
        SuspendLayout();
        groupBoxCondition.Text = "Условие";
        groupBoxCondition.SetBounds(12, 12, 300, 300);
        labelCondition.SetBounds(12, 24, 276, 260);
        labelCondition.Text = "Дан массив 5 на 5 элементов. Заменить четные значения в первой строке на 0.\r\nРезультат вывести в DataGridView.\r\n\r\n-12   -4   -20   5   -5\r\n  2   15     1  -20   7\r\n 15  -15     2   11   5\r\n-19   -9    16    0   1\r\n 17   16     5   12  -8";
        groupBoxCondition.Controls.Add(labelCondition);
        groupBoxResult.Text = "Вывод данных";
        groupBoxResult.SetBounds(324, 12, 330, 300);
        dataGridViewResult.SetBounds(12, 24, 306, 264);
        dataGridViewResult.AllowUserToAddRows = false;
        dataGridViewResult.AllowUserToDeleteRows = false;
        dataGridViewResult.ReadOnly = true;
        dataGridViewResult.RowHeadersVisible = false;
        dataGridViewResult.ColumnHeadersVisible = false;
        dataGridViewResult.AutoSizeColumnsMode = DataGridViewAutoSizeColumnsMode.Fill;
        dataGridViewResult.DefaultCellStyle.Alignment = DataGridViewContentAlignment.MiddleCenter;
        groupBoxResult.Controls.Add(dataGridViewResult);
        buttonHelp.Text = "?";
        buttonHelp.SetBounds(474, 324, 48, 32);
        buttonHelp.Click += buttonHelp_Click;
        buttonDone.Text = "Выполнить";
        buttonDone.SetBounds(530, 324, 124, 32);
        buttonDone.Click += buttonDone_Click;
        Controls.AddRange(new Control[] { groupBoxCondition, groupBoxResult, buttonHelp, buttonDone });
        ClientSize = new Size(666, 368);
        Text = "Спринт 6 | Таск 3 | Вариант 2 | Глебов Л.А.";
        StartPosition = FormStartPosition.CenterScreen;
        FormBorderStyle = FormBorderStyle.FixedSingle;
        MaximizeBox = false;
        ResumeLayout(false);
    }
}
