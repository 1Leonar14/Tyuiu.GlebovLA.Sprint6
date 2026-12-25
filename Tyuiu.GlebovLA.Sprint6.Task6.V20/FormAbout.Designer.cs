using System.Drawing;
using System.Windows.Forms;

namespace Tyuiu.GlebovLA.Sprint6.Task6.V20;

partial class FormAbout
{
    private void InitializeComponent()
    {
        labelTitle = new Label();
        labelAuthor = new Label();
        labelInstructions = new Label();
        buttonOk = new Button();
        SuspendLayout();
        //
        // labelTitle
        //
        labelTitle.Font = new Font("Segoe UI Semibold", 12F, FontStyle.Bold);
        labelTitle.Location = new Point(16, 12);
        labelTitle.Name = "labelTitle";
        labelTitle.Size = new Size(458, 32);
        labelTitle.Text = "Второе слово каждой строки";
        //
        // labelAuthor
        //
        labelAuthor.Location = new Point(17, 52);
        labelAuthor.Name = "labelAuthor";
        labelAuthor.Size = new Size(460, 54);
        labelAuthor.Text = "Разработчик: Глебов Л. А.\r\nСпринт 6, задание 6, вариант 20. Язык: C#.";
        //
        // labelInstructions
        //
        labelInstructions.Location = new Point(17, 110);
        labelInstructions.Name = "labelInstructions";
        labelInstructions.Size = new Size(460, 117);
        labelInstructions.Text = "Нажмите на папку и выберите текстовый файл. Нажмите ▶, чтобы вывести результат справа.\r\n\r\nПробелы и табуляция разделяют слова. Строки без второго слова программа пропускает.";
        //
        // buttonOk
        //
        buttonOk.DialogResult = DialogResult.OK;
        buttonOk.Location = new Point(373, 236);
        buttonOk.Name = "buttonOk";
        buttonOk.Size = new Size(100, 34);
        buttonOk.TabIndex = 0;
        buttonOk.Text = "ОК";
        buttonOk.UseVisualStyleBackColor = true;
        //
        // FormAbout
        //
        AcceptButton = buttonOk;
        CancelButton = buttonOk;
        AutoScaleDimensions = new SizeF(96F, 96F);
        AutoScaleMode = AutoScaleMode.Dpi;
        ClientSize = new Size(492, 285);
        Controls.Add(labelTitle);
        Controls.Add(labelAuthor);
        Controls.Add(labelInstructions);
        Controls.Add(buttonOk);
        Font = new Font("Segoe UI", 10F);
        FormBorderStyle = FormBorderStyle.FixedDialog;
        MaximizeBox = false;
        MinimizeBox = false;
        Name = "FormAbout";
        ShowIcon = false;
        ShowInTaskbar = false;
        StartPosition = FormStartPosition.CenterParent;
        Text = "О программе";
        ResumeLayout(false);
    }

    private Label labelTitle;
    private Label labelAuthor;
    private Label labelInstructions;
    private Button buttonOk;
}
