using System.Drawing;
using System.Windows.Forms;

namespace middb26_2025ga32.Forms
{
    // Base form to apply a forest-green + beige themed UI styling
    public class BaseForm : Form
    {
        protected readonly Color Beige = Color.FromArgb(245, 245, 220); // beige (backup)
        protected readonly Color BeigeBackground; // alias to keep compatibility with previous name
        // Very dark green for accents / headers
        protected readonly Color AccentGreen = Color.FromArgb(6, 35, 20);
        protected readonly Color DarkGreen = Color.FromArgb(10, 60, 40);
        // Midnight navy primary background
        protected readonly Color DarkBlue = Color.FromArgb(3, 12, 28);
        protected readonly Color AccentGold = Color.FromArgb(212, 175, 55);
        // High-contrast text color for readability on dark background
        protected readonly Color HighContrastText = Color.WhiteSmoke;

        public BaseForm()
        {
            BeigeBackground = Beige;
            BackColor = DarkBlue;
            ForeColor = HighContrastText;
            Font = new Font("Segoe UI", 9F);
            StartPosition = FormStartPosition.CenterScreen;

            // Header bar with icon and title
            var header = new Panel { Dock = DockStyle.Top, Height = 64, BackColor = AccentGreen };
            var lbl = new Label
            {
                Text = Application.ProductName,
                ForeColor = HighContrastText,
                Font = new Font("Segoe UI", 14F, FontStyle.Bold),
                AutoSize = false,
                TextAlign = ContentAlignment.MiddleLeft,
                Dock = DockStyle.Fill,
                Padding = new Padding(12, 0, 0, 0)
            };

            var pic = new PictureBox
            {
                Size = new Size(48, 48),
                Location = new Point(8, 8),
                SizeMode = PictureBoxSizeMode.StretchImage,
                Image = SystemIcons.Application.ToBitmap()
            };

            header.Controls.Add(lbl);
            header.Controls.Add(pic);
            Controls.Add(header);
        }

        protected void StyleButton(Button btn)
        {
            btn.BackColor = AccentGreen;
            btn.ForeColor = HighContrastText;
            btn.FlatStyle = FlatStyle.Flat;
            btn.FlatAppearance.BorderSize = 0;
            btn.Font = new Font("Segoe UI", 9F, FontStyle.Bold);
        }

        protected void StyleDataGridView(DataGridView dgv)
        {
            dgv.EnableHeadersVisualStyles = false;
            dgv.ColumnHeadersDefaultCellStyle.BackColor = AccentGreen;
            dgv.ColumnHeadersDefaultCellStyle.ForeColor = HighContrastText;
            dgv.ColumnHeadersDefaultCellStyle.Font = new Font("Segoe UI", 9F, FontStyle.Bold);
            dgv.BackgroundColor = DarkBlue;
            dgv.RowTemplate.Height = 28;
            dgv.GridColor = Color.LightGray;
            dgv.DefaultCellStyle.SelectionBackColor = Color.FromArgb(30, 60, 110);
            dgv.DefaultCellStyle.ForeColor = HighContrastText;
            dgv.RowHeadersDefaultCellStyle.ForeColor = HighContrastText;
        }
    }
}