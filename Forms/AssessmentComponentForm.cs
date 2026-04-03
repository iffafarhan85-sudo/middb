using System;
using System.Linq;
using System.Windows.Forms;
using System.Drawing;
using middb26_2025ga32.Repositories;
using middb26_2025ga32.Models;

namespace middb26_2025ga32.Forms
{
    public class AssessmentComponentForm : BaseForm
    {
        private DataGridView dgv;
        private Button btnAdd, btnEdit, btnDelete;
        private AssessmentComponentRepository repo = new AssessmentComponentRepository();
        private int assessmentId;

        public AssessmentComponentForm(int assessmentId, string assessmentName)
        {
            this.assessmentId = assessmentId;
            Text = $"Components - {assessmentName}"; Width = 800; Height = 560;

            var infoLbl = new Label { Text = $"Assessment: {assessmentName}", Left = 20, Top = 74, Width = 600, ForeColor = AccentGold, Font = new Font("Segoe UI", 10F, FontStyle.Bold) };
            Controls.Add(infoLbl);

            dgv = new DataGridView { Left = 0, Top = 100, Width = 780, Height = 380, ReadOnly = true, AutoGenerateColumns = true, SelectionMode = DataGridViewSelectionMode.FullRowSelect, MultiSelect = false, AllowUserToAddRows = false };
            btnAdd = new Button { Text = "Add", Left = 20, Top = 490, Width = 100, Height = 34 };
            btnEdit = new Button { Text = "Edit", Left = 140, Top = 490, Width = 100, Height = 34 };
            btnDelete = new Button { Text = "Delete", Left = 260, Top = 490, Width = 100, Height = 34 };

            StyleButton(btnAdd); StyleButton(btnEdit); StyleButton(btnDelete);
            StyleDataGridView(dgv);
            dgv.RowsDefaultCellStyle.BackColor = Color.FromArgb(250, 245, 230);
            dgv.RowsDefaultCellStyle.ForeColor = Color.Black;
            dgv.AlternatingRowsDefaultCellStyle.BackColor = Color.FromArgb(235, 228, 210);
            dgv.AlternatingRowsDefaultCellStyle.ForeColor = Color.Black;
            dgv.DefaultCellStyle.SelectionBackColor = Color.FromArgb(30, 60, 110);
            dgv.DefaultCellStyle.SelectionForeColor = Color.WhiteSmoke;

            btnAdd.Click += (s, e) => { if (new AssessmentComponentEditForm(assessmentId).ShowDialog() == DialogResult.OK) LoadData(); };
            btnEdit.Click += (s, e) => {
                var ac = Selected(); if (ac == null) return;
                if (new AssessmentComponentEditForm(assessmentId, ac.Id).ShowDialog() == DialogResult.OK) LoadData();
            };
            btnDelete.Click += (s, e) => {
                var ac = Selected(); if (ac == null) return;
                if (MessageBox.Show($"Delete component '{ac.Name}'?", "Confirm", MessageBoxButtons.YesNo) == DialogResult.Yes)
                {
                    try { repo.Delete(ac.Id); LoadData(); }
                    catch (Exception ex) { MessageBox.Show(ex.Message, "Error", MessageBoxButtons.OK, MessageBoxIcon.Error); }
                }
            };

            Controls.Add(dgv); Controls.Add(btnAdd); Controls.Add(btnEdit); Controls.Add(btnDelete);
            Load += (s, e) => LoadData();
        }

        private AssessmentComponent Selected()
        {
            if (dgv.SelectedRows.Count == 0) { MessageBox.Show("Select a component first.", "Info", MessageBoxButtons.OK, MessageBoxIcon.Information); return null; }
            return dgv.SelectedRows[0].DataBoundItem as AssessmentComponent;
        }

        private void LoadData() => dgv.DataSource = repo.GetByAssessmentId(assessmentId).ToList();
    }
}
