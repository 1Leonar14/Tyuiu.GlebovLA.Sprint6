using System.Globalization;
using Tyuiu.GlebovLA.Sprint6.Task5.V18.Lib;

namespace Tyuiu.GlebovLA.Sprint6.Task5.V18
{
    public partial class FormMain : Form
    {
        private double[] values = Array.Empty<double>();
        private readonly CultureInfo culture = CultureInfo.GetCultureInfo("ru-RU");

        public FormMain()
        {
            InitializeComponent();
            columnValue.DefaultCellStyle.Format = "F3";
            columnValue.DefaultCellStyle.FormatProvider = culture;
            graph.BackgroundImage = null;
            graph.Paint += DrawChart;
            graph.Resize += GraphResize;
        }

        private void GraphResize(object sender, EventArgs e)
        {
            graph.Invalidate();
        }

        private void buttonDone_Click(object sender, EventArgs e)
        {
            string path = Path.Combine(AppContext.BaseDirectory, "InPutFileTask5V18.txt");
            grid.Rows.Clear();
            graph.BackgroundImage = null;

            values = Array.Empty<double>();
            try
            {
                values = new DataService().LoadFromDataFile(path);
                for (int i = 0; i < values.Length; i++)
                    grid.Rows.Add(i, values[i]);
            }
            catch (Exception ex) when (ex is IOException || ex is UnauthorizedAccessException || ex is FormatException)
            {
                MessageBox.Show(this, ex.Message, "Ошибка чтения файла", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
            graph.Invalidate();
        }

        private void buttonOpen_Click(object sender, EventArgs e)
        {
            string path = Path.Combine(AppContext.BaseDirectory, "InPutFileTask5V18.txt");
            try
            {
                System.Diagnostics.Process.Start(new System.Diagnostics.ProcessStartInfo(path)
                {
                    UseShellExecute = true
                });
            }
            catch (System.ComponentModel.Win32Exception ex)
            {
                MessageBox.Show(this, ex.Message, "Не удалось открыть файл");
            }
        }

        private void buttonHelp_Click(object sender, EventArgs e)
        {
            MessageBox.Show(this, "Спринт 6 | Таск 5 | Вариант 18\r\nГлебов Леонид Александрович, ПКТБ-26-1",
                "Справка", MessageBoxButtons.OK, MessageBoxIcon.Information);
        }

        private void DrawChart(object sender, PaintEventArgs e)
        {
            if (values.Length == 0) return;
            Graphics g = e.Graphics;
            float scale = DeviceDpi / 96f;
            float left = 70 * scale, top = 24 * scale;
            float width = graph.ClientSize.Width - left - 36 * scale;
            float height = graph.ClientSize.Height - top - 58 * scale;
            if (width <= 0 || height <= 0) return;

            double min = Math.Min(0, Math.Floor(values.Min() / 5) * 5);
            double max = Math.Max(0, Math.Ceiling(values.Max() / 5) * 5);
            if (min == max) max = min + 1;
            float Y(double value) => top + (float)((max - value) / (max - min)) * height;

            int steps = (int)Math.Clamp((max - min) / 5, 1, 8);
            for (int j = 0; j <= steps; j++)
            {
                double tick = min + (max - min) * j / steps;
                float y = Y(tick);
                g.DrawLine(Pens.Black, left, y, left + width, y);
                string label = tick.ToString("0.##", culture);
                g.DrawString(label, Font, Brushes.Black, left - g.MeasureString(label, Font).Width - 5, y - Font.Height / 2f);
            }

            using var centered = new StringFormat { Alignment = StringAlignment.Center, LineAlignment = StringAlignment.Center };
            g.DrawString("Ось X", Font, Brushes.Black, left + width / 2, top + height + 40 * scale, centered);
            var state = g.Save();
            g.TranslateTransform(18 * scale, top + height / 2);
            g.RotateTransform(-90);
            g.DrawString("Ось Y", Font, Brushes.Black, 0f, 0f, centered);
            g.Restore(state);

            for (int i = 0; i <= values.Length; i++)
            {
                float x = left + width * i / values.Length;
                g.DrawLine(Pens.Black, x, top, x, top + height);
            }
            using var barBrush = new SolidBrush(Color.FromArgb(0, 170, 0));
            float zero = Y(0);
            float step = width / values.Length;
            for (int i = 0; i < values.Length; i++)
            {
                float center = left + (i + 0.5f) * step;
                float y = Y(values[i]);
                g.FillRectangle(barBrush, center - step * 0.39f,
                    Math.Min(y, zero), step * 0.78f, Math.Abs(y - zero));
                string number = i.ToString();
                g.DrawString(number, Font, Brushes.Black,
                    center - g.MeasureString(number, Font).Width / 2, top + height + 6);
            }
            g.DrawLine(Pens.DimGray, left, zero, left + width, zero);
        }
    }
}
