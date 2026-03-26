using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;
using middb26_2025ga32.Forms;
using System.Drawing.Drawing2D;

namespace middb26_2025ga32
{
    public partial class Form1 : Forms.BaseForm
    {

        public Form1()
        {
            InitializeComponent();
            try
            {
                using (var conn = DatabaseHelper.Instance.getConnection())
                {
                    // Connection successful; no message shown and no seed/insert operations performed.
                }
            }
            catch (Exception ex)
            {
                MessageBox.Show($"Connection failed: {ex.Message}", "DB Connection", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }

            // Add a button to open Students management
            var btnStudents = new Button { Text = "Students", Left = 20, Top = 80, Width = 140, Height = 48 };
            btnStudents.Click += (s, e) => { var f = new StudentsForm(); f.ShowDialog(); };
            StyleButton(btnStudents);
            btnStudents.ForeColor = Color.WhiteSmoke;

            // Add a subtle illustration (small icon) on the main form
            var pic = new PictureBox { Left = 200, Top = 80, Width = 64, Height = 64, SizeMode = PictureBoxSizeMode.StretchImage };
            try { pic.Image = SystemIcons.Application.ToBitmap(); } catch { }

            this.BackColor = Color.FromArgb(3, 12, 28); // midnight navy background
            this.ForeColor = Color.WhiteSmoke; // high contrast text

            Controls.Add(btnStudents);
            Controls.Add(pic);
        }

    }
}
 