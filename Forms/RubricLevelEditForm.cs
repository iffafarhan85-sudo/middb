using System;
using System.Drawing;
using System.Windows.Forms;
using middb26_2025ga32.Models;
using middb26_2025ga32.Repositories;

namespace middb26_2025ga32.Forms
{
    public class RubricLevelEditForm : BaseForm
    {
        private TextBox txtId, txtDetails;
        private RoundButton btnSave, btnCancel;
        private RubricLevelRepository repo = new RubricLevelRepository();
        private int rubricId;
        private string measurementLevel;
        private RubricLevel existing;

        private static readonly Color Beige2    = Color.FromArgb(210, 190, 140);
        private static readonly Color BeigeTxt2 = Color.FromArgb(3, 12, 28);

        public RubricLevelEditForm(int rubricId, string measurementLevel, string stageName, RubricLevel existing)
        {
            this.rubricId         = rubricId;
            this.measurementLevel = measurementLevel;
            this.existing         = existing;

            Width = 500; Height = 400;
            Text = existing == null
                ? $"Add Level {measurementLevel} — {stageName}"
                : $"Edit Level {measurementLevel} — {stageName}";

            // Coloured badge
            var badge = new Panel { Left = 0, Top = 64, Width = 500, Height = 48, BackColor = LevelColor(measurementLevel) };
            badge.Controls.Add(new Label {
                Text = $"Level {measurementLevel}  ·  {stageName}",
                Dock = DockStyle.Fill, TextAlign = ContentAlignment.MiddleCenter,
                ForeColor = Color.White, Font = new Font("Segoe UI", 13F, FontStyle.Bold),
                BackColor = Color.Transparent
            });
            Controls.Add(badge);

            int y = 124;

            // ID field — required because schema has Id INT PRIMARY KEY (no AUTO_INCREMENT)
            if (existing == null)
            {
                AddLbl("ID:", 20, y);
                txtId = new TextBox { Left = 150, Top = y, Width = 100 };
                Controls.Add(txtId);
                y += 40;
            }

            // Description
            AddLbl("Description:", 20, y);
            txtDetails = new TextBox {
                Left = 20, Top = y + 24, Width = 440, Height = 90,
                Multiline = true, ScrollBars = ScrollBars.Vertical,
                Font = new Font("Segoe UI", 9F),
                BackColor = Color.FromArgb(20, 40, 60), ForeColor = Color.WhiteSmoke
            };
            Controls.Add(txtDetails);
            y += 130;

            btnSave   = MkBtn("Save",   20,  y, Color.FromArgb(6, 35, 20), Color.WhiteSmoke);
            btnCancel = MkBtn("Cancel", 150, y, Beige2, BeigeTxt2);
            btnSave.Click   += BtnSave_Click;
            btnCancel.Click += (s, e) => { DialogResult = DialogResult.Cancel; Close(); };
            Controls.Add(btnSave);
            Controls.Add(btnCancel);

            if (existing != null)
                txtDetails.Text = existing.Details;

            (txtId ?? txtDetails).Focus();
        }

        private void BtnSave_Click(object sender, EventArgs e)
        {
            // Validate ID when inserting
            if (existing == null)
            {
                if (!int.TryParse(txtId?.Text?.Trim(), out int newId) || newId <= 0)
                {
                    MessageBox.Show("Enter a valid positive integer for ID.", "Validation",
                        MessageBoxButtons.OK, MessageBoxIcon.Warning);
                    txtId?.Focus();
                    return;
                }
            }

            try
            {
                var rl = new RubricLevel {
                    RubricId         = rubricId,
                    MeasurementLevel = measurementLevel,
                    Details          = txtDetails.Text.Trim()
                };

                if (existing == null)
                {
                    rl.Id = int.Parse(txtId.Text.Trim());
                    repo.Insert(rl);
                }
                else
                {
                    rl.Id = existing.Id;
                    repo.Update(rl);
                }

                DialogResult = DialogResult.OK;
                Close();
            }
            catch (Exception ex) { MessageBox.Show(ex.Message, "Error", MessageBoxButtons.OK, MessageBoxIcon.Error); }
        }

        private void AddLbl(string text, int x, int y) =>
            Controls.Add(new Label { Text = text, Left = x, Top = y + 3, Width = 120, ForeColor = HighContrastText, Font = new Font("Segoe UI", 9F) });

        private RoundButton MkBtn(string text, int x, int y, Color bg, Color fg)
        {
            var btn = new RoundButton { Text = text, Left = x, Top = y, Width = 120, Height = 38 };
            btn.BackColor = bg; btn.ForeColor = fg;
            btn.FlatStyle = FlatStyle.Flat; btn.FlatAppearance.BorderSize = 0;
            btn.Font = new Font("Segoe UI", 9.5F, FontStyle.Bold); btn.Cursor = Cursors.Hand;
            return btn;
        }

        private static Color LevelColor(string level)
        {
            switch (level)
            {
                case "4": return Color.FromArgb(34, 100, 60);
                case "3": return Color.FromArgb(30, 80, 130);
                case "2": return Color.FromArgb(140, 100, 20);
                default:  return Color.FromArgb(140, 40, 40);
            }
        }
    }
}
