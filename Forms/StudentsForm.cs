using System;
using System.Linq;
using System.Windows.Forms;
using System.Drawing;
using middb26_2025ga32.Repositories;
using middb26_2025ga32.Models;

namespace middb26_2025ga32.Forms
{
    public class StudentsForm : BaseForm
    {
        private DataGridView dgv;
        private Button btnAdd;
        private Button btnEdit;
        private Button btnDelete;
        private StudentRepository repo = new StudentRepository();

        public StudentsForm()
        {
            Text = "Manage Students";
            Width = 900;
            Height = 650;

            dgv = new DataGridView { Dock = DockStyle.Top, Height = 500, ReadOnly = true, AutoGenerateColumns = true, SelectionMode = DataGridViewSelectionMode.FullRowSelect, MultiSelect = false, AllowUserToAddRows = false };
            btnAdd = new Button { Text = "Add", Left = 20, Top = 520, Width = 100 };
            btnEdit = new Button { Text = "Edit", Left = 140, Top = 520, Width = 100 };
            btnDelete = new Button { Text = "Delete", Left = 260, Top = 520, Width = 100 };

            btnAdd.Click += (s, e) => { var f = new StudentEditForm(); if (f.ShowDialog() == DialogResult.OK) LoadData(); };
            btnEdit.Click += (s, e) => {
                if (dgv.SelectedRows == null || dgv.SelectedRows.Count == 0) { MessageBox.Show("Please select a student to edit.", "Info", MessageBoxButtons.OK, MessageBoxIcon.Information); return; }
                var student = dgv.SelectedRows[0].DataBoundItem as Student;
                if (student == null) return;
                var f = new StudentEditForm(student.Id);
                if (f.ShowDialog() == DialogResult.OK) LoadData();
            };
            btnDelete.Click += (s, e) => {
                if (dgv.SelectedRows == null || dgv.SelectedRows.Count == 0) { MessageBox.Show("Please select a student to delete.", "Info", MessageBoxButtons.OK, MessageBoxIcon.Information); return; }
                var student = dgv.SelectedRows[0].DataBoundItem as Student;
                if (student == null) return;
                if (MessageBox.Show($"Delete selected student '{student.FirstName} {student.LastName}'?","Confirm",MessageBoxButtons.YesNo)==DialogResult.Yes)
                {
                    try { repo.Delete(student.Id); LoadData(); MessageBox.Show("Student deleted.", "Info", MessageBoxButtons.OK, MessageBoxIcon.Information); }
                    catch (Exception ex) { MessageBox.Show(ex.Message, "Error", MessageBoxButtons.OK, MessageBoxIcon.Error); }
                }
            };

            StyleDataGridView(dgv);
            // Use beige rows for improved readability; keep high-contrast text
            dgv.RowsDefaultCellStyle.BackColor = Color.FromArgb(250, 245, 230); // light beige
            dgv.AlternatingRowsDefaultCellStyle.BackColor = Color.FromArgb(240, 235, 220); // slightly different beige
            // Set data rows text color to black for readability
            dgv.RowsDefaultCellStyle.ForeColor = Color.Black;
            dgv.AlternatingRowsDefaultCellStyle.ForeColor = Color.Black;
            // When a row is selected, use a darker beige and white text for contrast
            dgv.DefaultCellStyle.SelectionBackColor = Color.FromArgb(180, 160, 110); // dark beige
            dgv.DefaultCellStyle.SelectionForeColor = Color.White;
            // Ensure default cell text is black (overrides BaseForm default)
            dgv.DefaultCellStyle.ForeColor = Color.Black;
            StyleButton(btnAdd);
            StyleButton(btnEdit);
            StyleButton(btnDelete);

            // Place buttons on a bottom panel
            var pnl = new Panel { Dock = DockStyle.Bottom, Height = 100, BackColor = Color.FromArgb(3,12,28) };
            pnl.Controls.Add(btnAdd);
            pnl.Controls.Add(btnEdit);
            pnl.Controls.Add(btnDelete);

            Controls.Add(dgv);
            Controls.Add(pnl);

            Load += (s, e) => LoadData();
        }

        private void LoadData()
        {
            try
            {
                var list = repo.GetAll().ToList();
                dgv.DataSource = list;
                if (dgv.Rows.Count > 0) dgv.ClearSelection();
            }
            catch (Exception ex)
            {
                MessageBox.Show(ex.Message, "Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }
    }
}