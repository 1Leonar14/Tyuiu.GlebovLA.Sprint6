namespace Tyuiu.GlebovLA.Sprint6.Task5.V18
{
    partial class FormMain
    {
        private System.ComponentModel.IContainer components = null;

        protected override void Dispose(bool disposing)
        {
            if (disposing && components != null)
                components.Dispose();
            base.Dispose(disposing);
        }

        private void InitializeComponent()
        {
            System.ComponentModel.ComponentResourceManager resources = new System.ComponentModel.ComponentResourceManager(typeof(FormMain));
            groupBoxTask = new GroupBox();
            labelTask = new Label();
            buttonDone = new Button();
            buttonOpen = new Button();
            buttonHelp = new Button();
            groupBoxResult = new GroupBox();
            grid = new DataGridView();
            graph = new Panel();
            columnNumber = new DataGridViewTextBoxColumn();
            columnValue = new DataGridViewTextBoxColumn();
            groupBoxTask.SuspendLayout();
            groupBoxResult.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)grid).BeginInit();
            SuspendLayout();
            groupBoxTask.Controls.Add(labelTask);
            groupBoxTask.Location = new Point(6, 3);
            groupBoxTask.Name = "groupBoxTask";
            groupBoxTask.Size = new Size(524, 83);
            groupBoxTask.TabIndex = 0;
            groupBoxTask.Text = "Условие:";
            groupBoxTask.TabStop = false;
            labelTask.Location = new Point(8, 18);
            labelTask.Name = "labelTask";
            labelTask.Size = new Size(509, 59);
            labelTask.TabIndex = 1;
            labelTask.Text = "Прочитать данные из файла InPutFileTask5V18.txt. Вывести в DataGridView все вещественные числа. Построить диаграмму по этим значениям. Округлить до трёх знаков после запятой.";
            buttonDone.Location = new Point(543, 13);
            buttonDone.Name = "buttonDone";
            buttonDone.Size = new Size(89, 65);
            buttonDone.TabIndex = 2;
            buttonDone.Text = "Выполнить";
            buttonDone.BackColor = Color.Green;
            buttonDone.UseVisualStyleBackColor = false;
            buttonDone.Click += buttonDone_Click;
            buttonOpen.Location = new Point(640, 13);
            buttonOpen.Name = "buttonOpen";
            buttonOpen.Size = new Size(89, 65);
            buttonOpen.TabIndex = 3;
            buttonOpen.Text = "Открыть\r\nфайл";
            buttonOpen.BackColor = Color.RoyalBlue;
            buttonOpen.UseVisualStyleBackColor = false;
            buttonOpen.Click += buttonOpen_Click;
            buttonHelp.Location = new Point(737, 13);
            buttonHelp.Name = "buttonHelp";
            buttonHelp.Size = new Size(89, 65);
            buttonHelp.TabIndex = 4;
            buttonHelp.Text = "Справка";
            buttonHelp.BackColor = Color.DodgerBlue;
            buttonHelp.UseVisualStyleBackColor = false;
            buttonHelp.Click += buttonHelp_Click;
            groupBoxResult.Controls.Add(grid);
            groupBoxResult.Location = new Point(0, 93);
            groupBoxResult.Name = "groupBoxResult";
            groupBoxResult.Size = new Size(163, 457);
            groupBoxResult.TabIndex = 5;
            groupBoxResult.Text = "Вывод данных:";
            groupBoxResult.TabStop = false;
            grid.Location = new Point(4, 19);
            grid.Name = "grid";
            grid.Size = new Size(155, 434);
            grid.TabIndex = 6;
            grid.ColumnHeadersVisible = false;
            grid.AllowUserToAddRows = false;
            grid.AllowUserToDeleteRows = false;
            grid.AllowUserToResizeRows = false;
            grid.ReadOnly = true;
            grid.RowHeadersVisible = false;
            grid.BackgroundColor = SystemColors.AppWorkspace;
            grid.AutoSizeColumnsMode = DataGridViewAutoSizeColumnsMode.None;
            grid.Columns.AddRange(new DataGridViewColumn[] { columnNumber, columnValue });
            columnNumber.Name = "columnNumber";
            columnNumber.HeaderText = "№";
            columnNumber.Width = 32;
            columnNumber.ReadOnly = true;
            columnNumber.SortMode = DataGridViewColumnSortMode.NotSortable;
            columnValue.Name = "columnValue";
            columnValue.HeaderText = "Значение";
            columnValue.Width = 76;
            columnValue.ReadOnly = true;
            columnValue.SortMode = DataGridViewColumnSortMode.NotSortable;
            graph.Location = new Point(166, 94);
            graph.Name = "graph";
            graph.Size = new Size(670, 456);
            graph.TabIndex = 7;
            graph.BackColor = Color.White;
            graph.BackgroundImage = (Image)resources.GetObject("graph.BackgroundImage");
            graph.BackgroundImageLayout = ImageLayout.Stretch;
            AutoScaleDimensions = new SizeF(7F, 15F);
            AutoScaleMode = AutoScaleMode.Font;
            ClientSize = new Size(836, 550);
            FormBorderStyle = FormBorderStyle.FixedSingle;
            MaximizeBox = false;
            Name = "FormMain";
            StartPosition = FormStartPosition.CenterScreen;
            Text = "Спринт 6 | Таск 5 | Вариант 18 | Глебов Л.А. | ПКТБ-26-1";
            Controls.Add(groupBoxTask);
            Controls.Add(buttonDone);
            Controls.Add(buttonOpen);
            Controls.Add(buttonHelp);
            Controls.Add(groupBoxResult);
            Controls.Add(graph);
            groupBoxTask.ResumeLayout(false);
            groupBoxResult.ResumeLayout(false);
            ((System.ComponentModel.ISupportInitialize)grid).EndInit();
            ResumeLayout(false);
        }

        private GroupBox groupBoxTask;
        private Label labelTask;
        private Button buttonDone;
        private Button buttonOpen;
        private Button buttonHelp;
        private GroupBox groupBoxResult;
        private DataGridView grid;
        private Panel graph;
        private DataGridViewTextBoxColumn columnNumber;
        private DataGridViewTextBoxColumn columnValue;
    }
}
