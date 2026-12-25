using System;
using System.IO;
using System.Windows.Forms;
using Tyuiu.GlebovLA.Sprint6.Task6.V20.Lib;
using tyuiu.cources.programming.interfaces.Sprint6;

namespace Tyuiu.GlebovLA.Sprint6.Task6.V20;

public partial class FormMain : Form
{
    private readonly ISprint6Task6V20 ds = new DataService();
    private string openFilePath = string.Empty;

    public FormMain()
    {
        InitializeComponent();
        openFileDialogTask.InitialDirectory = AppContext.BaseDirectory;
    }

    private void buttonOpenFile_Click(object sender, EventArgs e)
    {
        if (openFileDialogTask.ShowDialog(this) != DialogResult.OK)
        {
            return;
        }

        try
        {
            string path = openFileDialogTask.FileName;
            textBoxIn.Lines = File.ReadAllLines(path);
            openFilePath = path;
            groupBoxIn.Text = "Ввод: " + Path.GetFileName(path);
            textBoxOut.Clear();
            buttonDone.Enabled = true;
            buttonDone.Focus();
        }
        catch (Exception ex) when (ex is IOException or UnauthorizedAccessException)
        {
            ShowFileError(ex);
        }
    }

    private void buttonDone_Click(object sender, EventArgs e)
    {
        try
        {
            textBoxOut.Text = ds.CollectTextFromFile(openFilePath);
        }
        catch (Exception ex) when (ex is IOException or UnauthorizedAccessException)
        {
            textBoxOut.Clear();
            ShowFileError(ex);
        }
    }

    private void buttonHelp_Click(object sender, EventArgs e)
    {
        using FormAbout formAbout = new FormAbout();
        formAbout.ShowDialog(this);
    }

    private void ShowFileError(Exception ex)
    {
        MessageBox.Show(this, "Не удалось прочитать файл.\n" + ex.Message,
            "Ошибка чтения", MessageBoxButtons.OK, MessageBoxIcon.Error);
    }
}
