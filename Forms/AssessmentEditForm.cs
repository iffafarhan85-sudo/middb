using System;
using System.Drawing;
using System.Windows.Forms;
using middb26_2025ga32.Models;
using middb26_2025ga32.Repositories;

namespace middb26_2025ga32.Forms
{
    public class AssessmentEditForm : BaseForm
    {
        private TextBox txtTitle;
        private NumericUpDown nudMarks, nudWeightage;
        private RoundButton btnSave, btnCancel;
        private AssessmentRepository repo = new AssessmentRepository();
        private int? editingId;

        private static readonly Color Beige2    = Color.FromArgb(210, 190, 140);
        private static readonly Color BeigeTxt2 = Color.FromArgb(3, 12, 28);

        public AssessmentEditForm(int? id = null)
        {
            editingId = id;
            Width = 460; Height = 380;
            Text = id == null ? "Add Assessment" : "Edit Assessment";

            int lx = 20, fx = 160, fw = 250, y = 82, gap = 44;

            AddLbl("Title:", lx, y);
            txtTitle = new TextBox { Left = fx, Top = y, Width = fw }; Controls.Add(txtTitle); y += gap;

            AddLbl("Total Marks:", lx, y);
            nudMarks = new NumericUpDown { Left = fx, Top = y, Width = 120, Minimum = 0, Maximum = 1000, Value = 10 };
            nudMarks.BackColor = Color.FromArgb(20, 40, 60); nudMarks.ForeColor = HighContrastText;
            Controls.Add(nudMarks); y += gap;

            AddLbl("Weightage (%):", lx, y);
            nudWeightage = new NumericUpDown { Left = fx, Top = y, Width = 120, Minimum = 0, Maximum = 100, Value = 10 };
            nudWeightage.BackColor = Color.FromArgb(20, 40, 60); nudWeightage.ForeColor = HighContrastText;
            Controls.Add(nudWeightage); y += gap + 6;

            btnSave   = new RoundButton { Text = "Save",   Left = fx,       Top = y, Width = 115, Height = 40 };
            btnCancel = new RoundButton { Text = "Cancel", Left = fx + 125, Top = y, Width = 115, Height = 40 };
            btnSave.BackColor = Color.FromArgb(6, 35, 20); btnSave.ForeColor = Color.WhiteSmoke;
            btnSave.FlatStyle = FlatStyle.Flat; btnSave.FlatAppearance.BorderSize = 0;
            btnSave.Font = new Font("Segoe UI", 9.5F, FontStyle.Bold); btnSave.Cursor = Cursors.Hand;
            btnCancel.BackColor = Beige2; btnCancel.ForeColor = BeigeTxt2;
            btnCancel.FlatStyle = FlatStyle.Flat; btnCancel.FlatAppearance.BorderSize = 0;
            btnCancel.Font = new Font("Segoe UI", 9.5F, FontStyle.Bold); btnCancel.Cursor = Cursors.Hand;

            btnSave.Click   += BtnSave_Click;
            btnCancel.Click += (s, e) => { DialogResult = DialogResult.Cancel; Close(); };
            Controls.Add(btnSave); Controls.Add(btnCancel);

            if (id.HasValue) LoadAssessment(id.Value);
        }

        private void AddLbl(string text, int x, int y) =>
            Controls.Add(new Label { Text = text, Left = x, Top = y + 4, Width = 130, ForeColor = HighContrastText, Font = new Font("Segoe UI", 9F) });

        private void LoadAssessment(int id)
        {
            var a = repo.GetById(id);
            if (a == null) return;
            txtTitle.Text      = a.Title;
            nudMarks.Value     = a.TotalMarks;
            nudWeightage.Value = a.TotalWeightage;
        }

        private void BtnSave_Click(object sender, EventArgs e)
        {
            if (string.IsNullOrWhiteSpace(txtTitle.Text)) { MessageBox.Show("Title is required.", "Validation", MessageBoxButtons.OK, MessageBoxIcon.Warning); return; }
            try
            {
                var a = new Assessment { Title = txtTitle.Text.Trim(), TotalMarks = (int)nudMarks.Value, TotalWeightage = (int)nudWeightage.Value, DateCreated = DateTime.Now };
                if (editingId == null) repo.Insert(a);
                else { a.Id = editingId.Value; repo.Update(a); }
                DialogResult = DialogResult.OK; Close();
            }
            catch (Exception ex) { MessageBox.Show(ex.Message, "Error", MessageBoxButtons.OK, MessageBoxIcon.Error); }
        }
    }
}
