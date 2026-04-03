using System;
using System.Drawing;
using System.Drawing.Drawing2D;
using System.Linq;
using System.Windows.Forms;
using middb26_2025ga32.Models;
using middb26_2025ga32.Repositories;

namespace middb26_2025ga32.Forms
{
    public class StudentsForm : BaseForm
    {
        private DataGridView dgv;
        private RoundButton btnAdd, btnEdit, btnDelete;
        private StudentRepository repo = new StudentRepository();

        public StudentsForm()
        {
            Text = "Manage Students";
            Width = 920;
            Height = 660;

            // Grid
            dgv = new DataGridView
            {
                Left = 10, Top = 74, Width = 880, Height = 490,
                ReadOnly = true,
                AutoGenerateColumns = true,
                SelectionMode = DataGridViewSelectionMode.FullRowSelect,
                MultiSelect = false,
                AllowUserToAddRows = false,
                AutoSizeColumnsMode = DataGridViewAutoSizeColumnsMode.Fill
            };
            StyleDataGridView(dgv);
            dgv.RowsDefaultCellStyle.BackColor = Color.FromArgb(250, 245, 230);
            dgv.RowsDefaultCellStyle.ForeColor = Color.Black;
            dgv.AlternatingRowsDefaultCellStyle.BackColor = Color.FromArgb(235, 228, 210);
            dgv.AlternatingRowsDefaultCellStyle.ForeColor = Color.Black;
            dgv.DefaultCellStyle.SelectionBackColor = Color.FromArgb(30, 60, 110);
            dgv.DefaultCellStyle.SelectionForeColor = Color.WhiteSmoke;
            dgv.DefaultCellStyle.ForeColor = Color.Black;

            // Rounded buttons — Add/Edit in beige, Delete in red
            int btnTop = 578, btnW = 130, btnH = 40;
            btnAdd    = new RoundButton { Text = "+ Add",    Left = 10,  Top = btnTop, Width = btnW, Height = btnH };
            btnEdit   = new RoundButton { Text = "✎ Edit",   Left = 155, Top = btnTop, Width = btnW, Height = btnH };
            btnDelete = new RoundButton { Text = "✕ Delete", Left = 300, Top = btnTop, Width = btnW, Height = btnH };

            ApplyButtonStyle(btnAdd,    Color.FromArgb(210, 190, 140), Color.FromArgb(3, 12, 28));
            ApplyButtonStyle(btnEdit,   Color.FromArgb(210, 190, 140), Color.FromArgb(3, 12, 28));
            ApplyButtonStyle(btnDelete, Color.FromArgb(160, 40, 40),   Color.WhiteSmoke);

            btnAdd.Click    += (s, e) => { if (new StudentEditForm().ShowDialog() == DialogResult.OK) LoadData(); };
            btnEdit.Click   += (s, e) => EditSelected();
            btnDelete.Click += (s, e) => DeleteSelected();
            dgv.DoubleClick += (s, e) => EditSelected();

            Controls.Add(dgv);
            Controls.Add(btnAdd);
            Controls.Add(btnEdit);
            Controls.Add(btnDelete);

            Load += (s, e) => LoadData();
        }

        private void ApplyButtonStyle(RoundButton btn, Color bg, Color fg)
        {
            btn.BackColor = bg;
            btn.ForeColor = fg;
            btn.FlatStyle = FlatStyle.Flat;
            btn.FlatAppearance.BorderSize = 0;
            btn.Font   = new Font("Segoe UI", 9.5F, FontStyle.Bold);
            btn.Cursor = Cursors.Hand;
        }

        private void EditSelected()
        {
            var student = SelectedStudent();
            if (student == null) return;
            if (new StudentEditForm(student.Id).ShowDialog() == DialogResult.OK) LoadData();
        }

        private void DeleteSelected()
        {
            var student = SelectedStudent();
            if (student == null) return;
            if (MessageBox.Show($"Delete '{student.FirstName} {student.LastName}'?", "Confirm",
                MessageBoxButtons.YesNo, MessageBoxIcon.Warning) == DialogResult.Yes)
            {
                try { repo.Delete(student.Id); LoadData(); }
                catch (Exception ex) { MessageBox.Show(ex.Message, "Error", MessageBoxButtons.OK, MessageBoxIcon.Error); }
            }
        }

        private Student SelectedStudent()
        {
            if (dgv.SelectedRows.Count == 0)
            {
                MessageBox.Show("Please select a student first.", "Info", MessageBoxButtons.OK, MessageBoxIcon.Information);
                return null;
            }
            return dgv.SelectedRows[0].DataBoundItem as Student;
        }

        private void LoadData()
        {
            try
            {
                dgv.DataSource = repo.GetAll().ToList();
                if (dgv.Rows.Count > 0) dgv.ClearSelection();
            }
            catch (Exception ex)
            {
                MessageBox.Show(ex.Message, "Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }
    }

    // Reusable rounded button — clean pill shape, no irregular edges
    public class RoundButton : Button
    {
        // Radius is capped at half the button height to prevent distortion
        private int Radius => Math.Min(12, Height / 2);

        public RoundButton()
        {
            SetStyle(ControlStyles.UserPaint | ControlStyles.AllPaintingInWmPaint | ControlStyles.OptimizedDoubleBuffer, true);
        }

        protected override void OnPaint(PaintEventArgs e)
        {
            var g = e.Graphics;
            g.SmoothingMode = SmoothingMode.AntiAlias;
            g.PixelOffsetMode = System.Drawing.Drawing2D.PixelOffsetMode.HighQuality;

            var rect = new Rectangle(1, 1, Width - 2, Height - 2);
            int r = Radius;

            using (var path = BuildPath(rect, r))
            {
                // Fill
                using (var brush = new SolidBrush(BackColor))
                    g.FillPath(brush, path);

                // Hover tint
                if (ClientRectangle.Contains(PointToClient(Cursor.Position)))
                    using (var brush = new SolidBrush(Color.FromArgb(30, 255, 255, 255)))
                        g.FillPath(brush, path);
            }

            // Text — centered
            var sf = new StringFormat { Alignment = StringAlignment.Center, LineAlignment = StringAlignment.Center, FormatFlags = StringFormatFlags.NoWrap };
            using (var brush = new SolidBrush(ForeColor))
                g.DrawString(Text, Font, brush, new RectangleF(0, 0, Width, Height), sf);
        }

        protected override void OnMouseEnter(EventArgs e) { base.OnMouseEnter(e); Invalidate(); }
        protected override void OnMouseLeave(EventArgs e) { base.OnMouseLeave(e); Invalidate(); }
        protected override void OnResize(EventArgs e)     { base.OnResize(e);     Invalidate(); }

        private static GraphicsPath BuildPath(Rectangle r, int radius)
        {
            int d = radius * 2;
            var path = new GraphicsPath();
            path.AddArc(r.X,             r.Y,              d, d, 180, 90);
            path.AddArc(r.Right - d,     r.Y,              d, d, 270, 90);
            path.AddArc(r.Right - d,     r.Bottom - d,     d, d,   0, 90);
            path.AddArc(r.X,             r.Bottom - d,     d, d,  90, 90);
            path.CloseFigure();
            return path;
        }
    }
}
