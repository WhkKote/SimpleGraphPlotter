using System;
using System.Drawing;
using System.Globalization;
using System.Windows.Forms;

namespace GraphPlotter
{
    public class Form1 : Form
    {
        Label label;
        TextBox txtFunction;
        Button btnPlot, btnSettings;
        Panel panelGraph;

        double scale = 40;
        double offsetX = 0;
        double offsetY = 0;

        bool dragging = false;
        Point lastMouse;

        // Настройки графика
        double xMin = -10;
        double xMax = 10;
        double yMin = -10;
        double yMax = 10;
        bool showHover = true;

        PointF? hoverPoint = null;
        double hoverX, hoverY;

        public Form1()
        {
            this.Text = "Графопостроитель";
            this.Width = 900;
            this.Height = 600;

            label = new Label() { Text = "y =", Location = new Point(10, 15), AutoSize = true };
            txtFunction = new TextBox() { Location = new Point(40, 10), Width = 200, Text = "x^2" };
            btnPlot = new Button() { Text = "Построить", Location = new Point(260, 8) };
            btnSettings = new Button() { Text = "Настройки", Location = new Point(360, 8) };

            btnPlot.Click += BtnPlot_Click;
            btnSettings.Click += BtnSettings_Click;

            panelGraph = new Panel() { Location = new Point(10, 40), Width = 860, Height = 500, BorderStyle = BorderStyle.FixedSingle };
            panelGraph.Paint += PanelGraph_Paint;
            panelGraph.MouseWheel += PanelGraph_MouseWheel;
            panelGraph.MouseDown += PanelGraph_MouseDown;
            panelGraph.MouseMove += PanelGraph_MouseMove;
            panelGraph.MouseUp += PanelGraph_MouseUp;
            panelGraph.MouseMove += PanelGraph_MouseHover;

            this.Controls.Add(label);
            this.Controls.Add(txtFunction);
            this.Controls.Add(btnPlot);
            this.Controls.Add(btnSettings);
            this.Controls.Add(panelGraph);

            panelGraph.Focus();
        }

