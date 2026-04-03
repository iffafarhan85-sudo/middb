using System;
using System.Drawing;
using System.Linq;
using System.Windows.Forms;
using middb26_2025ga32.Models;
using middb26_2025ga32.Repositories;

namespace middb26_2025ga32.Forms
{
    public class RubricEditForm : BaseForm
    {
        private TextBox txtDetails;
        private ComboBox cmbClo;
        private RoundButton btnSave, btnCancel;
        private RubricRepository repo = new RubricRepository();
        private CloRepository cloRepo = new CloRepository();
        private int? editingId;

        private static readonly Color Beige    = Color.FromArgb(210, 190, 140);
        private static readonly Color BeigeTxt = Color.FromArgb(3, 12, 28);

        public RubricEditForm(int? id = null)
        {
            editingId = id;
            Width = 460; Height = 300; Text = id == null ? "Add Rubric" : "Edit Rubric";

            int lx = 20, fx = 150, fw = 260, y = 82, gap = 44;

            AddLbl("Details:", lx, y);            txtDetails = new TextBox { Left = fx, Top = y, Width = fw }; Controls.Add(txtDetails); y += gap;

            AddLbl("CLO:", lx, y);
            cmbClo = new ComboBox { Left = fx, Top = y, Width = fw, DropDownStyle = ComboBoxStyle.DropDownList };
            cmbClo.BackColor = Color.FromArgb(20, 40, 60); cmbClo.ForeColor = HighContrastText;
            Controls.Add(cmbClo); y += gap + 10;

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

            LoadClos();
            if (id.HasValue)
            {
                var r = repo.GetById(id.Value);
                if (r != null)
                {
                    txtDetails.Text = r.Details;
                    var item = cmbClo.Items.Cast<CloItem>().FirstOrDefault(c => c.Id == r.CloId);
                    if (item != null) cmbClo.SelectedItem = item;
                }
            }
        }

        private void LoadClos()
        {
            cmbClo.Items.Clear();
            cmbClo.Items.Add(new CloItem { Id = 0, Name = "(None)" });
            foreach (var c in cloRepo.GetAll()) cmbClo.Items.Add(new CloItem { Id = c.Id, Name = c.Name });
            cmbClo.SelectedIndex = 0;
        }

        private void BtnSave_Click(object sender, EventArgs e)
        {
            if (string.IsNullOrWhiteSpace(txtDetails.Text)) { MessageBox.Show("Details are required.", "Validation", MessageBoxButtons.OK, MessageBoxIcon.Warning); return; }
            var cloId = (cmbClo.SelectedItem as CloItem)?.Id ?? 0;
            try
            {
                if (editingId == null) repo.Insert(new Rubric { Details = txtDetails.Text.Trim(), CloId = cloId });
                else                   repo.Update(new Rubric { Id = editingId.Value, Details = txtDetails.Text.Trim(), CloId = cloId });
                DialogResult = DialogResult.OK; Close();
            }
            catch (Exception ex) { MessageBox.Show(ex.Message, "Error", MessageBoxButtons.OK, MessageBoxIcon.Error); }
        }

        private void AddLbl(string text, int x, int y) =>
            Controls.Add(new Label { Text = text, Left = x, Top = y + 4, Width = 120, ForeColor = HighContrastText, Font = new Font("Segoe UI", 9F) });

        private class CloItem { public int Id; public string Name; public override string ToString() => Name; }
    }
}
