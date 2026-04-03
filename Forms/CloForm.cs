using System;
using System.Drawing;
using System.Linq;
using System.Windows.Forms;
using middb26_2025ga32.Models;
using middb26_2025ga32.Repositories;

namespace middb26_2025ga32.Forms
{
    public class CloForm : BaseForm
    {
        private DataGridView dgv;
        private RoundButton btnAdd, btnEdit, btnDelete;
        private CloRepository repo = new CloRepository();

        private static readonly Color BeigeBtn    = Color.FromArgb(210, 190, 140);
        private static readonly Color BeigeBtnTxt = Color.FromArgb(3, 12, 28);

        public CloForm()
        {
            Text = "Manage CLOs"; Width = 720; Height = 580;

            dgv = new DataGridView
            {
                Left = 10, Top = 74, Width = 680, Height = 430,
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

            int btnTop = 518, btnW = 130, btnH = 40;
            btnAdd    = new RoundButton { Text = "+ Add",    Left = 10,  Top = btnTop, Width = btnW, Height = btnH };
            btnEdit   = new RoundButton { Text = "✎ Edit",   Left = 155, Top = btnTop, Width = btnW, Height = btnH };
            btnDelete = new RoundButton { Text = "✕ Delete", Left = 300, Top = btnTop, Width = btnW, Height = btnH };

            StyleBeige(btnAdd);
            StyleBeige(btnEdit);
            StyleRed(btnDelete);

            btnAdd.Click    += (s, e) => { if (new CloEditForm().ShowDialog() == DialogResult.OK) LoadData(); };
            btnEdit.Click   += (s, e) => EditSelected();
            btnDelete.Click += (s, e) => DeleteSelected();
            dgv.DoubleClick += (s, e) => EditSelected();

            Controls.Add(dgv);
            Controls.Add(btnAdd); Controls.Add(btnEdit); Controls.Add(btnDelete);
            Load += (s, e) => LoadData();
        }

        private void StyleBeige(RoundButton btn)
        {
            btn.BackColor = BeigeBtn; btn.ForeColor = BeigeBtnTxt;
            btn.FlatStyle = FlatStyle.Flat; btn.FlatAppearance.BorderSize = 0;
            btn.Font = new Font("Segoe UI", 9.5F, FontStyle.Bold); btn.Cursor = Cursors.Hand;
        }

        private void StyleRed(RoundButton btn)
        {
            btn.BackColor = Color.FromArgb(160, 40, 40); btn.ForeColor = Color.WhiteSmoke;
            btn.FlatStyle = FlatStyle.Flat; btn.FlatAppearance.BorderSize = 0;
            btn.Font = new Font("Segoe UI", 9.5F, FontStyle.Bold); btn.Cursor = Cursors.Hand;
        }

        private void EditSelected()
        {
            var clo = Selected(); if (clo == null) return;
            if (new CloEditForm(clo.Id).ShowDialog() == DialogResult.OK) LoadData();
        }

        private void DeleteSelected()
        {
            var clo = Selected(); if (clo == null) return;
            if (MessageBox.Show($"Delete CLO '{clo.Name}'?", "Confirm", MessageBoxButtons.YesNo, MessageBoxIcon.Warning) == DialogResult.Yes)
            {
                try { repo.Delete(clo.Id); LoadData(); }
                catch (Exception ex) { MessageBox.Show(ex.Message, "Error", MessageBoxButtons.OK, MessageBoxIcon.Error); }
            }
        }

        private Clo Selected()
        {
            if (dgv.SelectedRows.Count == 0) { MessageBox.Show("Select a CLO first.", "Info", MessageBoxButtons.OK, MessageBoxIcon.Information); return null; }
            return dgv.SelectedRows[0].DataBoundItem as Clo;
        }

        private void LoadData()
        {
            try { dgv.DataSource = repo.GetAll().ToList(); if (dgv.Rows.Count > 0) dgv.ClearSelection(); }
            catch (Exception ex) { MessageBox.Show(ex.Message, "Error", MessageBoxButtons.OK, MessageBoxIcon.Error); }
        }
    }
}
