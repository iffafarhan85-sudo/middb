using System;
using System.Collections.Generic;
using System.Drawing;
using System.Drawing.Drawing2D;
using System.Linq;
using System.Windows.Forms;
using middb26_2025ga32.Models;
using middb26_2025ga32.Repositories;

namespace middb26_2025ga32.Forms
{
    // Shows all 4 rubric levels as visual cards (Exceptional/Good/Fair/Unsatisfactory)
    // Teacher can click any card to edit that level's details
    public class RubricLevelForm : BaseForm
    {
        private RubricLevelRepository repo = new RubricLevelRepository();
        private int rubricId;
        private string rubricDetails;

        // The 4 standard stages from the PDF
        private static readonly (string Level, string Label, Color CardColor)[] Stages =
        {
            ("4", "Exceptional",    Color.FromArgb(34, 100, 60)),
            ("3", "Good",           Color.FromArgb(30, 80, 130)),
            ("2", "Fair",           Color.FromArgb(140, 100, 20)),
            ("1", "Unsatisfactory", Color.FromArgb(140, 40, 40))
        };

        private Panel[] _cards = new Panel[4];
        private Label[] _detailLabels = new Label[4];
        private RoundButton btnAddAll, btnClose;

        public RubricLevelForm(int rubricId, string rubricDetails)
        {
            this.rubricId = rubricId;
            this.rubricDetails = rubricDetails;
            Text = $"Rubric Levels — {rubricDetails}";
            Width = 860; Height = 620;

            // Rubric name banner
            var banner = new Label
            {
                Text = $"Rubric:  {rubricDetails}",
                Left = 10, Top = 74, Width = 820,
                ForeColor = AccentGold,
                Font = new Font("Segoe UI", 11F, FontStyle.Bold)
            };
            Controls.Add(banner);

            // Instruction label
            var hint = new Label
            {
                Text = "Click any level card to edit its description. All 4 levels follow the standard rubric scale.",
                Left = 10, Top = 100, Width = 820,
                ForeColor = Color.FromArgb(180, 180, 180),
                Font = new Font("Segoe UI", 8.5F, FontStyle.Italic)
            };
            Controls.Add(hint);

            // Build 4 cards side by side
            int cardX = 10, cardY = 126, cardW = 196, cardH = 360, cardGap = 12;
            for (int i = 0; i < 4; i++)
            {
                int idx = i; // capture for lambda
                var (level, label, cardColor) = Stages[i];

                var card = new Panel
                {
                    Left = cardX + i * (cardW + cardGap),
                    Top = cardY, Width = cardW, Height = cardH,
                    BackColor = cardColor,
                    Cursor = Cursors.Hand
                };
                card.Paint += (s, e) => DrawCardBorder(e.Graphics, (Panel)s);

                // Level badge
                var badge = new Label
                {
                    Text = $"Level {level}",
                    Left = 0, Top = 10, Width = cardW,
                    TextAlign = ContentAlignment.MiddleCenter,
                    ForeColor = Color.White,
                    Font = new Font("Segoe UI", 9F, FontStyle.Bold),
                    BackColor = Color.Transparent
                };

                // Stage name
                var stageLbl = new Label
                {
                    Text = label,
                    Left = 0, Top = 34, Width = cardW,
                    TextAlign = ContentAlignment.MiddleCenter,
                    ForeColor = Color.White,
                    Font = new Font("Segoe UI", 13F, FontStyle.Bold),
                    BackColor = Color.Transparent
                };

                // Divider
                var divider = new Panel
                {
                    Left = 16, Top = 66, Width = cardW - 32, Height = 1,
                    BackColor = Color.FromArgb(80, 255, 255, 255)
                };

                // Details text (editable description)
                var detailLbl = new Label
                {
                    Left = 8, Top = 76, Width = cardW - 16, Height = cardH - 110,
                    ForeColor = Color.FromArgb(230, 230, 230),
                    Font = new Font("Segoe UI", 8.5F),
                    BackColor = Color.Transparent,
                    Text = "(click to add description)",
                    AutoSize = false
                };
                _detailLabels[i] = detailLbl;

                // Edit button at bottom of card
                var editBtn = new RoundButton
                {
                    Text = "Edit",
                    Left = 16, Top = cardH - 46, Width = cardW - 32, Height = 34,
                    BackColor = Color.FromArgb(255, 255, 255, 40),
                    ForeColor = Color.White,
                    FlatStyle = FlatStyle.Flat,
                    Font = new Font("Segoe UI", 9F, FontStyle.Bold),
                    Cursor = Cursors.Hand
                };
                editBtn.FlatAppearance.BorderSize = 0;
                editBtn.Click += (s, e) => OpenEdit(idx);
                card.Click    += (s, e) => OpenEdit(idx);
                badge.Click   += (s, e) => OpenEdit(idx);
                stageLbl.Click += (s, e) => OpenEdit(idx);
                detailLbl.Click += (s, e) => OpenEdit(idx);

                card.Controls.Add(badge);
                card.Controls.Add(stageLbl);
                card.Controls.Add(divider);
                card.Controls.Add(detailLbl);
                card.Controls.Add(editBtn);
                Controls.Add(card);
                _cards[i] = card;
            }

            // Bottom buttons
            int btnY = cardY + cardH + 16;
            btnAddAll = MakeBtn("Auto-fill All 4 Levels", 10, btnY, 200, 38,
                Color.FromArgb(210, 190, 140), Color.FromArgb(3, 12, 28));
            btnClose  = MakeBtn("Close", 220, btnY, 120, 38,
                Color.FromArgb(60, 60, 80), Color.WhiteSmoke);

            btnAddAll.Click += BtnAddAll_Click;
            btnClose.Click  += (s, e) => Close();

            Controls.Add(btnAddAll);
            Controls.Add(btnClose);

            Load += (s, e) => RefreshCards();
        }

