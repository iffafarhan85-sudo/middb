using System;
using System.Windows.Forms;
using System.Drawing;
using middb26_2025ga32.Models;
using middb26_2025ga32.Repositories;

namespace middb26_2025ga32.Forms
{
    public class StudentEditForm : BaseForm
    {
        private TextBox txtId, txtFirst, txtLast, txtContact, txtEmail, txtReg, txtStatus;
        private Button btnSave, btnCancel;
        private StudentRepository repo = new StudentRepository();
        private int? editingId;

        public StudentEditForm(int? id = null)
        {
            editingId = id;
            Width = 450; Height = 420; Text = id == null ? "Add Student" : "Edit Student";

            var header = new Panel { Dock = DockStyle.Top, Height = 56, BackColor = Color.FromArgb(6,35,20) };
            var hLbl = new Label { Text = Text, ForeColor = Color.WhiteSmoke, Font = new System.Drawing.Font("Segoe UI", 12F, System.Drawing.FontStyle.Bold), Dock = DockStyle.Fill, TextAlign = ContentAlignment.MiddleLeft, Padding = new Padding(12,0,0,0) };
            var hPic = new PictureBox { Size = new Size(40, 40), Location = new Point(8,8), SizeMode = PictureBoxSizeMode.StretchImage, Image = SystemIcons.Application.ToBitmap() };
            header.Controls.Add(hLbl); header.Controls.Add(hPic); Controls.Add(header);

            var lblId = new Label { Left = 10, Top = 10, Text = "Id" };
            txtId = new TextBox { Left = 120, Top = 10, Width = 200 };
            var lblFirst = new Label { Left = 10, Top = 40, Text = "First Name" };
            txtFirst = new TextBox { Left = 120, Top = 40, Width = 200 };
            var lblLast = new Label { Left = 10, Top = 70, Text = "Last Name" };
            txtLast = new TextBox { Left = 120, Top = 70, Width = 200 };
            var lblContact = new Label { Left = 10, Top = 100, Text = "Contact" };
            txtContact = new TextBox { Left = 120, Top = 100, Width = 200 };
            var lblEmail = new Label { Left = 10, Top = 130, Text = "Email" };
            txtEmail = new TextBox { Left = 120, Top = 130, Width = 200 };
            var lblReg = new Label { Left = 10, Top = 160, Text = "Registration Number" };
            txtReg = new TextBox { Left = 120, Top = 160, Width = 200 };
            var lblStatus = new Label { Left = 10, Top = 190, Text = "Status" };
            txtStatus = new TextBox { Left = 120, Top = 190, Width = 200 };

            btnSave = new Button { Left = 120, Top = 300, Text = "Save", Width = 100 };
            btnCancel = new Button { Left = 240, Top = 300, Text = "Cancel", Width = 100 };

            btnSave.Click += BtnSave_Click;
            btnCancel.Click += (s, e) => DialogResult = DialogResult.Cancel;

            Controls.AddRange(new Control[] { lblId, txtId, lblFirst, txtFirst, lblLast, txtLast, lblContact, txtContact, lblEmail, txtEmail, lblReg, txtReg, lblStatus, txtStatus, btnSave, btnCancel });

            // Style
            StyleButton(btnSave);
            StyleButton(btnCancel);

            // Set form colors consistent with BaseForm
            this.BackColor = Color.FromArgb(10,25,45);
            this.ForeColor = Color.FromArgb(245,245,220);

            if (id != null)
                LoadStudent(id.Value);
        }

        private void LoadStudent(int id)
        {
            try
            {
                var s = repo.GetById(id);
                if (s == null) { MessageBox.Show("Student not found", "Error", MessageBoxButtons.OK, MessageBoxIcon.Error); DialogResult = DialogResult.Cancel; return; }
                txtId.Text = s.Id.ToString(); txtId.Enabled = false;
                txtFirst.Text = s.FirstName; txtLast.Text = s.LastName; txtContact.Text = s.Contact; txtEmail.Text = s.Email; txtReg.Text = s.RegistrationNumber.ToString(); txtStatus.Text = s.Status;
            }
            catch (Exception ex) { MessageBox.Show(ex.Message, "Error", MessageBoxButtons.OK, MessageBoxIcon.Error); }
        }

        private void BtnSave_Click(object sender, EventArgs e)
        {
            try
            {
                var s = new Student
                {
                    Id = int.Parse(txtId.Text),
                    FirstName = txtFirst.Text,
                    LastName = txtLast.Text,
                    Contact = txtContact.Text,
                    Email = txtEmail.Text,
                    RegistrationNumber = int.TryParse(txtReg.Text, out var rn) ? rn : 0,
                    Status = txtStatus.Text
                };

                if (editingId == null)
                    repo.Insert(s);
                else
                    repo.Update(s);

                DialogResult = DialogResult.OK;
            }
            catch (Exception ex)
            {
                MessageBox.Show(ex.Message, "Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }
    }
}