        private void BtnPlot_Click(object sender, EventArgs e)
        {
            string func = txtFunction.Text.Trim();
            if (string.IsNullOrEmpty(func))
            {
                MessageBox.Show("Введите функцию!", "Ошибка", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }

            try
            {
                double test = EvalExpression(func, (xMin + xMax) / 2); // проверяем хотя бы один X
                if (double.IsNaN(test))
                {
                    MessageBox.Show("Функция не может быть вычислена. Проверьте синтаксис.", "Ошибка", MessageBoxButtons.OK, MessageBoxIcon.Error);
                    return;
                }
            }
            catch (Exception ex)
            {
                MessageBox.Show("Ошибка при разборе функции:\n" + ex.Message, "Ошибка", MessageBoxButtons.OK, MessageBoxIcon.Error);
                return;
            }

            panelGraph.Invalidate();
        }

        private void BtnSettings_Click(object sender, EventArgs e)
        {
            GraphSettingsForm settingsForm = new GraphSettingsForm(xMin, xMax, yMin, yMax, showHover);
            if (settingsForm.ShowDialog() == DialogResult.OK)
            {
                xMin = settingsForm.XMin;
                xMax = settingsForm.XMax;
                yMin = settingsForm.YMin;
                yMax = settingsForm.YMax;
                showHover = settingsForm.ShowHover;
                panelGraph.Invalidate();
            }
        }

        private double EvalExpression(string expr, double x)
        {
            try
            {
                expr = expr.Replace("x", x.ToString(CultureInfo.InvariantCulture));
                expr = expr.Replace("|", "abs");
                double y = Eval(expr);
                if (double.IsInfinity(y) || double.IsNaN(y) || Math.Abs(y) > 1e6) return double.NaN;
                return y;
            }
            catch { return double.NaN; }
        }

        private double Eval(string s)
        {
            s = s.Replace(" ", "");
            while (s.Contains("("))
            {
                int start = s.LastIndexOf('(');
                int end = s.IndexOf(')', start);
                if (end < 0) throw new Exception("Некорректные скобки");
                string inner = s.Substring(start + 1, end - start - 1);
                double val = Eval(inner);
                s = s.Substring(0, start) + val.ToString(CultureInfo.InvariantCulture) + s.Substring(end + 1);
            }

            if (s.StartsWith("sin")) return Math.Sin(Eval(s.Substring(3)));
            if (s.StartsWith("cos")) return Math.Cos(Eval(s.Substring(3)));
            if (s.StartsWith("tan")) return Math.Tan(Eval(s.Substring(3)));
            if (s.StartsWith("log")) return Math.Log(Eval(s.Substring(3)));
            if (s.StartsWith("sqrt")) return Math.Sqrt(Eval(s.Substring(4)));
            if (s.StartsWith("abs")) return Math.Abs(Eval(s.Substring(3)));

            for (int i = s.Length - 1; i >= 0; i--)
            {
                if (s[i] == '+') return Eval(s.Substring(0, i)) + Eval(s.Substring(i + 1));
                if (s[i] == '-' && i > 0) return Eval(s.Substring(0, i)) - Eval(s.Substring(i + 1));
            }

            for (int i = s.Length - 1; i >= 0; i--)
            {
                if (s[i] == '*') return Eval(s.Substring(0, i)) * Eval(s.Substring(i + 1));
                if (s[i] == '/') return Eval(s.Substring(0, i)) / Eval(s.Substring(i + 1));
            }

            int idx = s.LastIndexOf('^');
            if (idx >= 0)
            {
                double baseVal = Eval(s.Substring(0, idx));
                double expVal = Eval(s.Substring(idx + 1));
                if (baseVal < 0 && Math.Abs(expVal % 1) > 1e-9) return double.NaN;
                return Math.Pow(baseVal, expVal);
            }

            return double.Parse(s, CultureInfo.InvariantCulture);
        }

        private void PanelGraph_Paint(object sender, PaintEventArgs e)
        {
            Graphics g = e.Graphics;
            int w = panelGraph.Width;
            int h = panelGraph.Height;

            g.Clear(Color.White);

            int centerX = (int)(w / 2 + offsetX);
            int centerY = (int)(h / 2 + offsetY);

            Pen axisPen = new Pen(Color.Black, 2);
            Pen gridPen = new Pen(Color.LightGray, 1);
            Pen graphPen = new Pen(Color.Red, 2);
            Font font = new Font("Arial", 8);

            int step = (int)scale;

            // Сетка
            for (int i = centerX; i < w; i += step) g.DrawLine(gridPen, i, 0, i, h);
            for (int i = centerX; i > 0; i -= step) g.DrawLine(gridPen, i, 0, i, h);
            for (int i = centerY; i < h; i += step) g.DrawLine(gridPen, 0, i, w, i);
            for (int i = centerY; i > 0; i -= step) g.DrawLine(gridPen, 0, i, w, i);

            // Оси
            g.DrawLine(axisPen, 0, centerY, w, centerY);
            g.DrawLine(axisPen, centerX, 0, centerX, h);

            // График
            string func = txtFunction.Text;
            PointF? prev = null;
            float prevY = 0;

            double xStep = 1.0 / scale;
            for (double x = xMin; x <= xMax; x += xStep)
            {
                double y = EvalExpression(func, x);
                if (double.IsNaN(y) || y < yMin || y > yMax) { prev = null; continue; }

                float px = (float)(centerX + x * scale);
                float py = (float)(centerY - y * scale);

                if (prev.HasValue && Math.Abs(py - prevY) < panelGraph.Height)
                    g.DrawLine(graphPen, prev.Value, new PointF(px, py));
                else prev = null;

                prev = new PointF(px, py);
                prevY = py;
            }

            // Hover
            if (showHover && hoverPoint.HasValue)
            {
                string text = $"x={hoverX:0.0}, y={hoverY:0.0}";
                g.DrawString(text, font, Brushes.Blue, hoverPoint.Value.X + 5, hoverPoint.Value.Y - 15);
                g.DrawEllipse(Pens.Blue, hoverPoint.Value.X - 2, hoverPoint.Value.Y - 2, 4, 4);
            }
        }

        private void PanelGraph_MouseWheel(object sender, MouseEventArgs e)
        {
            scale *= (e.Delta > 0) ? 1.1 : 0.9;
            panelGraph.Invalidate();
        }

        private void PanelGraph_MouseDown(object sender, MouseEventArgs e)
        {
            dragging = true; lastMouse = e.Location;
        }

        private void PanelGraph_MouseMove(object sender, MouseEventArgs e)
        {
            if (dragging)
            {
                offsetX += e.X - lastMouse.X;
                offsetY += e.Y - lastMouse.Y;
                lastMouse = e.Location;
                panelGraph.Invalidate();
            }
        }

        private void PanelGraph_MouseHover(object sender, MouseEventArgs e)
        {
            if (!showHover) return;
            int centerX = (int)(panelGraph.Width / 2 + offsetX);
            int centerY = (int)(panelGraph.Height / 2 + offsetY);
            double x = (e.X - centerX) / scale;
            if (x < xMin || x > xMax) { hoverPoint = null; return; }
            double y = EvalExpression(txtFunction.Text, x);
            if (!double.IsNaN(y) && y >= yMin && y <= yMax)
            {
                hoverX = x; hoverY = y;
                hoverPoint = new PointF(e.X, (float)(centerY - y * scale));
                panelGraph.Invalidate();
            }
            else hoverPoint = null;
        }

        private void PanelGraph_MouseUp(object sender, MouseEventArgs e)
        {
            dragging = false;
        }
    }
}