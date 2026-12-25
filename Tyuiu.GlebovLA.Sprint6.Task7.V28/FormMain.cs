using System.Drawing;
using System.Globalization;
using System.Text;
using System;
using System.IO;
using System.Windows.Forms;
using Tyuiu.GlebovLA.Sprint6.Task7.V28.Lib;
using tyuiu.cources.programming.interfaces.Sprint6;

namespace Tyuiu.GlebovLA.Sprint6.Task7.V28;

public partial class FormMain : System.Windows.Forms.Form
{
    private readonly ISprint6Task7V28 ds = new DataService();
    private string inputPath = string.Empty;
    private int[,]? result;
    private char separator;
    private DateTime fileTime;

    public FormMain()
    {
        InitializeComponent();
        SetIcon(buttonOpenFile, "open");
        SetIcon(buttonDone, "run");
        SetIcon(buttonSaveFile, "save");
        SetIcon(buttonHelp, "help");
        openFileDialog.InitialDirectory = AppContext.BaseDirectory;
    }

    private static void SetIcon(Button button, string icon)
    {
        string name = $"{typeof(FormMain).Namespace}.Icons.{icon}.png";
        using Stream? stream = typeof(FormMain).Assembly.GetManifestResourceStream(name);
        if (stream == null)
        {
            button.Text = button.AccessibleName;
            return;
        }
        using var original = new Bitmap(stream);
        button.Image = new Bitmap(original);
    }

    protected override bool ProcessCmdKey(ref Message msg, Keys keyData)
    {
        switch (keyData)
        {
            case Keys.Control | Keys.O:
                buttonOpenFile.PerformClick();
                return true;
            case Keys.F9:
                buttonDone.PerformClick();
                return true;
            case Keys.Control | Keys.S:
                buttonSaveFile.PerformClick();
                return true;
            case Keys.F1:
                buttonHelp.PerformClick();
                return true;
            default:
                return base.ProcessCmdKey(ref msg, keyData);
        }
    }

    private void buttonOpenFile_Click(object sender, EventArgs e)
    {
        if (openFileDialog.ShowDialog(this) != DialogResult.OK) return;

        try
        {
            string path = openFileDialog.FileName;
            DateTime modified = File.GetLastWriteTimeUtc(path);
            int[,] input = DataService.LoadFromFileData(path, out char delimiter);
            ShowMatrix(dataGridViewIn, input);
            PrepareGrid(dataGridViewOut, input.GetLength(0), input.GetLength(1));
            inputPath = path;
            fileTime = modified;
            separator = delimiter;
            result = null;
            buttonDone.Enabled = true;
            buttonSaveFile.Enabled = false;
            saveFileDialog.InitialDirectory = Path.GetDirectoryName(path);
            saveFileDialog.FileName = "OutPutFileTask7.csv";
            Text = "Спринт 6 | Таск 7 | Вариант 28 | Глебов Л. А. — " + Path.GetFileName(path);
            buttonDone.Focus();
        }
        catch (Exception ex) when (ex is IOException or UnauthorizedAccessException or FormatException)
        {
            ShowError(ex.Message);
        }
    }

    private void buttonDone_Click(object sender, EventArgs e)
    {
        try
        {
            if (File.GetLastWriteTimeUtc(inputPath) != fileTime)
            {
                ShowError("Исходный файл изменён или перемещён. Открой его заново.");
                return;
            }

            int[,] output = ds.GetMatrix(inputPath);
            ShowMatrix(dataGridViewOut, output);
            result = output;
            buttonSaveFile.Enabled = true;
            if (output.GetLength(0) < 7)
            {
                MessageBox.Show(this, "В файле меньше семи строк. Матрица осталась без изменений.",
                    "Вариант 28", MessageBoxButtons.OK, MessageBoxIcon.Information);
            }
        }
        catch (Exception ex) when (ex is IOException or UnauthorizedAccessException or FormatException)
        {
            ShowError(ex.Message);
        }
    }

    private void buttonSaveFile_Click(object sender, EventArgs e)
    {
        if (result == null || saveFileDialog.ShowDialog(this) != DialogResult.OK) return;
        try
        {
            SaveToFile(saveFileDialog.FileName, result, separator, inputPath);
            MessageBox.Show(this, "Результат сохранён:\n" + saveFileDialog.FileName,
                "Сохранение", MessageBoxButtons.OK, MessageBoxIcon.Information);
        }
        catch (Exception ex) when (ex is IOException or UnauthorizedAccessException)
        {
            ShowError(ex.Message);
        }
    }

    private static void SaveToFile(string path, int[,] matrix, char separator, string inputPath)
    {
        string output = Path.GetFullPath(path);
        if (string.Equals(output, Path.GetFullPath(inputPath), StringComparison.OrdinalIgnoreCase))
        {
            throw new IOException("Выбери другое имя файла, чтобы сохранить исходную матрицу.");
        }

        // Сначала полностью записываем результат и лишь затем заменяем выходной файл.
        string temp = Path.Combine(Path.GetDirectoryName(output)!, Path.GetRandomFileName());
        try
        {
            using (StreamWriter writer = new StreamWriter(temp, false, new UTF8Encoding(false)))
            {
                for (int i = 0; i < matrix.GetLength(0); i++)
                {
                    for (int j = 0; j < matrix.GetLength(1); j++)
                    {
                        if (j > 0) writer.Write(separator);
                        writer.Write(matrix[i, j].ToString(CultureInfo.InvariantCulture));
                    }
                    writer.WriteLine();
                }
            }

            File.Move(temp, output, overwrite: true);
        }
        finally
        {
            if (File.Exists(temp)) File.Delete(temp);
        }
    }

    private static void PrepareGrid(DataGridView grid, int rows, int columns)
    {
        grid.Rows.Clear();
        grid.Columns.Clear();
        grid.ColumnCount = columns;
        foreach (DataGridViewColumn column in grid.Columns)
        {
            column.MinimumWidth = grid.LogicalToDeviceUnits(30);
            column.Width = column.MinimumWidth;
        }
        grid.RowCount = rows;
        grid.ClearSelection();
    }

    private static void ShowMatrix(DataGridView grid, int[,] matrix)
    {
        int rows = matrix.GetLength(0);
        int columns = matrix.GetLength(1);
        grid.SuspendLayout();
        try
        {
            PrepareGrid(grid, rows, columns);
            for (int row = 0; row < rows; row++)
            {
                for (int col = 0; col < columns; col++)
                {
                    grid[col, row].Value = matrix[row, col];
                }
            }
            if (rows >= 7)
            {
                grid.Rows[6].DefaultCellStyle.BackColor = Color.FromArgb(255, 247, 207);
            }
            grid.AutoResizeColumns(DataGridViewAutoSizeColumnsMode.AllCellsExceptHeader);
            grid.ClearSelection();
        }
        finally
        {
            grid.ResumeLayout();
        }
    }

    private void buttonHelp_Click(object sender, EventArgs e)
    {
        using FormAbout about = new FormAbout();
        about.ShowDialog(this);
    }

    private void ShowError(string message)
    {
        MessageBox.Show(this, message, "Ошибка работы с файлом",
            MessageBoxButtons.OK, MessageBoxIcon.Warning);
    }
}
