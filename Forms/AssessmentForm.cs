using System;
using System.Drawing;
using System.Linq;
using System.Windows.Forms;
using middb26_2025ga32.Models;
using middb26_2025ga32.Repositories;

namespace middb26_2025ga32.Forms
{
    public class AssessmentForm : BaseForm
    {
        private DataGridView dgv;
        private RoundButton btnAdd, btnEdit, btnDelete, btnComponents;
        private AssessmentRepository repo = new AssessmentRepository();

        private static readonly Color BeigeBtn    = Color.FromArgb(210, 190, 140);
        private static readonly Color BeigeBtnTxt = Color.FromArgb(3, 12, 28);

        public AssessmentForm()
        {
            Text = "Manage Assessments"; Width = 860; Height = 600;

            dgv = new DataGridView
            {
                Left = 10, Top = 74, Width = 820, Height = 440,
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

            int btnTop = 528, btnW = 140, btnH = 40, gap = 150;
            btnAdd        = MakeBtn("+ Add",       10,           btnTop, btnW, btnH, BeigeBtn,                  BeigeBtnTxt);
            btnEdit       = MakeBtn("✎ Edit",       10 + gap,     btnTop, btnW, btnH, BeigeBtn,                  BeigeBtnTxt);
            btnDelete     = MakeBtn("✕ Delete",     10 + gap * 2, btnTop, btnW, btnH, Color.FromArgb(160,40,40), Color.WhiteSmoke);
            btnComponents = MakeBtn("⚙ Components", 10 + gap * 3, btnTop, btnW, btnH, BeigeBtn,                  BeigeBtnTxt);

            btnAdd.Click        += (s, e) => { if (new AssessmentEditForm().ShowDialog() == DialogResult.OK) LoadData(); };
            btnEdit.Click       += (s, e) => EditSelected();
            btnDelete.Click     += (s, e) => DeleteSelected();
            btnComponents.Click += (s, e) => {
                var a = Selected(); if (a == null) return;
                new AssessmentComponentForm(a.Id, a.Title).ShowDialog();
            };
            dgv.DoubleClick += (s, e) => EditSelected();

            Controls.Add(dgv);
            Controls.Add(btnAdd); Controls.Add(btnEdit);
            Controls.Add(btnDelete); Controls.Add(btnComponents);
            Load += (s, e) => LoadData();
        }

        private RoundButton MakeBtn(string text, int x, int y, int w, int h, Color bg, Color fg)
        {
            var btn = new RoundButton { Text = text, Left = x, Top = y, Width = w, Height = h };
            btn.BackColor = bg; btn.ForeColor = fg;
            btn.FlatStyle = FlatStyle.Flat; btn.FlatAppearance.BorderSize = 0;
            btn.Font = new Font("Segoe UI", 9.5F, FontStyle.Bold); btn.Cursor = Cursors.Hand;
            return btn;
        }

        private void EditSelected()
        {
            var a = Selected(); if (a == null) return;
            if (new AssessmentEditForm(a.Id).ShowDialog() == DialogResult.OK) LoadData();
        }

        private void DeleteSelected()
        {
            var a = Selected(); if (a == null) return;
            if (MessageBox.Show($"Delete '{a.Title}'?", "Confirm", MessageBoxButtons.YesNo, MessageBoxIcon.Warning) == DialogResult.Yes)
            {
                try { repo.Delete(a.Id); LoadData(); }
                catch (Exception ex) { MessageBox.Show(ex.Message, "Error", MessageBoxButtons.OK, MessageBoxIcon.Error); }
            }
        }

        private Assessment Selected()
        {
            if (dgv.SelectedRows.Count == 0) { MessageBox.Show("Select an assessment first.", "Info", MessageBoxButtons.OK, MessageBoxIcon.Information); return null; }
            return dgv.SelectedRows[0].DataBoundItem as Assessment;
        }

        private void LoadData()
        {
            try { dgv.DataSource = repo.GetAll().ToList(); if (dgv.Rows.Count > 0) dgv.ClearSelection(); }
            catch (Exception ex) { MessageBox.Show(ex.Message, "Error", MessageBoxButtons.OK, MessageBoxIcon.Error); }
        }
    }
}
