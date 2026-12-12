using Tyuiu.GlebovLA.Sprint6.Task4.V8.Lib;
namespace Tyuiu.GlebovLA.Sprint6.Task4.V8;
public partial class FormMain : Form
{
    private double[] values = Array.Empty<double>();
    private int first;
    public FormMain()
    {
        InitializeComponent();
        graph.Paint += GraphPaint;
        graph.Resize += GraphResize;
    }
    private void GraphResize(object? sender, EventArgs e) => graph.Invalidate();
    private void RunClick(object? sender, EventArgs e)
    {
        if (!int.TryParse(start.Text, out int a) || !int.TryParse(stop.Text, out int b) || a > b || a < -10000 || b > 10000)
        { MessageBox.Show("Введите корректный диапазон целых чисел."); return; }
        first = a;
        values = new DataService().GetMassFunction(a, b);
        output.Lines = values.Select((v,i) => $"f({a+i}) = {v:F2}").ToArray();
        save.Enabled = true;
        graph.Invalidate();
    }
    private void SaveClick(object? sender, EventArgs e)
    {
        using var dialog = new SaveFileDialog { FileName = "OutPutFileTask4V8.txt", Filter = "Текстовые файлы (*.txt)|*.txt" };
        if (dialog.ShowDialog() != DialogResult.OK) return;
        try { File.WriteAllLines(dialog.FileName, output.Lines); MessageBox.Show("Файл сохранён."); }
        catch (IOException ex) { MessageBox.Show(ex.Message); }
        catch (UnauthorizedAccessException ex) { MessageBox.Show(ex.Message); }
    }
    private void HelpClick(object? sender, EventArgs e) => MessageBox.Show("Глебов Леонид Александрович, ПКТБ-26-1\nСпринт 6, таск 4, вариант 8", "Справка");
    private void GraphPaint(object? sender, PaintEventArgs e)
    {
        var g = e.Graphics;
        g.SmoothingMode = System.Drawing.Drawing2D.SmoothingMode.AntiAlias;
        g.DrawString("График функции F(x)", Font, Brushes.DarkBlue, graph.Width / 2f - 75, 12);
        float left = 65, top = 45, width = graph.Width - 90, height = graph.Height - 90;
        if (width <= 0 || height <= 0) return;
        double min = values.Length == 0 ? -10 : Math.Min(0, values.Min());
        double max = values.Length == 0 ? 10 : Math.Max(0, values.Max());
        if (min == max) { min--; max++; }
        for (int i = 0; i <= 5; i++)
        {
            float y = top + height * i / 5;
            g.DrawLine(Pens.LightGray, left, y, left + width, y);
            g.DrawString((max - (max-min)*i/5).ToString("F1"), Font, Brushes.Black, 5, y-8);
        }
        g.DrawRectangle(Pens.Gray, left, top, width, height);
        if (values.Length == 0) return;
        var points = new PointF[values.Length];
        for (int i = 0; i < values.Length; i++)
        {
            float x = left + width * i / Math.Max(1, values.Length-1);
            float y = top + (float)((max-values[i])/(max-min))*height;
            points[i] = new PointF(x,y);
            if (i % Math.Max(1, values.Length/10) == 0) { g.DrawLine(Pens.LightGray,x,top,x,top+height); g.DrawString((first+i).ToString(),Font,Brushes.Black,x-8,top+height+5); }
        }
        using var pen = new Pen(Color.RoyalBlue, 2);
        if (points.Length > 1) g.DrawLines(pen, points);
        foreach (var p in points) g.FillEllipse(Brushes.RoyalBlue,p.X-3,p.Y-3,6,6);
    }
}
