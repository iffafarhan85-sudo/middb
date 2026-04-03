using System;
using System.Drawing;
using System.Windows.Forms;
using middb26_2025ga32.Models;
using middb26_2025ga32.Repositories;

namespace middb26_2025ga32.Forms
{
    public class StudentEditForm : BaseForm
    {
        private TextBox txtId, txtFirst, txtLast, txtContact, txtEmail, txtStatus;
        private TextBox txtReg;
        private RoundButton btnSave, btnCancel;
        private StudentRepository repo = new StudentRepository();
        private int? editingId;

        // Beige color used across buttons
        private static readonly Color BeigeBtn    = Color.FromArgb(210, 190, 140);
        private static readonly Color BeigeBtnTxt = Color.FromArgb(3, 12, 28);

        public StudentEditForm(int? id = null)
        {
            editingId = id;
            Width = 480; Height = 500;
            Text = id == null ? "Add Student" : "Edit Student";

            int lx = 20, fx = 170, fw = 260, y = 82, gap = 44;

            txtId      = AddRow("ID:",               lx, fx, fw, y); y += gap;
            txtFirst   = AddRow("First Name:",       lx, fx, fw, y); y += gap;
            txtLast    = AddRow("Last Name:",        lx, fx, fw, y); y += gap;
            txtContact = AddRow("Contact:",          lx, fx, fw, y); y += gap;
            txtEmail   = AddRow("Email:",            lx, fx, fw, y); y += gap;
            txtReg     = AddRow("Registration No:", lx, fx, fw, y); y += gap;
            txtStatus  = AddRow("Status:",          lx, fx, fw, y); y += gap + 6;

            // Restrict Registration No to digits only, no length cap (supports 4+ digits)
            txtReg.KeyPress += (s, e) =>
            {
                if (!char.IsDigit(e.KeyChar) && e.KeyChar != (char)Keys.Back)
                    e.Handled = true;
            };
            txtReg.MaxLength = 10; // allow up to 10-digit reg numbers

            // Save button stays dark green (as requested)
            btnSave = new RoundButton { Text = "✔  Save", Left = fx, Top = y, Width = 120, Height = 40 };
            btnSave.BackColor = Color.FromArgb(6, 35, 20);
            btnSave.ForeColor = Color.WhiteSmoke;
            btnSave.FlatStyle = FlatStyle.Flat;
            btnSave.FlatAppearance.BorderSize = 0;
            btnSave.Font   = new Font("Segoe UI", 9.5F, FontStyle.Bold);
            btnSave.Cursor = Cursors.Hand;

            // Cancel button in beige
            btnCancel = new RoundButton { Text = "✕  Cancel", Left = fx + 130, Top = y, Width = 120, Height = 40 };
            ApplyBeigeStyle(btnCancel);

            btnSave.Click   += BtnSave_Click;
            btnCancel.Click += (s, e) => { DialogResult = DialogResult.Cancel; Close(); };

            Controls.Add(btnSave);
            Controls.Add(btnCancel);

            if (id.HasValue) LoadStudent(id.Value);
        }

        private void ApplyBeigeStyle(RoundButton btn)
        {
            btn.BackColor = BeigeBtn;
            btn.ForeColor = BeigeBtnTxt;
            btn.FlatStyle = FlatStyle.Flat;
            btn.FlatAppearance.BorderSize = 0;
            btn.Font   = new Font("Segoe UI", 9.5F, FontStyle.Bold);
            btn.Cursor = Cursors.Hand;
        }

        private TextBox AddRow(string label, int lx, int fx, int fw, int y)
        {
            Controls.Add(new Label
            {
                Text = label, Left = lx, Top = y + 4,
                Width = 140, ForeColor = HighContrastText,
                Font = new Font("Segoe UI", 9F)
            });
            var tb = new TextBox { Left = fx, Top = y, Width = fw };
            Controls.Add(tb);
            return tb;
        }

        private void LoadStudent(int id)
        {
            try
            {
                var s = repo.GetById(id);
                if (s == null)
                {
                    MessageBox.Show("Student not found.", "Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
                    DialogResult = DialogResult.Cancel;
                    return;
                }
                txtId.Text      = s.Id.ToString();
                txtId.Enabled   = false;
                txtFirst.Text   = s.FirstName;
                txtLast.Text    = s.LastName;
                txtContact.Text = s.Contact;
                txtEmail.Text   = s.Email;
                txtReg.Text     = s.RegistrationNumber.ToString();
                txtStatus.Text  = s.Status;
            }
            catch (Exception ex)
            {
                MessageBox.Show(ex.Message, "Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        private void BtnSave_Click(object sender, EventArgs e)
        {
            // Validate required fields
            if (string.IsNullOrWhiteSpace(txtFirst.Text))
            {
                MessageBox.Show("First Name is required.", "Validation", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                txtFirst.Focus();
                return;
            }
            if (!int.TryParse(txtId.Text.Trim(), out int sid))
            {
                MessageBox.Show("ID must be a valid number.", "Validation", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                txtId.Focus();
                return;
            }
            if (!int.TryParse(txtReg.Text.Trim(), out int regNum))
            {
                MessageBox.Show("Registration Number must be a valid number.", "Validation", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                txtReg.Focus();
                return;
            }

            try
            {
                var s = new Student
                {
                    Id                 = sid,
                    FirstName          = txtFirst.Text.Trim(),
                    LastName           = txtLast.Text.Trim(),
                    Contact            = txtContact.Text.Trim(),
                    Email              = txtEmail.Text.Trim(),
                    RegistrationNumber = regNum,
                    Status             = txtStatus.Text.Trim()
                };

                if (editingId == null) repo.Insert(s);
                else                   repo.Update(s);

                DialogResult = DialogResult.OK;
                Close();
            }
            catch (Exception ex)
            {
                MessageBox.Show(ex.Message, "Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }
    }
}
