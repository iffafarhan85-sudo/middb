using System;
using System.Collections.Generic;
using System.Linq;
using System.Windows.Forms;
using System.Drawing;
using middb26_2025ga32.Repositories;
using middb26_2025ga32.Models;

namespace middb26_2025ga32.Forms
{
    public class EvaluationForm : BaseForm
    {
        private ComboBox cmbStudent, cmbAssessment;
        private DataGridView dgv;
        private Button btnLoad, btnSave;
        private Label lblTotal;
        private StudentRepository studentRepo = new StudentRepository();
        private AssessmentRepository assessmentRepo = new AssessmentRepository();
        private AssessmentComponentRepository componentRepo = new AssessmentComponentRepository();
        private StudentEvaluationRepository evalRepo = new StudentEvaluationRepository();
        private List<AssessmentComponent> components = new List<AssessmentComponent>();

        public EvaluationForm()
        {
            Text = "Mark Evaluations"; Width = 900; Height = 640;

            // Row 1: Student + Assessment selectors
            var lblS = new Label { Text = "Student:", Left = 20, Top = 74, Width = 70, ForeColor = HighContrastText };
            cmbStudent = new ComboBox { Left = 95, Top = 72, Width = 260, DropDownStyle = ComboBoxStyle.DropDownList };
            cmbStudent.BackColor = Color.FromArgb(20, 40, 60); cmbStudent.ForeColor = HighContrastText;

            var lblA = new Label { Text = "Assessment:", Left = 380, Top = 74, Width = 90, ForeColor = HighContrastText };
            cmbAssessment = new ComboBox { Left = 475, Top = 72, Width = 260, DropDownStyle = ComboBoxStyle.DropDownList };
            cmbAssessment.BackColor = Color.FromArgb(20, 40, 60); cmbAssessment.ForeColor = HighContrastText;

            btnLoad = new Button { Text = "Load", Left = 755, Top = 70, Width = 90, Height = 30 };
            StyleButton(btnLoad);
            btnLoad.Click += BtnLoad_Click;

            // Grid
            dgv = new DataGridView { Left = 0, Top = 110, Width = 880, Height = 420, ReadOnly = false, AutoGenerateColumns = false, SelectionMode = DataGridViewSelectionMode.FullRowSelect, AllowUserToAddRows = false };
            StyleDataGridView(dgv);
            dgv.RowsDefaultCellStyle.BackColor = Color.FromArgb(250, 245, 230);
            dgv.RowsDefaultCellStyle.ForeColor = Color.Black;
            dgv.AlternatingRowsDefaultCellStyle.BackColor = Color.FromArgb(235, 228, 210);
            dgv.AlternatingRowsDefaultCellStyle.ForeColor = Color.Black;
            dgv.DefaultCellStyle.SelectionBackColor = Color.FromArgb(30, 60, 110);
            dgv.DefaultCellStyle.SelectionForeColor = Color.WhiteSmoke;
            SetupColumns();

            lblTotal = new Label { Left = 20, Top = 540, Width = 400, ForeColor = AccentGold, Font = new Font("Segoe UI", 10F, FontStyle.Bold) };
            btnSave = new Button { Text = "Save Evaluations", Left = 700, Top = 538, Width = 150, Height = 34 };
            StyleButton(btnSave);
            btnSave.Click += BtnSave_Click;

            Controls.Add(lblS); Controls.Add(cmbStudent);
            Controls.Add(lblA); Controls.Add(cmbAssessment);
            Controls.Add(btnLoad); Controls.Add(dgv);
            Controls.Add(lblTotal); Controls.Add(btnSave);

            Load += (s, e) => LoadDropdowns();
        }

        private void SetupColumns()
        {
            dgv.Columns.Add(new DataGridViewTextBoxColumn { Name = "colComponent", HeaderText = "Component", Width = 180, ReadOnly = true });
            dgv.Columns.Add(new DataGridViewTextBoxColumn { Name = "colRubric", HeaderText = "Rubric", Width = 150, ReadOnly = true });
            dgv.Columns.Add(new DataGridViewTextBoxColumn { Name = "colMarks", HeaderText = "Component Marks", Width = 120, ReadOnly = true });
            dgv.Columns.Add(new DataGridViewTextBoxColumn { Name = "colMaxLevel", HeaderText = "Max Level", Width = 80, ReadOnly = true });

            var spinCol = new DataGridViewTextBoxColumn { Name = "colLevel", HeaderText = "Obtained Level", Width = 110, ReadOnly = false };
            spinCol.DefaultCellStyle.BackColor = Color.FromArgb(220, 240, 220);
            spinCol.DefaultCellStyle.ForeColor = Color.Black;
            dgv.Columns.Add(spinCol);

            dgv.Columns.Add(new DataGridViewTextBoxColumn { Name = "colObtained", HeaderText = "Obtained Marks", Width = 120, ReadOnly = true });
            dgv.Columns.Add(new DataGridViewTextBoxColumn { Name = "colCompId", HeaderText = "CompId", Visible = false });

            dgv.CellValueChanged += Dgv_CellValueChanged;
            dgv.CellValidating += Dgv_CellValidating;
        }

