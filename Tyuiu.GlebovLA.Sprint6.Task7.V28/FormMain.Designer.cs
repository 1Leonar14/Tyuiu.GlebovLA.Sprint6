using System.ComponentModel;
using System.Drawing;
using System.Windows.Forms;

namespace Tyuiu.GlebovLA.Sprint6.Task7.V28;

partial class FormMain : System.Windows.Forms.Form
{
    private IContainer components = null;

    protected override void Dispose(bool disposing)
    {
        if (disposing && components != null)
        {
            buttonOpenFile?.Image?.Dispose();
            buttonDone?.Image?.Dispose();
            buttonSaveFile?.Image?.Dispose();
            buttonHelp?.Image?.Dispose();
            components.Dispose();
        }
        base.Dispose(disposing);
    }

    private void InitializeComponent()
    {
        components = new Container();
        panelButtons = new Panel();
        buttonOpenFile = new Button();
        buttonDone = new Button();
        buttonSaveFile = new Button();
        buttonHelp = new Button();
        groupBoxTask = new GroupBox();
        labelTask = new Label();
        splitContainer = new SplitContainer();
        groupBoxIn = new GroupBox();
        groupBoxOut = new GroupBox();
        dataGridViewIn = new DataGridView();
        dataGridViewOut = new DataGridView();
        openFileDialog = new OpenFileDialog();
        saveFileDialog = new SaveFileDialog();
        toolTipButton = new ToolTip(components);
        panelButtons.SuspendLayout();
        groupBoxTask.SuspendLayout();
        ((ISupportInitialize)splitContainer).BeginInit();
        splitContainer.Panel1.SuspendLayout();
        splitContainer.Panel2.SuspendLayout();
        splitContainer.SuspendLayout();
        groupBoxIn.SuspendLayout();
        groupBoxOut.SuspendLayout();
        ((ISupportInitialize)dataGridViewIn).BeginInit();
        ((ISupportInitialize)dataGridViewOut).BeginInit();
        SuspendLayout();
        //
        // panelButtons
        //
        panelButtons.Controls.Add(buttonOpenFile);
        panelButtons.Controls.Add(buttonDone);
        panelButtons.Controls.Add(buttonSaveFile);
        panelButtons.Controls.Add(buttonHelp);
        panelButtons.Dock = DockStyle.Top;
        panelButtons.Location = new Point(0, 0);
        panelButtons.Name = "panelButtons";
        panelButtons.Size = new Size(984, 62);
        panelButtons.TabIndex = 0;
        //
        // buttonOpenFile
        //
        buttonOpenFile.AccessibleName = "Открыть файл";
        buttonOpenFile.Location = new Point(6, 4);
        buttonOpenFile.Name = "buttonOpenFile";
        buttonOpenFile.Size = new Size(75, 54);
        buttonOpenFile.TabIndex = 0;
        buttonOpenFile.UseVisualStyleBackColor = true;
        toolTipButton.SetToolTip(buttonOpenFile, "Открыть CSV (Ctrl+O)");
        buttonOpenFile.Click += buttonOpenFile_Click;
        //
        // buttonDone
        //
        buttonDone.Enabled = false;
        buttonDone.AccessibleName = "Выполнить";
        buttonDone.Location = new Point(90, 4);
        buttonDone.Name = "buttonDone";
        buttonDone.Size = new Size(75, 54);
        buttonDone.TabIndex = 1;
        buttonDone.UseVisualStyleBackColor = true;
        toolTipButton.SetToolTip(buttonDone, "Заменить числа в седьмой строке (F9)");
        buttonDone.Click += buttonDone_Click;
        //
        // buttonSaveFile
        //
        buttonSaveFile.Enabled = false;
        buttonSaveFile.AccessibleName = "Сохранить";
        buttonSaveFile.Location = new Point(174, 4);
        buttonSaveFile.Name = "buttonSaveFile";
        buttonSaveFile.Size = new Size(75, 54);
        buttonSaveFile.TabIndex = 2;
        buttonSaveFile.UseVisualStyleBackColor = true;
        toolTipButton.SetToolTip(buttonSaveFile, "Сохранить результат (Ctrl+S)");
        buttonSaveFile.Click += buttonSaveFile_Click;
        //
        // buttonHelp
        //
        buttonHelp.Anchor = AnchorStyles.Top | AnchorStyles.Right;
        buttonHelp.AccessibleName = "Справка";
        buttonHelp.Location = new Point(904, 4);
        buttonHelp.Name = "buttonHelp";
        buttonHelp.Size = new Size(75, 54);
        buttonHelp.TabIndex = 3;
        buttonHelp.UseVisualStyleBackColor = true;
        toolTipButton.SetToolTip(buttonHelp, "О программе (F1)");
        buttonHelp.Click += buttonHelp_Click;
        //
        // groupBoxTask
        //
        groupBoxTask.Controls.Add(labelTask);
        groupBoxTask.Dock = DockStyle.Top;
        groupBoxTask.Location = new Point(0, 62);
        groupBoxTask.Name = "groupBoxTask";
        groupBoxTask.Padding = new Padding(10, 2, 10, 6);
        groupBoxTask.Size = new Size(984, 109);
        groupBoxTask.TabIndex = 1;
        groupBoxTask.TabStop = false;
        groupBoxTask.Text = "Условие:";
        //
        // labelTask
        //
        labelTask.Dock = DockStyle.Fill;
        labelTask.Font = new Font("Consolas", 10F);
        labelTask.Location = new Point(10, 18);
        labelTask.Name = "labelTask";
        labelTask.Size = new Size(964, 85);
        labelTask.Text = "Загрузить матрицу целых чисел из InPutFileTask7V28.csv через openFileDialog в dataGridViewIn. В седьмой строке заменить все числа, не равные 13, на 0. Вывести результат в dataGridViewOut и сохранить его в OutPutFileTask7.csv через saveFileDialog.";
        labelTask.TextAlign = ContentAlignment.MiddleLeft;
        //
        // splitContainer
        //
        splitContainer.Dock = DockStyle.Fill;
        splitContainer.Location = new Point(0, 171);
        splitContainer.Name = "splitContainer";
        splitContainer.Panel1.Controls.Add(groupBoxIn);
        splitContainer.Panel2.Controls.Add(groupBoxOut);
        splitContainer.Size = new Size(984, 429);
        splitContainer.SplitterDistance = 489;
        splitContainer.SplitterWidth = 6;
        splitContainer.Panel1MinSize = 210;
        splitContainer.Panel2MinSize = 210;
        splitContainer.TabIndex = 2;
        splitContainer.TabStop = false;
        //
        // groupBoxIn
        //
        groupBoxIn.Controls.Add(dataGridViewIn);
        groupBoxIn.Dock = DockStyle.Fill;
        groupBoxIn.Location = new Point(0, 0);
        groupBoxIn.Name = "groupBoxIn";
        groupBoxIn.Padding = new Padding(7, 4, 7, 7);
        groupBoxIn.Size = new Size(489, 429);
        groupBoxIn.TabIndex = 0;
        groupBoxIn.TabStop = false;
        groupBoxIn.Text = "Ввод:";
        //
        // dataGridViewIn
        //
        dataGridViewIn.AllowUserToAddRows = false;
        dataGridViewIn.AllowUserToDeleteRows = false;
        dataGridViewIn.AllowUserToResizeRows = false;
        dataGridViewIn.BackgroundColor = SystemColors.AppWorkspace;
        dataGridViewIn.ColumnHeadersVisible = false;
        dataGridViewIn.DefaultCellStyle.Alignment = DataGridViewContentAlignment.MiddleCenter;
        dataGridViewIn.Dock = DockStyle.Fill;
        dataGridViewIn.Location = new Point(7, 20);
        dataGridViewIn.MultiSelect = false;
        dataGridViewIn.Name = "dataGridViewIn";
        dataGridViewIn.ReadOnly = true;
        dataGridViewIn.RowHeadersVisible = false;
        dataGridViewIn.RowTemplate.Height = 25;
        dataGridViewIn.Size = new Size(475, 402);
        dataGridViewIn.TabIndex = 0;
        //
        // groupBoxOut
        //
        groupBoxOut.Controls.Add(dataGridViewOut);
        groupBoxOut.Dock = DockStyle.Fill;
        groupBoxOut.Location = new Point(0, 0);
        groupBoxOut.Name = "groupBoxOut";
        groupBoxOut.Padding = new Padding(7, 4, 7, 7);
        groupBoxOut.Size = new Size(489, 429);
        groupBoxOut.TabIndex = 0;
        groupBoxOut.TabStop = false;
        groupBoxOut.Text = "Вывод:";
        //
        // dataGridViewOut
        //
        dataGridViewOut.AllowUserToAddRows = false;
        dataGridViewOut.AllowUserToDeleteRows = false;
        dataGridViewOut.AllowUserToResizeRows = false;
        dataGridViewOut.BackgroundColor = SystemColors.AppWorkspace;
        dataGridViewOut.ColumnHeadersVisible = false;
        dataGridViewOut.DefaultCellStyle.Alignment = DataGridViewContentAlignment.MiddleCenter;
        dataGridViewOut.Dock = DockStyle.Fill;
        dataGridViewOut.Location = new Point(7, 20);
        dataGridViewOut.MultiSelect = false;
        dataGridViewOut.Name = "dataGridViewOut";
        dataGridViewOut.ReadOnly = true;
        dataGridViewOut.RowHeadersVisible = false;
        dataGridViewOut.RowTemplate.Height = 25;
        dataGridViewOut.Size = new Size(475, 402);
        dataGridViewOut.TabIndex = 0;
        //
        // openFileDialog
        //
        openFileDialog.Title = "Открыть матрицу";
        openFileDialog.Filter = "Файлы CSV (*.csv)|*.csv|Все файлы (*.*)|*.*";
        openFileDialog.DefaultExt = "csv";
        openFileDialog.RestoreDirectory = true;
        openFileDialog.CheckFileExists = true;
        components.Add(openFileDialog);
        //
        // saveFileDialog
        //
        saveFileDialog.Title = "Сохранить результат";
        saveFileDialog.Filter = "Файлы CSV (*.csv)|*.csv";
        saveFileDialog.FileName = "OutPutFileTask7.csv";
        saveFileDialog.DefaultExt = "csv";
        saveFileDialog.AddExtension = true;
        saveFileDialog.OverwritePrompt = true;
        saveFileDialog.RestoreDirectory = true;
        components.Add(saveFileDialog);
        //
        // FormMain
        //
        AcceptButton = buttonDone;
        AutoScaleDimensions = new SizeF(96F, 96F);
        AutoScaleMode = AutoScaleMode.Dpi;
        ClientSize = new Size(984, 600);
        Controls.Add(splitContainer);
        Controls.Add(groupBoxTask);
        Controls.Add(panelButtons);
        Font = new Font("Segoe UI", 9F);
        MinimumSize = new Size(730, 450);
        Name = "FormMain";
        StartPosition = FormStartPosition.CenterScreen;
        Text = "Спринт 6 | Таск 7 | Вариант 28 | Глебов Л. А.";
        panelButtons.ResumeLayout(false);
        groupBoxTask.ResumeLayout(false);
        splitContainer.Panel1.ResumeLayout(false);
        splitContainer.Panel2.ResumeLayout(false);
        ((ISupportInitialize)splitContainer).EndInit();
        splitContainer.ResumeLayout(false);
        groupBoxIn.ResumeLayout(false);
        groupBoxOut.ResumeLayout(false);
        ((ISupportInitialize)dataGridViewIn).EndInit();
        ((ISupportInitialize)dataGridViewOut).EndInit();
        ResumeLayout(false);
    }

    private Panel panelButtons;
    private Button buttonOpenFile;
    private Button buttonDone;
    private Button buttonSaveFile;
    private Button buttonHelp;
    private GroupBox groupBoxTask;
    private Label labelTask;
    private SplitContainer splitContainer;
    private GroupBox groupBoxIn;
    private GroupBox groupBoxOut;
    private DataGridView dataGridViewIn;
    private DataGridView dataGridViewOut;
    private OpenFileDialog openFileDialog;
    private SaveFileDialog saveFileDialog;
    private ToolTip toolTipButton;
}
