using System.Drawing;
using System.Windows.Forms;

namespace Tyuiu.GlebovLA.Sprint6.Task7.V28;

partial class FormAbout
{
    private Label labelTitle;
    private Label labelInfo;
    private Button buttonOK;

    private void InitializeComponent()
    {
        labelTitle = new Label();
        labelInfo = new Label();
        buttonOK = new Button();
        SuspendLayout();
        //
        // labelTitle
        //
        labelTitle.Font = new Font("Segoe UI", 12F, FontStyle.Bold);
        labelTitle.Location = new Point(18, 16);
        labelTitle.Size = new Size(440, 35);
        labelTitle.Text = "Спринт 6. Задание 7. Вариант 28";
        labelTitle.Name = "labelTitle";
        //
        // labelInfo
        //
        labelInfo.Location = new Point(20, 57);
        labelInfo.Size = new Size(444, 193);
        labelInfo.Name = "labelInfo";
        labelInfo.Text = "Разработчик: Глебов Л. А.\r\nТюменский индустриальный университет\r\n\r\nОткрой CSV с целыми числами. Нажми кнопку со стрелкой, чтобы обработать седьмую строку. Для сравнения она выделена в обеих таблицах.\r\n\r\nНажми кнопку с дискетой, чтобы сохранить результат. Разделитель чисел — точка с запятой или запятая.";
        //
        // buttonOK
        //
        buttonOK.DialogResult = DialogResult.OK;
        buttonOK.Location = new Point(365, 263);
        buttonOK.Name = "buttonOK";
        buttonOK.Size = new Size(98, 34);
        buttonOK.Text = "ОК";
        buttonOK.UseVisualStyleBackColor = true;
        //
        // FormAbout
        //
        AcceptButton = buttonOK;
        CancelButton = buttonOK;
        AutoScaleDimensions = new SizeF(96F, 96F);
        AutoScaleMode = AutoScaleMode.Dpi;
        ClientSize = new Size(485, 315);
        Controls.Add(labelTitle);
        Controls.Add(labelInfo);
        Controls.Add(buttonOK);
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
}
