using System.ComponentModel;
using System.Drawing;
using System.Windows.Forms;

namespace Tyuiu.GlebovLA.Sprint6.Task6.V20;

partial class FormMain
{
    private IContainer components = null;

    protected override void Dispose(bool disposing)
    {
        if (disposing && components != null)
        {
            components.Dispose();
        }
        base.Dispose(disposing);
    }

    private void InitializeComponent()
    {
        components = new Container();
        buttonOpenFile = new Button();
        buttonDone = new Button();
        buttonHelp = new Button();
        groupBoxTask = new GroupBox();
        labelTask = new Label();
        splitContainer = new SplitContainer();
        groupBoxIn = new GroupBox();
        textBoxIn = new TextBox();
        groupBoxOut = new GroupBox();
        textBoxOut = new TextBox();
        toolTip = new ToolTip(components);
        openFileDialogTask = new OpenFileDialog();
        groupBoxTask.SuspendLayout();
        ((ISupportInitialize)splitContainer).BeginInit();
        splitContainer.Panel1.SuspendLayout();
        splitContainer.Panel2.SuspendLayout();
        splitContainer.SuspendLayout();
        groupBoxIn.SuspendLayout();
        groupBoxOut.SuspendLayout();
        SuspendLayout();
        // 
        // buttonOpenFile
        // 
        buttonOpenFile.AccessibleName = "Открыть файл";
        buttonOpenFile.Font = new Font("Segoe MDL2 Assets", 19F);
        buttonOpenFile.ForeColor = Color.FromArgb(161, 103, 8);
        buttonOpenFile.Location = new Point(10, 8);
        buttonOpenFile.Name = "buttonOpenFile";
        buttonOpenFile.Size = new Size(74, 50);
        buttonOpenFile.TabIndex = 0;
        buttonOpenFile.Text = "\uE8E5";
        toolTip.SetToolTip(buttonOpenFile, "Открыть текстовый файл");
        buttonOpenFile.UseVisualStyleBackColor = true;
        buttonOpenFile.Click += buttonOpenFile_Click;
        //
        // buttonDone
        //
        buttonDone.AccessibleName = "Выполнить";
        buttonDone.Enabled = false;
        buttonDone.Font = new Font("Segoe MDL2 Assets", 18F);
        buttonDone.ForeColor = Color.FromArgb(40, 122, 55);
        buttonDone.Location = new Point(90, 8);
        buttonDone.Name = "buttonDone";
        buttonDone.Size = new Size(74, 50);
        buttonDone.TabIndex = 1;
        buttonDone.Text = "\uE768";
        toolTip.SetToolTip(buttonDone, "Выполнить: собрать вторые слова");
        buttonDone.UseVisualStyleBackColor = true;
        buttonDone.Click += buttonDone_Click;
        //
        // buttonHelp
        //
        buttonHelp.AccessibleName = "Справка";
        buttonHelp.Anchor = AnchorStyles.Top | AnchorStyles.Right;
        buttonHelp.Font = new Font("Segoe MDL2 Assets", 19F);
        buttonHelp.ForeColor = Color.FromArgb(23, 100, 181);
        buttonHelp.Location = new Point(896, 8);
        buttonHelp.Name = "buttonHelp";
        buttonHelp.Size = new Size(74, 50);
        buttonHelp.TabIndex = 2;
        buttonHelp.Text = "\uE897";
        toolTip.SetToolTip(buttonHelp, "О программе");
        buttonHelp.UseVisualStyleBackColor = true;
        buttonHelp.Click += buttonHelp_Click;
        //
        // groupBoxTask
        //
        groupBoxTask.Anchor = AnchorStyles.Top | AnchorStyles.Left | AnchorStyles.Right;
        groupBoxTask.Controls.Add(labelTask);
        groupBoxTask.Location = new Point(10, 63);
        groupBoxTask.Name = "groupBoxTask";
        groupBoxTask.Padding = new Padding(9, 3, 9, 6);
        groupBoxTask.Size = new Size(960, 98);
        groupBoxTask.TabIndex = 3;
        groupBoxTask.TabStop = false;
        groupBoxTask.Text = "Условие";
        //
        // labelTask
        //
        labelTask.Dock = DockStyle.Fill;
        labelTask.Font = new Font("Consolas", 10F);
        labelTask.Location = new Point(9, 21);
        labelTask.Name = "labelTask";
        labelTask.Size = new Size(942, 71);
        labelTask.Text = "Дан файл InPutFileTask6V20.txt, который может находиться в любом месте на диске. Загрузить файл в textBoxIn через openFileDialog. Вывести второе слово каждой строки в результирующую строку и вывести её в textBoxOut.";
        labelTask.TextAlign = ContentAlignment.MiddleLeft;
        //
        // splitContainer
        //
        splitContainer.Anchor = AnchorStyles.Top | AnchorStyles.Bottom | AnchorStyles.Left | AnchorStyles.Right;
        splitContainer.Location = new Point(10, 166);
        splitContainer.Name = "splitContainer";
        splitContainer.Panel1.Controls.Add(groupBoxIn);
        splitContainer.Panel2.Controls.Add(groupBoxOut);
        splitContainer.Size = new Size(960, 384);
        splitContainer.SplitterDistance = 476;
        splitContainer.SplitterWidth = 8;
        splitContainer.Panel1MinSize = 180;
        splitContainer.Panel2MinSize = 180;
        splitContainer.TabIndex = 4;
        splitContainer.TabStop = false;
        //
        // groupBoxIn
        //
        groupBoxIn.Controls.Add(textBoxIn);
        groupBoxIn.Dock = DockStyle.Fill;
        groupBoxIn.Location = new Point(0, 0);
        groupBoxIn.Name = "groupBoxIn";
        groupBoxIn.Padding = new Padding(7, 4, 7, 7);
        groupBoxIn.Size = new Size(476, 384);
        groupBoxIn.TabIndex = 0;
        groupBoxIn.TabStop = false;
        groupBoxIn.Text = "Ввод";
        //
        // textBoxIn
        //
        textBoxIn.BackColor = SystemColors.Window;
        textBoxIn.Dock = DockStyle.Fill;
        textBoxIn.Font = new Font("Consolas", 11F);
        textBoxIn.Location = new Point(7, 22);
        textBoxIn.MaxLength = 0;
        textBoxIn.Multiline = true;
        textBoxIn.Name = "textBoxIn";
        textBoxIn.ReadOnly = true;
        textBoxIn.ScrollBars = ScrollBars.Both;
        textBoxIn.Size = new Size(462, 355);
        textBoxIn.TabIndex = 0;
        textBoxIn.WordWrap = false;
        //
        // groupBoxOut
        //
        groupBoxOut.Controls.Add(textBoxOut);
        groupBoxOut.Dock = DockStyle.Fill;
        groupBoxOut.Location = new Point(0, 0);
        groupBoxOut.Name = "groupBoxOut";
        groupBoxOut.Padding = new Padding(7, 4, 7, 7);
        groupBoxOut.Size = new Size(476, 384);
        groupBoxOut.TabIndex = 1;
        groupBoxOut.TabStop = false;
        groupBoxOut.Text = "Вывод";
        //
        // textBoxOut
        //
        textBoxOut.BackColor = SystemColors.Window;
        textBoxOut.Dock = DockStyle.Fill;
        textBoxOut.Font = new Font("Consolas", 11F);
        textBoxOut.Location = new Point(7, 22);
        textBoxOut.MaxLength = 0;
        textBoxOut.Multiline = true;
        textBoxOut.Name = "textBoxOut";
        textBoxOut.ReadOnly = true;
        textBoxOut.ScrollBars = ScrollBars.Vertical;
        textBoxOut.Size = new Size(462, 355);
        textBoxOut.TabIndex = 0;
        //
        // openFileDialogTask
        //
        openFileDialogTask.Title = "Открыть файл с исходным текстом";
        openFileDialogTask.Filter = "Текстовые файлы (*.txt)|*.txt|Все файлы (*.*)|*.*";
        openFileDialogTask.DefaultExt = "txt";
        openFileDialogTask.RestoreDirectory = true;
        openFileDialogTask.CheckFileExists = true;
        openFileDialogTask.CheckPathExists = true;
        components.Add(openFileDialogTask);
        //
        // FormMain
        //
        AcceptButton = buttonDone;
        AutoScaleDimensions = new SizeF(96F, 96F);
        AutoScaleMode = AutoScaleMode.Dpi;
        ClientSize = new Size(980, 560);
        Controls.Add(splitContainer);
        Controls.Add(groupBoxTask);
        Controls.Add(buttonHelp);
        Controls.Add(buttonDone);
        Controls.Add(buttonOpenFile);
        Font = new Font("Segoe UI", 10F);
        MinimumSize = new Size(730, 410);
        Name = "FormMain";
        StartPosition = FormStartPosition.CenterScreen;
        Text = "Спринт 6 | Таск 6 | Вариант 20 | Глебов Л. А.";
        groupBoxTask.ResumeLayout(false);
        splitContainer.Panel1.ResumeLayout(false);
        splitContainer.Panel2.ResumeLayout(false);
        ((ISupportInitialize)splitContainer).EndInit();
        splitContainer.ResumeLayout(false);
        groupBoxIn.ResumeLayout(false);
        groupBoxIn.PerformLayout();
        groupBoxOut.ResumeLayout(false);
        groupBoxOut.PerformLayout();
        ResumeLayout(false);
    }

    private Button buttonOpenFile;
    private Button buttonDone;
    private Button buttonHelp;
    private GroupBox groupBoxTask;
    private Label labelTask;
    private SplitContainer splitContainer;
    private GroupBox groupBoxIn;
    private TextBox textBoxIn;
    private GroupBox groupBoxOut;
    private TextBox textBoxOut;
    private ToolTip toolTip;
    private OpenFileDialog openFileDialogTask;
}
