using System;
using System.Drawing;
using System.Windows.Forms;
using middb26_2025ga32.Models;
using middb26_2025ga32.Repositories;

namespace middb26_2025ga32.Forms
{
    public class CloEditForm : BaseForm
    {
        private TextBox txtName;
        private RoundButton btnSave, btnCancel;
        private CloRepository repo = new CloRepository();
        private int? editingId;

        private static readonly Color Beige3    = Color.FromArgb(210, 190, 140);
        private static readonly Color BeigeTxt3 = Color.FromArgb(3, 12, 28);

        public CloEditForm(int? id = null)
        {
            editingId = id;
            Width = 440; Height = 260;
            Text = id == null ? "Add CLO" : "Edit CLO";

            int lx = 20, fx = 150, fw = 240, y = 82;

            AddLbl("CLO Name:", lx, y);
            txtName = new TextBox { Left = fx, Top = y, Width = fw };
            Controls.Add(txtName); y += 54;

            btnSave   = MakeBtn("Save",   fx,       y, Color.FromArgb(6, 35, 20), Color.WhiteSmoke);
            btnCancel = MakeBtn("Cancel", fx + 130, y, Beige3, BeigeTxt3);

            btnSave.Click   += BtnSave_Click;
            btnCancel.Click += (s, e) => { DialogResult = DialogResult.Cancel; Close(); };
            Controls.Add(btnSave); Controls.Add(btnCancel);

            if (id.HasValue)
            {
                var clo = repo.GetById(id.Value);
                if (clo != null) txtName.Text = clo.Name;
            }
        }

        private void BtnSave_Click(object sender, EventArgs e)
        {
            if (string.IsNullOrWhiteSpace(txtName.Text))
            { MessageBox.Show("CLO Name is required.", "Validation", MessageBoxButtons.OK, MessageBoxIcon.Warning); return; }
            try
            {
                if (editingId == null)
                    repo.Insert(new Clo { Name = txtName.Text.Trim(), DateCreated = DateTime.Now, DateUpdated = DateTime.Now });
                else
                    repo.Update(new Clo { Id = editingId.Value, Name = txtName.Text.Trim(), DateUpdated = DateTime.Now });
                DialogResult = DialogResult.OK; Close();
            }
            catch (Exception ex) { MessageBox.Show(ex.Message, "Error", MessageBoxButtons.OK, MessageBoxIcon.Error); }
        }

        private void AddLbl(string text, int x, int y) =>
            Controls.Add(new Label { Text = text, Left = x, Top = y + 4, Width = 120, ForeColor = HighContrastText, Font = new Font("Segoe UI", 9F) });

        private RoundButton MakeBtn(string text, int x, int y, Color bg, Color fg)
        {
            var btn = new RoundButton { Text = text, Left = x, Top = y, Width = 115, Height = 38 };
            btn.BackColor = bg; btn.ForeColor = fg;
            btn.FlatStyle = FlatStyle.Flat; btn.FlatAppearance.BorderSize = 0;
            btn.Font = new Font("Segoe UI", 9.5F, FontStyle.Bold); btn.Cursor = Cursors.Hand;
            return btn;
        }
    }
}
