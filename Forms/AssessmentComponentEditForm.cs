using System;
using System.Drawing;
using System.Linq;
using System.Windows.Forms;
using middb26_2025ga32.Models;
using middb26_2025ga32.Repositories;

namespace middb26_2025ga32.Forms
{
    public class AssessmentComponentEditForm : BaseForm
    {
        private TextBox txtName;
        private NumericUpDown nudMarks;
        private ComboBox cmbRubric;
        private RoundButton btnSave, btnCancel;
        private AssessmentComponentRepository repo = new AssessmentComponentRepository();
        private RubricRepository rubricRepo = new RubricRepository();
        private int assessmentId;
        private int? editingId;

        private static readonly Color Beige    = Color.FromArgb(210, 190, 140);
        private static readonly Color BeigeTxt = Color.FromArgb(3, 12, 28);

        public AssessmentComponentEditForm(int assessmentId, int? id = null)
        {
            this.assessmentId = assessmentId;
            editingId = id;
            Width = 480; Height = 340; Text = id == null ? "Add Component" : "Edit Component";

            int lx = 20, fx = 170, fw = 260, y = 82, gap = 44;

            AddLbl("Component Name:", lx, y);
            txtName = new TextBox { Left = fx, Top = y, Width = fw }; Controls.Add(txtName); y += gap;

            AddLbl("Total Marks:", lx, y);
            nudMarks = new NumericUpDown { Left = fx, Top = y, Width = 120, Minimum = 0, Maximum = 1000, DecimalPlaces = 1, Value = 10 };
            nudMarks.BackColor = Color.FromArgb(20, 40, 60); nudMarks.ForeColor = HighContrastText;
            Controls.Add(nudMarks); y += gap;

            AddLbl("Rubric:", lx, y);
            cmbRubric = new ComboBox { Left = fx, Top = y, Width = fw, DropDownStyle = ComboBoxStyle.DropDownList };
            cmbRubric.BackColor = Color.FromArgb(20, 40, 60); cmbRubric.ForeColor = HighContrastText;
            Controls.Add(cmbRubric); y += gap + 10;

            btnSave   = new RoundButton { Text = "✔  Save",   Left = fx,       Top = y, Width = 120, Height = 40 };
            btnCancel = new RoundButton { Text = "✕  Cancel", Left = fx + 130, Top = y, Width = 120, Height = 40 };
            btnSave.BackColor = Color.FromArgb(6, 35, 20); btnSave.ForeColor = Color.WhiteSmoke;
            btnSave.FlatStyle = FlatStyle.Flat; btnSave.FlatAppearance.BorderSize = 0;
            btnSave.Font = new Font("Segoe UI", 9.5F, FontStyle.Bold); btnSave.Cursor = Cursors.Hand;
            btnCancel.BackColor = Beige; btnCancel.ForeColor = BeigeTxt;
            btnCancel.FlatStyle = FlatStyle.Flat; btnCancel.FlatAppearance.BorderSize = 0;
            btnCancel.Font = new Font("Segoe UI", 9.5F, FontStyle.Bold); btnCancel.Cursor = Cursors.Hand;

            btnSave.Click   += BtnSave_Click;
            btnCancel.Click += (s, e) => { DialogResult = DialogResult.Cancel; Close(); };
            Controls.Add(btnSave); Controls.Add(btnCancel);

            LoadRubrics();
            if (id.HasValue)
            {
                var ac = repo.GetByAssessmentId(assessmentId).FirstOrDefault(x => x.Id == id.Value);
                if (ac != null)
                {
                    txtName.Text  = ac.Name;
                    nudMarks.Value = ac.Marks;
                    var item = cmbRubric.Items.Cast<RubricItem>().FirstOrDefault(r => r.Id == ac.RubricId);
                    if (item != null) cmbRubric.SelectedItem = item;
                }
            }
        }

        private void LoadRubrics()
        {
            cmbRubric.Items.Clear();
            cmbRubric.Items.Add(new RubricItem { Id = 0, Name = "(None)" });
            foreach (var r in rubricRepo.GetAll())
                cmbRubric.Items.Add(new RubricItem { Id = r.Id, Name = r.Details });
            cmbRubric.SelectedIndex = 0;
        }

        private void BtnSave_Click(object sender, EventArgs e)
        {
            if (string.IsNullOrWhiteSpace(txtName.Text)) { MessageBox.Show("Name is required.", "Validation", MessageBoxButtons.OK, MessageBoxIcon.Warning); return; }
            var rubricId = (cmbRubric.SelectedItem as RubricItem)?.Id ?? 0;
            try
            {
                if (editingId == null)
                    repo.Insert(new AssessmentComponent { AssessmentId = assessmentId, Name = txtName.Text.Trim(), RubricId = rubricId, Marks = nudMarks.Value });
                else
                    repo.Update(new AssessmentComponent { Id = editingId.Value, AssessmentId = assessmentId, Name = txtName.Text.Trim(), RubricId = rubricId, Marks = nudMarks.Value });
                DialogResult = DialogResult.OK; Close();
            }
            catch (Exception ex) { MessageBox.Show(ex.Message, "Error", MessageBoxButtons.OK, MessageBoxIcon.Error); }
        }

        private void AddLbl(string text, int x, int y) =>
            Controls.Add(new Label { Text = text, Left = x, Top = y + 4, Width = 140, ForeColor = HighContrastText, Font = new Font("Segoe UI", 9F) });

        private class RubricItem { public int Id; public string Name; public override string ToString() => Name; }
    }
}
