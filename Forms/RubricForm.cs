using System;
using System.Drawing;
using System.Linq;
using System.Windows.Forms;
using middb26_2025ga32.Models;
using middb26_2025ga32.Repositories;

namespace middb26_2025ga32.Forms
{
    public class RubricForm : BaseForm
    {
        private DataGridView dgv;
        private RoundButton btnAdd, btnEdit, btnDelete, btnLevels;
        private RubricRepository repo = new RubricRepository();

        private static readonly Color Beige    = Color.FromArgb(210, 190, 140);
        private static readonly Color BeigeTxt = Color.FromArgb(3, 12, 28);

        public RubricForm()
        {
            Text = "Manage Rubrics"; Width = 820; Height = 600;

            dgv = new DataGridView
            {
                Left = 10, Top = 74, Width = 780, Height = 450,
                ReadOnly = true, AutoGenerateColumns = true,
                SelectionMode = DataGridViewSelectionMode.FullRowSelect,
                MultiSelect = false, AllowUserToAddRows = false,
                AutoSizeColumnsMode = DataGridViewAutoSizeColumnsMode.Fill
            };
            StyleDataGridView(dgv);
            dgv.RowsDefaultCellStyle.BackColor          = Color.FromArgb(250, 245, 230);
            dgv.RowsDefaultCellStyle.ForeColor          = Color.Black;
            dgv.AlternatingRowsDefaultCellStyle.BackColor = Color.FromArgb(235, 228, 210);
            dgv.AlternatingRowsDefaultCellStyle.ForeColor = Color.Black;
            dgv.DefaultCellStyle.SelectionBackColor     = Color.FromArgb(30, 60, 110);
            dgv.DefaultCellStyle.SelectionForeColor     = Color.WhiteSmoke;
            dgv.DefaultCellStyle.ForeColor              = Color.Black;

            int btnTop = 534, btnW = 130, btnH = 40;
            btnAdd    = Btn("+ Add",          10,  btnTop, btnW, btnH, Beige,                  BeigeTxt);
            btnEdit   = Btn("✎ Edit",          155, btnTop, btnW, btnH, Beige,                  BeigeTxt);
            btnDelete = Btn("✕ Delete",        300, btnTop, btnW, btnH, Color.FromArgb(160,40,40), Color.WhiteSmoke);
            btnLevels = Btn("⚙ Rubric Levels", 445, btnTop, 150, btnH, Beige,                  BeigeTxt);

            btnAdd.Click    += (s, e) => { if (new RubricEditForm().ShowDialog() == DialogResult.OK) LoadData(); };
            btnEdit.Click   += (s, e) => EditSelected();
            btnDelete.Click += (s, e) => DeleteSelected();
            btnLevels.Click += (s, e) => {
                var r = Selected(); if (r == null) return;
                new RubricLevelForm(r.Id, r.Details).ShowDialog();
            };
            dgv.DoubleClick += (s, e) => EditSelected();

            Controls.Add(dgv);
            Controls.Add(btnAdd); Controls.Add(btnEdit); Controls.Add(btnDelete); Controls.Add(btnLevels);
            Load += (s, e) => LoadData();
        }

        private RoundButton Btn(string text, int x, int y, int w, int h, Color bg, Color fg)
        {
            var btn = new RoundButton { Text = text, Left = x, Top = y, Width = w, Height = h };
            btn.BackColor = bg; btn.ForeColor = fg;
            btn.FlatStyle = FlatStyle.Flat; btn.FlatAppearance.BorderSize = 0;
            btn.Font = new Font("Segoe UI", 9.5F, FontStyle.Bold); btn.Cursor = Cursors.Hand;
            return btn;
        }

        private void EditSelected()
        {
            var r = Selected(); if (r == null) return;
            if (new RubricEditForm(r.Id).ShowDialog() == DialogResult.OK) LoadData();
        }

        private void DeleteSelected()
        {
            var r = Selected(); if (r == null) return;
            if (MessageBox.Show($"Delete rubric '{r.Details}'?", "Confirm", MessageBoxButtons.YesNo, MessageBoxIcon.Warning) == DialogResult.Yes)
            {
                try { repo.Delete(r.Id); LoadData(); }
                catch (Exception ex) { MessageBox.Show(ex.Message, "Error", MessageBoxButtons.OK, MessageBoxIcon.Error); }
            }
        }

        private Rubric Selected()
        {
            if (dgv.SelectedRows.Count == 0) { MessageBox.Show("Select a rubric first.", "Info", MessageBoxButtons.OK, MessageBoxIcon.Information); return null; }
            return dgv.SelectedRows[0].DataBoundItem as Rubric;
        }

        private void LoadData()
        {
            try { dgv.DataSource = repo.GetAll().ToList(); if (dgv.Rows.Count > 0) dgv.ClearSelection(); }
            catch (Exception ex) { MessageBox.Show(ex.Message, "Error", MessageBoxButtons.OK, MessageBoxIcon.Error); }
        }
    }
}