        private void DrawCardBorder(Graphics g, Panel card)
        {
            g.SmoothingMode = SmoothingMode.AntiAlias;
            var rect = new Rectangle(1, 1, card.Width - 2, card.Height - 2);
            using (var path = RoundPath(rect, 10))
            using (var pen = new Pen(Color.FromArgb(60, 255, 255, 255), 1))
                g.DrawPath(pen, path);
        }

        private GraphicsPath RoundPath(Rectangle r, int radius)
        {
            int d = radius * 2;
            var p = new GraphicsPath();
            p.AddArc(r.X, r.Y, d, d, 180, 90);
            p.AddArc(r.Right - d, r.Y, d, d, 270, 90);
            p.AddArc(r.Right - d, r.Bottom - d, d, d, 0, 90);
            p.AddArc(r.X, r.Bottom - d, d, d, 90, 90);
            p.CloseFigure();
            return p;
        }

        private void OpenEdit(int stageIndex)
        {
            var (level, label, _) = Stages[stageIndex];
            var existing = repo.GetByRubricId(rubricId).FirstOrDefault(r => r.MeasurementLevel == level);
            var form = new RubricLevelEditForm(rubricId, level, label, existing);
            if (form.ShowDialog() == DialogResult.OK) RefreshCards();
        }

        // Auto-fill: insert all 4 standard levels if they don't exist yet
        private void BtnAddAll_Click(object sender, EventArgs e)
        {
            var existing = repo.GetByRubricId(rubricId).ToList();
            int added = 0;
            foreach (var (level, label, _) in Stages)
            {
                if (!existing.Any(r => r.MeasurementLevel == level))
                {
                    repo.Insert(new RubricLevel
                    {
                        RubricId         = rubricId,
                        MeasurementLevel = level,
                        Details          = label  // default text = stage name
                    });
                    added++;
                }
            }
            RefreshCards();
            MessageBox.Show(added > 0 ? $"{added} level(s) added." : "All levels already exist.", "Done", MessageBoxButtons.OK, MessageBoxIcon.Information);
        }

        private void RefreshCards()
        {
            var levels = repo.GetByRubricId(rubricId).ToList();
            for (int i = 0; i < 4; i++)
            {
                var (level, label, _) = Stages[i];
                var match = levels.FirstOrDefault(r => r.MeasurementLevel == level);
                _detailLabels[i].Text = match != null && !string.IsNullOrWhiteSpace(match.Details)
                    ? match.Details
                    : $"(click to add description for {label})";
            }
        }

        private RoundButton MakeBtn(string text, int x, int y, int w, int h, Color bg, Color fg)
        {
            var btn = new RoundButton { Text = text, Left = x, Top = y, Width = w, Height = h };
            btn.BackColor = bg; btn.ForeColor = fg;
            btn.FlatStyle = FlatStyle.Flat; btn.FlatAppearance.BorderSize = 0;
            btn.Font = new Font("Segoe UI", 9.5F, FontStyle.Bold); btn.Cursor = Cursors.Hand;
            return btn;
        }
    }
}
