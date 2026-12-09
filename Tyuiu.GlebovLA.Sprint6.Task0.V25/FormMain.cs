namespace Tyuiu.GlebovLA.Sprint6.Task0.V25
{
    partial class FormMain
    {
        /// <summary>
        ///  Required designer variable.
        /// </summary>
        private System.ComponentModel.IContainer components = null;

        /// <summary>
        ///  Clean up any resources being used.
        /// </summary>
        /// <param name="disposing">true if managed resources should be disposed; otherwise, false.</param>
        protected override void Dispose(bool disposing)
        {
            if (disposing && (components != null))
            {
                components.Dispose();
            }
            base.Dispose(disposing);
        }

        #region Windows Form Designer generated code

        /// <summary>
        ///  Required method for Designer support - do not modify
        ///  the contents of this method with the code editor.
        /// </summary>
        private void InitializeComponent()
        {
            System.ComponentModel.ComponentResourceManager resources = new System.ComponentModel.ComponentResourceManager(typeof(FormMain));
            groupBoxTask = new GroupBox();
            pictureBoxFormula = new PictureBox();
            labelTask = new Label();
            groupBoxInPutData = new GroupBox();
            textBoxVarX = new TextBox();
            labelVarX = new Label();
            groupBoxOutPutData = new GroupBox();
            textBoxResult = new TextBox();
            labelResult = new Label();
            buttonDone = new Button();
            buttonHelp = new Button();
            groupBoxTask.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)pictureBoxFormula).BeginInit();
            groupBoxInPutData.SuspendLayout();
            groupBoxOutPutData.SuspendLayout();
            SuspendLayout();
            // 
            // groupBoxTask
            // 
            groupBoxTask.Controls.Add(pictureBoxFormula);
            groupBoxTask.Controls.Add(labelTask);
            groupBoxTask.Location = new Point(12, 12);
            groupBoxTask.Name = "groupBoxTask";
            groupBoxTask.Size = new Size(520, 200);
            groupBoxTask.TabIndex = 0;
            groupBoxTask.TabStop = false;
            groupBoxTask.Text = "Условие";
            // 
            // pictureBoxFormula
            // 
            pictureBoxFormula.Image = (Image)resources.GetObject("pictureBoxFormula.Image");
            pictureBoxFormula.Location = new Point(365, 25);
            pictureBoxFormula.Name = "pictureBoxFormula";
            pictureBoxFormula.Size = new Size(140, 85);
            pictureBoxFormula.SizeMode = PictureBoxSizeMode.Zoom;
            pictureBoxFormula.TabIndex = 1;
            pictureBoxFormula.TabStop = false;
            pictureBoxFormula.Click += pictureBoxFormula_Click;
            // 
            // labelTask
            // 
            labelTask.Location = new Point(10, 25);
            labelTask.Name = "labelTask";
            labelTask.Size = new Size(340, 120);
            labelTask.TabIndex = 0;
            labelTask.Text = "Дано выражение, вычислить его значение при x = 3, результат вывести в TextBox. Округлить до трёх знаков после запятой.";
            // 
            // groupBoxInPutData
            // 
            groupBoxInPutData.Controls.Add(textBoxVarX);
            groupBoxInPutData.Controls.Add(labelVarX);
            groupBoxInPutData.Location = new Point(12, 225);
            groupBoxInPutData.Name = "groupBoxInPutData";
            groupBoxInPutData.Size = new Size(295, 85);
            groupBoxInPutData.TabIndex = 1;
            groupBoxInPutData.TabStop = false;
            groupBoxInPutData.Text = "Ввод данных";
            // 
            // textBoxVarX
            // 
            textBoxVarX.Location = new Point(10, 42);
            textBoxVarX.Name = "textBoxVarX";
            textBoxVarX.Size = new Size(140, 27);
            textBoxVarX.TabIndex = 1;
            textBoxVarX.TextChanged += textBoxVarX_TextChanged;
            textBoxVarX.KeyPress += textBoxVarX_KeyPress;
            // 
            // labelVarX
            // 
            labelVarX.AutoSize = true;
            labelVarX.Location = new Point(10, 22);
            labelVarX.Name = "labelVarX";
            labelVarX.Size = new Size(114, 20);
            labelVarX.TabIndex = 0;
            labelVarX.Text = "Переменная X:";
            labelVarX.Click += label1_Click;
            // 
            // groupBoxOutPutData
            // 
            groupBoxOutPutData.Controls.Add(textBoxResult);
            groupBoxOutPutData.Controls.Add(labelResult);
            groupBoxOutPutData.Location = new Point(318, 225);
            groupBoxOutPutData.Name = "groupBoxOutPutData";
            groupBoxOutPutData.Size = new Size(214, 85);
            groupBoxOutPutData.TabIndex = 2;
            groupBoxOutPutData.TabStop = false;
            groupBoxOutPutData.Text = "Вывод данных";
            // 
            // textBoxResult
            // 
            textBoxResult.Location = new Point(10, 42);
            textBoxResult.Name = "textBoxResult";
            textBoxResult.ReadOnly = true;
            textBoxResult.Size = new Size(190, 27);
            textBoxResult.TabIndex = 1;
            // 
            // labelResult
            // 
            labelResult.AutoSize = true;
            labelResult.Location = new Point(10, 22);
            labelResult.Name = "labelResult";
            labelResult.Size = new Size(78, 20);
            labelResult.TabIndex = 0;
            labelResult.Text = "Результат:";
            // 
            // buttonDone
            // 
            buttonDone.Location = new Point(382, 322);
            buttonDone.Name = "buttonDone";
            buttonDone.Size = new Size(150, 35);
            buttonDone.TabIndex = 3;
            buttonDone.Text = "Выполнить";
            buttonDone.UseVisualStyleBackColor = true;
            buttonDone.Click += buttonDone_Click;
            // 
            // buttonHelp
            // 
            buttonHelp.Location = new Point(337, 322);
            buttonHelp.Name = "buttonHelp";
            buttonHelp.Size = new Size(35, 35);
            buttonHelp.TabIndex = 4;
            buttonHelp.Text = "?";
            buttonHelp.UseVisualStyleBackColor = true;
            buttonHelp.Click += buttonHelp_Click;
            // 
            // FormMain
            // 
            AutoScaleDimensions = new SizeF(8F, 20F);
            AutoScaleMode = AutoScaleMode.Font;
            ClientSize = new Size(542, 383);
            Controls.Add(buttonHelp);
            Controls.Add(buttonDone);
            Controls.Add(groupBoxOutPutData);
            Controls.Add(groupBoxInPutData);
            Controls.Add(groupBoxTask);
            Font = new Font("Segoe UI", 9F, FontStyle.Regular, GraphicsUnit.Point, 204);
            FormBorderStyle = FormBorderStyle.FixedSingle;
            MinimizeBox = false;
            Name = "FormMain";
            StartPosition = FormStartPosition.CenterScreen;
            Text = "Спринт 6 | Таск 0 | Вариант 25 | Глебов Л.А.";
            groupBoxTask.ResumeLayout(false);
            ((System.ComponentModel.ISupportInitialize)pictureBoxFormula).EndInit();
            groupBoxInPutData.ResumeLayout(false);
            groupBoxInPutData.PerformLayout();
            groupBoxOutPutData.ResumeLayout(false);
            groupBoxOutPutData.PerformLayout();
            ResumeLayout(false);
        }

        #endregion

        private GroupBox groupBoxTask;
        private PictureBox pictureBoxFormula;
        private Label labelTask;
        private GroupBox groupBoxInPutData;
        private Label labelVarX;
        private TextBox textBoxVarX;
        private GroupBox groupBoxOutPutData;
        private TextBox textBoxResult;
        private Label labelResult;
        private Button buttonDone;
        private Button buttonHelp;
    }
}
