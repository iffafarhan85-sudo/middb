using System;
using System.Drawing;
using System.Windows.Forms;
using middb26_2025ga32.Forms;

namespace middb26_2025ga32
{
    public partial class Form1 : Forms.BaseForm
    {
        public Form1()
        {
            InitializeComponent();

            try
            {
                using (var conn = DatabaseHelper.Instance.getConnection()) { }
            }
            catch (Exception ex)
            {
                MessageBox.Show($"Connection failed: {ex.Message}", "DB Connection", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }

            this.BackColor = Color.FromArgb(3, 12, 28);
            this.ForeColor = Color.WhiteSmoke;
            this.Width = 700;
            this.Height = 520;
            this.Text = "Evaluation Management System";

            // Title label
            var lblTitle = new Label
            {
                Text = "Evaluation Management System",
                Left = 0, Top = 74, Width = 680,
                ForeColor = Color.FromArgb(212, 175, 55),
                Font = new Font("Segoe UI", 13F, FontStyle.Bold),
                TextAlign = ContentAlignment.MiddleCenter
            };
            Controls.Add(lblTitle);

            // Section label - Management
            var lblMgmt = new Label { Text = "MANAGEMENT", Left = 30, Top = 120, Width = 200, ForeColor = Color.FromArgb(212, 175, 55), Font = new Font("Segoe UI", 8F, FontStyle.Bold) };
            Controls.Add(lblMgmt);

            // Row 1: Students, CLOs, Rubrics
            AddNavButton("Students", 30, 140, () => new StudentsForm().ShowDialog());
            AddNavButton("CLOs", 210, 140, () => new CloForm().ShowDialog());
            AddNavButton("Rubrics", 390, 140, () => new RubricForm().ShowDialog());

            // Row 2: Assessments, Rubric Levels, Evaluations
            AddNavButton("Assessments", 30, 220, () => new AssessmentForm().ShowDialog());
            AddNavButton("Rubric Levels", 210, 220, () => new RubricForm().ShowDialog());
            AddNavButton("Evaluations", 390, 220, () => new EvaluationForm().ShowDialog());

            // Section label - Reports
            var lblRep = new Label { Text = "REPORTS", Left = 30, Top = 310, Width = 200, ForeColor = Color.FromArgb(212, 175, 55), Font = new Font("Segoe UI", 8F, FontStyle.Bold) };
            Controls.Add(lblRep);

            // Row 3: Reports
            AddNavButton("View Reports", 30, 330, () => new ReportForm().ShowDialog());
        }

        private void AddNavButton(string text, int x, int y, Action onClick)
        {
            var btn = new Button
            {
                Text = text,
                Left = x, Top = y,
                Width = 160, Height = 60,
                Font = new Font("Segoe UI", 10F, FontStyle.Bold)
            };
            StyleButton(btn);
            btn.ForeColor = Color.WhiteSmoke;
            btn.Click += (s, e) => onClick();
            Controls.Add(btn);
        }
    }
}