        private void LoadDropdowns()
        {
            cmbStudent.Items.Clear();
            foreach (var s in studentRepo.GetAll())
                cmbStudent.Items.Add(new StudentItem { Id = s.Id, Name = $"{s.FirstName} {s.LastName} ({s.RegistrationNumber})" });
            if (cmbStudent.Items.Count > 0) cmbStudent.SelectedIndex = 0;

            cmbAssessment.Items.Clear();
            foreach (var a in assessmentRepo.GetAll())
                cmbAssessment.Items.Add(new AssessmentItem { Id = a.Id, Name = a.Name });
            if (cmbAssessment.Items.Count > 0) cmbAssessment.SelectedIndex = 0;
        }

        private void BtnLoad_Click(object sender, EventArgs e)
        {
            var student = cmbStudent.SelectedItem as StudentItem;
            var assessment = cmbAssessment.SelectedItem as AssessmentItem;
            if (student == null || assessment == null) { MessageBox.Show("Select student and assessment.", "Info", MessageBoxButtons.OK, MessageBoxIcon.Information); return; }

            components = componentRepo.GetByAssessmentId(assessment.Id).ToList();
            dgv.Rows.Clear();

            foreach (var comp in components)
            {
                var existing = evalRepo.GetByStudentAndComponent(student.Id, comp.Id);
                int level = existing?.ObtainedLevel ?? 0;
                decimal obtained = comp.MaxLevel > 0 ? Math.Round((decimal)level / comp.MaxLevel * comp.Marks, 2) : 0;

                var row = new DataGridViewRow();
                row.CreateCells(dgv, comp.Name, comp.RubricName, comp.Marks, comp.MaxLevel, level, obtained, comp.Id);
                dgv.Rows.Add(row);
            }
            UpdateTotal();
        }

        private void Dgv_CellValidating(object sender, DataGridViewCellValidatingEventArgs e)
        {
            if (e.ColumnIndex != dgv.Columns["colLevel"].Index) return;
            if (!int.TryParse(e.FormattedValue?.ToString(), out int val) || val < 0)
            {
                e.Cancel = true;
                MessageBox.Show("Enter a valid non-negative integer for level.", "Validation", MessageBoxButtons.OK, MessageBoxIcon.Warning);
            }
        }

        private void Dgv_CellValueChanged(object sender, DataGridViewCellEventArgs e)
        {
            if (e.RowIndex < 0 || e.ColumnIndex != dgv.Columns["colLevel"].Index) return;
            var row = dgv.Rows[e.RowIndex];
            if (!int.TryParse(row.Cells["colLevel"].Value?.ToString(), out int level)) return;
            if (!int.TryParse(row.Cells["colMaxLevel"].Value?.ToString(), out int maxLevel) || maxLevel == 0) return;
            if (!decimal.TryParse(row.Cells["colMarks"].Value?.ToString(), out decimal marks)) return;

            decimal obtained = Math.Round((decimal)level / maxLevel * marks, 2);
            row.Cells["colObtained"].Value = obtained;
            UpdateTotal();
        }

        private void UpdateTotal()
        {
            decimal total = 0, maxTotal = 0;
            foreach (DataGridViewRow row in dgv.Rows)
            {
                if (decimal.TryParse(row.Cells["colObtained"].Value?.ToString(), out decimal ob)) total += ob;
                if (decimal.TryParse(row.Cells["colMarks"].Value?.ToString(), out decimal mk)) maxTotal += mk;
            }
            lblTotal.Text = $"Total Obtained: {total:F2} / {maxTotal:F2}";
        }

        private void BtnSave_Click(object sender, EventArgs e)
        {
            var student = cmbStudent.SelectedItem as StudentItem;
            if (student == null || dgv.Rows.Count == 0) { MessageBox.Show("Load evaluations first.", "Info", MessageBoxButtons.OK, MessageBoxIcon.Information); return; }

            try
            {
                foreach (DataGridViewRow row in dgv.Rows)
                {
                    if (!int.TryParse(row.Cells["colCompId"].Value?.ToString(), out int compId)) continue;
                    if (!int.TryParse(row.Cells["colLevel"].Value?.ToString(), out int level)) level = 0;
                    evalRepo.Upsert(student.Id, compId, level);
                }
                MessageBox.Show("Evaluations saved successfully.", "Success", MessageBoxButtons.OK, MessageBoxIcon.Information);
            }
            catch (Exception ex) { MessageBox.Show(ex.Message, "Error", MessageBoxButtons.OK, MessageBoxIcon.Error); }
        }

        private class StudentItem { public int Id; public string Name; public override string ToString() => Name; }
        private class AssessmentItem { public int Id; public string Name; public override string ToString() => Name; }
    }
}
