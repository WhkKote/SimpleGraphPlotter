using System;
using System.Drawing;
using System.Windows.Forms;

namespace GraphPlotter
{
    public class GraphSettingsForm : Form
    {
        public double XMin { get; private set; }
        public double XMax { get; private set; }
        public double YMin { get; private set; }
        public double YMax { get; private set; }
        public bool ShowHover { get; private set; }

        NumericUpDown nudXMin, nudXMax, nudYMin, nudYMax;
        CheckBox cbHover;
        Button btnOk, btnCancel;

        public GraphSettingsForm(double xMin, double xMax, double yMin, double yMax, bool showHover)
        {
            this.Text = "Настройки графика";
            this.Size = new Size(300, 280); // Увеличил размер, чтобы кнопки помещались
            this.FormBorderStyle = FormBorderStyle.FixedDialog;
            this.MaximizeBox = false;
            this.MinimizeBox = false;
            this.StartPosition = FormStartPosition.CenterParent;

            Label lblXMin = new Label() { Text = "X Min:", Location = new Point(10, 20), AutoSize = true };
            nudXMin = new NumericUpDown() { Location = new Point(100, 20), Width = 150, Minimum = -1000, Maximum = 1000, DecimalPlaces = 1, Value = (decimal)xMin };

            Label lblXMax = new Label() { Text = "X Max:", Location = new Point(10, 60), AutoSize = true };
            nudXMax = new NumericUpDown() { Location = new Point(100, 60), Width = 150, Minimum = -1000, Maximum = 1000, DecimalPlaces = 1, Value = (decimal)xMax };

            Label lblYMin = new Label() { Text = "Y Min:", Location = new Point(10, 100), AutoSize = true };
            nudYMin = new NumericUpDown() { Location = new Point(100, 100), Width = 150, Minimum = -1000, Maximum = 1000, DecimalPlaces = 1, Value = (decimal)yMin };

            Label lblYMax = new Label() { Text = "Y Max:", Location = new Point(10, 140), AutoSize = true };
            nudYMax = new NumericUpDown() { Location = new Point(100, 140), Width = 150, Minimum = -1000, Maximum = 1000, DecimalPlaces = 1, Value = (decimal)yMax };

            cbHover = new CheckBox() { Text = "Показывать координаты при наведении", Location = new Point(10, 180), Width = 250, Checked = showHover };

            // Кнопки OK и Отмена
            btnOk = new Button() { Text = "OK", Location = new Point(40, 220), Width = 80 };
            btnCancel = new Button() { Text = "Отмена", Location = new Point(150, 220), Width = 80 };

            btnOk.Click += BtnOk_Click;
            btnCancel.Click += (s, e) => this.DialogResult = DialogResult.Cancel;

            this.Controls.Add(lblXMin);
            this.Controls.Add(nudXMin);
            this.Controls.Add(lblXMax);
            this.Controls.Add(nudXMax);
            this.Controls.Add(lblYMin);
            this.Controls.Add(nudYMin);
            this.Controls.Add(lblYMax);
            this.Controls.Add(nudYMax);
            this.Controls.Add(cbHover);
            this.Controls.Add(btnOk);
            this.Controls.Add(btnCancel);
        }

        private void BtnOk_Click(object sender, EventArgs e)
        {
            XMin = (double)nudXMin.Value;
            XMax = (double)nudXMax.Value;
            YMin = (double)nudYMin.Value;
            YMax = (double)nudYMax.Value;
            ShowHover = cbHover.Checked;
            this.DialogResult = DialogResult.OK; // Закрывает форму и возвращает значения
        }
    }
}