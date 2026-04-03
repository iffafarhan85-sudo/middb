using System;
using System.Collections.Generic;
using System.Drawing;
using System.IO;
using System.Linq;
using System.Text;
using System.Windows.Forms;
using middb26_2025ga32.Repositories;

namespace middb26_2025ga32.Forms
{
    public class ReportForm : BaseForm
    {
        private ComboBox cmbReportType, cmbFilter;
        private RoundButton btnGenerate, btnExportHtml, btnStudentPdf;
        private ComboBox cmbStudentPdf;
        private DataGridView dgv;
        private Label lblFilter;
        private AssessmentRepository assessmentRepo = new AssessmentRepository();
        private CloRepository cloRepo = new CloRepository();
        private StudentRepository studentRepo = new StudentRepository();
        private StudentEvaluationRepository evalRepo = new StudentEvaluationRepository();

        private static readonly Color Beige    = Color.FromArgb(210, 190, 140);
        private static readonly Color BeigeTxt = Color.FromArgb(3, 12, 28);

        public ReportForm()
        {
            Text = "Reports"; Width = 1020; Height = 700;

            var lblType = new Label { Text = "Report Type:", Left = 20, Top = 76, Width = 105, ForeColor = HighContrastText };
            cmbReportType = new ComboBox { Left = 130, Top = 74, Width = 230, DropDownStyle = ComboBoxStyle.DropDownList };
            cmbReportType.Items.AddRange(new[] {
                "Assessment-wise Class Result",
                "CLO-wise Class Result",
                "Student Performance Report (PDF)"
            });
            cmbReportType.SelectedIndex = 0;
            cmbReportType.BackColor = Color.FromArgb(20, 40, 60);
            cmbReportType.ForeColor = HighContrastText;
            cmbReportType.SelectedIndexChanged += (s, e) => LoadFilterOptions();

            lblFilter = new Label { Text = "Assessment:", Left = 385, Top = 76, Width = 100, ForeColor = HighContrastText };
            cmbFilter = new ComboBox { Left = 490, Top = 74, Width = 220, DropDownStyle = ComboBoxStyle.DropDownList };
            cmbFilter.BackColor = Color.FromArgb(20, 40, 60);
            cmbFilter.ForeColor = HighContrastText;

            btnGenerate   = MakeBtn("Generate",    730, 70, 120, 34);
            btnExportHtml = MakeBtn("Export HTML", 862, 70, 130, 34);
            btnGenerate.Click   += BtnGenerate_Click;
            btnExportHtml.Click += BtnExportHtml_Click;

            // ── Row 2: Quick Student PDF ──────────────────────────────────────
            var pnlStudent = new Panel {
                Left = 0, Top = 112, Width = 1020, Height = 46,
                BackColor = Color.FromArgb(5, 20, 40)
            };
            pnlStudent.Controls.Add(new Label {
                Text = "Quick Student PDF:", Left = 14, Top = 13, Width = 130,
                ForeColor = AccentGold, Font = new Font("Segoe UI", 9F, FontStyle.Bold),
                BackColor = Color.Transparent
            });
            cmbStudentPdf = new ComboBox {
                Left = 152, Top = 10, Width = 320, DropDownStyle = ComboBoxStyle.DropDownList,
                BackColor = Color.FromArgb(20, 40, 60), ForeColor = Color.WhiteSmoke,
                Font = new Font("Segoe UI", 9F)
            };
            pnlStudent.Controls.Add(cmbStudentPdf);

            btnStudentPdf = new RoundButton { Text = "Generate Student PDF", Left = 488, Top = 8, Width = 190, Height = 30 };
            btnStudentPdf.BackColor = Color.FromArgb(6, 35, 20);
            btnStudentPdf.ForeColor = Color.WhiteSmoke;
            btnStudentPdf.FlatStyle = FlatStyle.Flat;
            btnStudentPdf.FlatAppearance.BorderSize = 0;
            btnStudentPdf.Font = new Font("Segoe UI", 9.5F, FontStyle.Bold);
            btnStudentPdf.Cursor = Cursors.Hand;
            btnStudentPdf.Click += BtnStudentPdf_Click;
            pnlStudent.Controls.Add(btnStudentPdf);

            pnlStudent.Controls.Add(new Label {
                Text = "→ Opens in browser → Ctrl+P → Save as PDF",
                Left = 692, Top = 14, Width = 310,
                ForeColor = Color.FromArgb(150, 150, 150),
                Font = new Font("Segoe UI", 8F, FontStyle.Italic),
                BackColor = Color.Transparent
            });

            dgv = new DataGridView {
                Left = 0, Top = 158, Width = 1000, Height = 486,
                ReadOnly = true, AutoGenerateColumns = false,
                SelectionMode = DataGridViewSelectionMode.FullRowSelect,
                AllowUserToAddRows = false,
                AutoSizeColumnsMode = DataGridViewAutoSizeColumnsMode.Fill
            };
            StyleDataGridView(dgv);
            dgv.RowsDefaultCellStyle.BackColor            = Color.FromArgb(250, 245, 230);
            dgv.RowsDefaultCellStyle.ForeColor            = Color.Black;
            dgv.AlternatingRowsDefaultCellStyle.BackColor = Color.FromArgb(235, 228, 210);
            dgv.AlternatingRowsDefaultCellStyle.ForeColor = Color.Black;
            dgv.DefaultCellStyle.SelectionBackColor       = Color.FromArgb(30, 60, 110);
            dgv.DefaultCellStyle.SelectionForeColor       = Color.WhiteSmoke;
            dgv.DefaultCellStyle.ForeColor                = Color.Black;

            Controls.Add(lblType); Controls.Add(cmbReportType);
            Controls.Add(lblFilter); Controls.Add(cmbFilter);
            Controls.Add(btnGenerate); Controls.Add(btnExportHtml);
            Controls.Add(pnlStudent);
            Controls.Add(dgv);

            Load += (s, e) => { LoadFilterOptions(); LoadStudentPdfDropdown(); };
        }

        private RoundButton MakeBtn(string text, int x, int y, int w, int h)
        {
            var btn = new RoundButton { Text = text, Left = x, Top = y, Width = w, Height = h };
            btn.BackColor = Beige; btn.ForeColor = BeigeTxt;
            btn.FlatStyle = FlatStyle.Flat; btn.FlatAppearance.BorderSize = 0;
            btn.Font = new Font("Segoe UI", 9.5F, FontStyle.Bold); btn.Cursor = Cursors.Hand;
            return btn;
        }

        // ── Filter loading ────────────────────────────────────────────────────
        private void LoadStudentPdfDropdown()
        {
            try
            {
                cmbStudentPdf.Items.Clear();
                foreach (var s in studentRepo.GetAll())
                    cmbStudentPdf.Items.Add(new FilterItem {
                        Id   = s.Id,
                        Name = $"{s.FirstName} {s.LastName}  [{s.RegistrationNumber}]"
                    });
                if (cmbStudentPdf.Items.Count > 0) cmbStudentPdf.SelectedIndex = 0;
            }
            catch { /* silently ignore if table empty */ }
        }

        private void BtnStudentPdf_Click(object sender, EventArgs e)
        {
            var item = cmbStudentPdf.SelectedItem as FilterItem;
            if (item == null)
            { MessageBox.Show("Select a student.", "Validation", MessageBoxButtons.OK, MessageBoxIcon.Warning); return; }

            try
            {
                var student = studentRepo.GetById(item.Id);
                if (student == null) { MessageBox.Show("Student not found.", "Error", MessageBoxButtons.OK, MessageBoxIcon.Error); return; }

                var evals = evalRepo.GetByStudent(item.Id).ToList();
                if (evals.Count == 0)
                { MessageBox.Show($"No evaluation data found for {student.FirstName} {student.LastName}.", "Info", MessageBoxButtons.OK, MessageBoxIcon.Information); return; }

                // Save to temp file and open in browser
                string tempPath = Path.Combine(
                    Path.GetTempPath(),
                    $"StudentReport_{student.FirstName}_{student.LastName}_{DateTime.Now:yyyyMMdd_HHmmss}.html");

                File.WriteAllText(tempPath, BuildStudentReportHtml(student, evals), Encoding.UTF8);

                MessageBox.Show(
                    $"Report ready for {student.FirstName} {student.LastName}.\n\n" +
                    "The report will open in your browser.\n" +
                    "To save as PDF:  Ctrl+P  →  Destination: Save as PDF  →  Save",
                    "Report Ready", MessageBoxButtons.OK, MessageBoxIcon.Information);

                System.Diagnostics.Process.Start(tempPath);
            }
            catch (Exception ex) { MessageBox.Show(ex.Message, "Error", MessageBoxButtons.OK, MessageBoxIcon.Error); }
        }

        private void LoadFilterOptions()
        {
            cmbFilter.Items.Clear();
            switch (cmbReportType.SelectedIndex)
            {
                case 0:
                    lblFilter.Text = "Assessment:";
                    foreach (var a in assessmentRepo.GetAll())
                        cmbFilter.Items.Add(new FilterItem { Id = a.Id, Name = a.Title });
                    break;
                case 1:
                    lblFilter.Text = "CLO:";
                    foreach (var c in cloRepo.GetAll())
                        cmbFilter.Items.Add(new FilterItem { Id = c.Id, Name = c.Name });
                    break;
                case 2:
                    lblFilter.Text = "Student:";
                    foreach (var s in studentRepo.GetAll())
                        cmbFilter.Items.Add(new FilterItem { Id = s.Id, Name = $"{s.FirstName} {s.LastName} [{s.RegistrationNumber}]" });
                    break;
            }
            if (cmbFilter.Items.Count > 0) cmbFilter.SelectedIndex = 0;
        }

        // ── Grid columns ──────────────────────────────────────────────────────
        private void SetupColumns(bool isClo)
        {
            dgv.Columns.Clear();
            dgv.Columns.Add(new DataGridViewTextBoxColumn { Name = "colStudent",  HeaderText = "Student",                    DataPropertyName = "StudentName",  Width = 160 });
            dgv.Columns.Add(new DataGridViewTextBoxColumn { Name = "colCategory", HeaderText = isClo ? "CLO" : "Assessment", DataPropertyName = "Category",     Width = 140 });
            dgv.Columns.Add(new DataGridViewTextBoxColumn { Name = "colObtained", HeaderText = "Obtained Marks",             DataPropertyName = "TotalObtained", Width = 120 });
            dgv.Columns.Add(new DataGridViewTextBoxColumn { Name = "colTotal",    HeaderText = "Total Marks",                DataPropertyName = "TotalMarks",    Width = 100 });
            dgv.Columns.Add(new DataGridViewTextBoxColumn { Name = "colPct",      HeaderText = "Percentage (%)",             DataPropertyName = "Percentage",    Width = 110 });
            dgv.Columns.Add(new DataGridViewTextBoxColumn { Name = "colGrade",    HeaderText = "Grade",                      DataPropertyName = "Grade",         Width = 70  });
        }

        private void SetupStudentColumns()
        {
            dgv.Columns.Clear();
            dgv.Columns.Add(new DataGridViewTextBoxColumn { Name = "colAssessment", HeaderText = "Assessment",     DataPropertyName = "AssessmentName", Width = 180 });
            dgv.Columns.Add(new DataGridViewTextBoxColumn { Name = "colComponent",  HeaderText = "Component",      DataPropertyName = "ComponentName",  Width = 180 });
            dgv.Columns.Add(new DataGridViewTextBoxColumn { Name = "colRubric",     HeaderText = "Rubric",         DataPropertyName = "RubricName",     Width = 140 });
            dgv.Columns.Add(new DataGridViewTextBoxColumn { Name = "colLevel",      HeaderText = "Level Obtained", DataPropertyName = "ObtainedLevel",  Width = 100 });
            dgv.Columns.Add(new DataGridViewTextBoxColumn { Name = "colMaxLevel",   HeaderText = "Max Level",      DataPropertyName = "MaxLevel",       Width = 80  });
            dgv.Columns.Add(new DataGridViewTextBoxColumn { Name = "colMarks",      HeaderText = "Component Marks",DataPropertyName = "ComponentMarks", Width = 110 });
            dgv.Columns.Add(new DataGridViewTextBoxColumn { Name = "colObtained",   HeaderText = "Obtained Marks", DataPropertyName = "ObtainedMarks",  Width = 110 });
        }

        // ── Generate ──────────────────────────────────────────────────────────
        private List<ReportRow> _data = new List<ReportRow>();
        private string _title = "";
        private int _selectedStudentId = 0;

        private void BtnGenerate_Click(object sender, EventArgs e)
        {
            var filter = cmbFilter.SelectedItem as FilterItem;
            if (filter == null) { MessageBox.Show("Select a filter option.", "Info", MessageBoxButtons.OK, MessageBoxIcon.Information); return; }

            try
            {
                switch (cmbReportType.SelectedIndex)
                {
                    case 0:
                        _title = $"Assessment-wise Result: {filter.Name}";
                        SetupColumns(false);
                        _data = BuildAssessmentReport(filter.Id);
                        dgv.DataSource = _data;
                        break;
                    case 1:
                        _title = $"CLO-wise Result: {filter.Name}";
                        SetupColumns(true);
                        _data = BuildCloReport(filter.Id);
                        dgv.DataSource = _data;
                        break;
                    case 2:
                        _selectedStudentId = filter.Id;
                        _title = $"Student Report: {filter.Name}";
                        SetupStudentColumns();
                        var evals = evalRepo.GetByStudent(filter.Id).ToList();
                        dgv.DataSource = evals;
                        _data = null; // student report uses separate export
                        break;
                }
            }
            catch (Exception ex) { MessageBox.Show(ex.Message, "Error", MessageBoxButtons.OK, MessageBoxIcon.Error); }
        }

        // ── Class reports ─────────────────────────────────────────────────────
        private List<ReportRow> BuildAssessmentReport(int assessmentId)
        {
            var sql = $@"
                SELECT CONCAT(s.FirstName,' ',s.LastName) AS StudentName,
                       a.Title AS Category,
                       SUM(ROUND((CAST(rl.MeasurementLevel AS UNSIGNED) /
                           COALESCE((SELECT MAX(CAST(rl2.MeasurementLevel AS UNSIGNED))
                                      FROM RubricLevel rl2 WHERE rl2.RubricId=r.id),4))
                           * ac.TotalMarks, 2)) AS TotalObtained,
                       SUM(ac.TotalMarks) AS TotalMarks
                FROM StudentResult sr
                INNER JOIN Student s              ON sr.StudentId=s.Id
                INNER JOIN AssessmentComponent ac ON sr.AssessmentComponentId=ac.Id
                INNER JOIN Assesment a            ON ac.AssessmentId=a.Id
                INNER JOIN RubricLevel rl         ON sr.RubricMeasurementId=rl.Id
                INNER JOIN Rubric r               ON rl.RubricId=r.id
                WHERE ac.AssessmentId={assessmentId}
                GROUP BY sr.StudentId, a.Id ORDER BY s.FirstName";
            return RunReportQuery(sql);
        }

        private List<ReportRow> BuildCloReport(int cloId)
        {
            var sql = $@"
                SELECT CONCAT(s.FirstName,' ',s.LastName) AS StudentName,
                       c.Name AS Category,
                       SUM(ROUND((CAST(rl.MeasurementLevel AS UNSIGNED) /
                           COALESCE((SELECT MAX(CAST(rl2.MeasurementLevel AS UNSIGNED))
                                      FROM RubricLevel rl2 WHERE rl2.RubricId=r.id),4))
                           * ac.TotalMarks, 2)) AS TotalObtained,
                       SUM(ac.TotalMarks) AS TotalMarks
                FROM StudentResult sr
                INNER JOIN Student s              ON sr.StudentId=s.Id
                INNER JOIN AssessmentComponent ac ON sr.AssessmentComponentId=ac.Id
                INNER JOIN RubricLevel rl         ON sr.RubricMeasurementId=rl.Id
                INNER JOIN Rubric r               ON rl.RubricId=r.id
                INNER JOIN Clo c                  ON r.CloId=c.Id
                WHERE c.Id={cloId}
                GROUP BY sr.StudentId, c.Id ORDER BY s.FirstName";
            return RunReportQuery(sql);
        }

        private List<ReportRow> RunReportQuery(string sql)
        {
            var rows = new List<ReportRow>();
            using (var rdr = DatabaseHelper.Instance.getData(sql))
            {
                while (rdr.Read())
                {
                    var obtained = rdr.IsDBNull(2) ? 0m : rdr.GetDecimal(2);
                    var total    = rdr.IsDBNull(3) ? 0m : rdr.GetDecimal(3);
                    var pct      = total > 0 ? Math.Round(obtained / total * 100, 2) : 0m;
                    rows.Add(new ReportRow {
                        StudentName   = rdr.IsDBNull(0) ? "" : rdr.GetString(0),
                        Category      = rdr.IsDBNull(1) ? "" : rdr.GetString(1),
                        TotalObtained = obtained, TotalMarks = total,
                        Percentage    = pct, Grade = GetGrade(pct)
                    });
                }
            }
            return rows;
        }

        // ── Export ────────────────────────────────────────────────────────────
        private void BtnExportHtml_Click(object sender, EventArgs e)
        {
            if (cmbReportType.SelectedIndex == 2)
            {
                ExportStudentReport();
                return;
            }
            if (_data == null || _data.Count == 0)
            { MessageBox.Show("Generate a report first.", "Info", MessageBoxButtons.OK, MessageBoxIcon.Information); return; }
            ExportClassReport();
        }

        private void ExportClassReport()
        {
            var dlg = new SaveFileDialog { Filter = "HTML Files|*.html", FileName = _title.Replace(":", "-").Replace("/", "-") + ".html" };
            if (dlg.ShowDialog() != DialogResult.OK) return;
            var html = BuildClassReportHtml(_data, _title);
            File.WriteAllText(dlg.FileName, html, Encoding.UTF8);
            MessageBox.Show($"Exported.\n\nOpen in browser → Print → Save as PDF.", "Done", MessageBoxButtons.OK, MessageBoxIcon.Information);
            try { System.Diagnostics.Process.Start(dlg.FileName); } catch { }
        }

        private void ExportStudentReport()
        {
            var filter = cmbFilter.SelectedItem as FilterItem;
            if (filter == null) { MessageBox.Show("Select a student first.", "Info", MessageBoxButtons.OK, MessageBoxIcon.Information); return; }

            var student = studentRepo.GetById(filter.Id);
            if (student == null) { MessageBox.Show("Student not found.", "Error", MessageBoxButtons.OK, MessageBoxIcon.Error); return; }

            var evals = evalRepo.GetByStudent(filter.Id).ToList();
            if (evals.Count == 0) { MessageBox.Show("No evaluation data found for this student.", "Info", MessageBoxButtons.OK, MessageBoxIcon.Information); return; }

            var dlg = new SaveFileDialog {
                Filter   = "HTML Files|*.html",
                FileName = $"StudentReport_{student.FirstName}_{student.LastName}.html"
            };
            if (dlg.ShowDialog() != DialogResult.OK) return;

            var html = BuildStudentReportHtml(student, evals);
            File.WriteAllText(dlg.FileName, html, Encoding.UTF8);
            MessageBox.Show($"Report exported.\n\nOpen in browser → File → Print → Save as PDF.", "Done", MessageBoxButtons.OK, MessageBoxIcon.Information);
            try { System.Diagnostics.Process.Start(dlg.FileName); } catch { }
        }

        // ── HTML builders ─────────────────────────────────────────────────────

        private string BuildClassReportHtml(List<ReportRow> data, string title)
        {
            var avg = data.Count > 0 ? data.Average(r => r.Percentage) : 0;
            var sb  = new StringBuilder();
            sb.Append(HtmlHead(title));
            sb.AppendLine($"<div class='header-bar'><h1>{title}</h1><p>Generated: {DateTime.Now:dd MMM yyyy, HH:mm}</p></div>");
            sb.AppendLine("<p class='formula'>Formula: Obtained Marks = (Rubric Level ÷ Max Rubric Level) × Component Marks</p>");
            sb.AppendLine("<table><thead><tr><th>#</th><th>Student</th><th>Category</th><th>Obtained</th><th>Total</th><th>Percentage</th><th>Grade</th></tr></thead><tbody>");
            int i = 1;
            foreach (var row in data)
            {
                string cls = row.Percentage >= 50 ? "pass" : "fail";
                sb.AppendLine($"<tr><td>{i++}</td><td>{row.StudentName}</td><td>{row.Category}</td>" +
                              $"<td>{row.TotalObtained:F2}</td><td>{row.TotalMarks:F2}</td>" +
                              $"<td>{ProgressBar(row.Percentage)}</td>" +
                              $"<td class='{cls}'>{row.Grade}</td></tr>");
            }
            sb.AppendLine("</tbody></table>");
            sb.AppendLine($"<div class='summary-box'><span>Total Students: <b>{data.Count}</b></span><span>Class Average: <b>{avg:F2}%</b></span><span>Pass Rate: <b>{data.Count(r => r.Percentage >= 50) * 100 / Math.Max(1, data.Count)}%</b></span></div>");
            sb.AppendLine(HtmlFoot());
            return sb.ToString();
        }

        private string BuildStudentReportHtml(Models.Student student, List<Models.StudentEvaluation> evals)
        {
            // Aggregate totals
            decimal totalObtained = evals.Sum(e => e.ObtainedMarks);
            decimal totalMarks    = evals.Sum(e => e.ComponentMarks);
            decimal overallPct    = totalMarks > 0 ? Math.Round(totalObtained / totalMarks * 100, 2) : 0;
            string  overallGrade  = GetGrade(overallPct);

            // Group by assessment
            var byAssessment = evals.GroupBy(e => e.AssessmentName).OrderBy(g => g.Key).ToList();

            var sb = new StringBuilder();
            string fullName = $"{student.FirstName} {student.LastName}";
            sb.Append(HtmlHead($"Student Report — {fullName}"));

            // ── Cover / header ────────────────────────────────────────────────
            sb.AppendLine("<div class='student-header'>");
            sb.AppendLine($"  <div class='avatar'>{student.FirstName?[0]}{student.LastName?[0]}</div>");
            sb.AppendLine("  <div class='student-info'>");
            sb.AppendLine($"    <h1>{fullName}</h1>");
            sb.AppendLine($"    <p><span class='info-label'>Registration No:</span> {student.RegistrationNumber}</p>");
            sb.AppendLine($"    <p><span class='info-label'>Email:</span> {student.Email ?? "—"}</p>");
            sb.AppendLine($"    <p><span class='info-label'>Contact:</span> {student.Contact ?? "—"}</p>");
            sb.AppendLine($"    <p><span class='info-label'>Status:</span> {student.Status ?? "—"}</p>");
            sb.AppendLine($"    <p><span class='info-label'>Report Date:</span> {DateTime.Now:dd MMMM yyyy}</p>");
            sb.AppendLine("  </div>");
            sb.AppendLine($"  <div class='overall-badge {(overallPct >= 50 ? "pass-badge" : "fail-badge")}'>");
            sb.AppendLine($"    <div class='badge-grade'>{overallGrade}</div>");
            sb.AppendLine($"    <div class='badge-pct'>{overallPct:F1}%</div>");
            sb.AppendLine($"    <div class='badge-label'>Overall</div>");
            sb.AppendLine("  </div>");
            sb.AppendLine("</div>");

            // ── Summary cards ─────────────────────────────────────────────────
            sb.AppendLine("<div class='cards'>");
            sb.AppendLine(Card("Total Obtained", $"{totalObtained:F2}", "marks", "#1a6b3a"));
            sb.AppendLine(Card("Total Marks",    $"{totalMarks:F2}",    "marks", "#1a3a6b"));
            sb.AppendLine(Card("Percentage",     $"{overallPct:F1}%",   "",      overallPct >= 50 ? "#1a6b3a" : "#8b1a1a"));
            sb.AppendLine(Card("Assessments",    $"{byAssessment.Count}", "evaluated", "#5a3a1a"));
            sb.AppendLine("</div>");

            // ── Overall progress bar ──────────────────────────────────────────
            sb.AppendLine("<div class='section-title'>Overall Performance</div>");
            sb.AppendLine($"<div class='big-progress-wrap'><div class='big-progress-bar' style='width:{Math.Min(overallPct,100)}%'>{overallPct:F1}%</div></div>");

            // ── Per-assessment breakdown ──────────────────────────────────────
            sb.AppendLine("<div class='section-title'>Assessment Breakdown</div>");
            foreach (var group in byAssessment)
            {
                decimal aObtained = group.Sum(e => e.ObtainedMarks);
                decimal aTotal    = group.Sum(e => e.ComponentMarks);
                decimal aPct      = aTotal > 0 ? Math.Round(aObtained / aTotal * 100, 2) : 0;
                string  aGrade    = GetGrade(aPct);

                sb.AppendLine($"<div class='assessment-block'>");
                sb.AppendLine($"  <div class='assessment-title'>{group.Key} <span class='a-grade {(aPct >= 50 ? "pass" : "fail")}'>{aGrade} ({aPct:F1}%)</span></div>");
                sb.AppendLine($"  {ProgressBar(aPct)}");
                sb.AppendLine("  <table class='detail-table'><thead><tr><th>Component</th><th>Rubric</th><th>Level</th><th>Max</th><th>Marks</th><th>Obtained</th></tr></thead><tbody>");
                foreach (var ev in group)
                {
                    string levelLabel = LevelLabel(ev.ObtainedLevel);
                    sb.AppendLine($"  <tr><td>{ev.ComponentName}</td><td>{ev.RubricName}</td>" +
                                  $"<td><span class='level-badge level-{ev.ObtainedLevel}'>{ev.ObtainedLevel} — {levelLabel}</span></td>" +
                                  $"<td>{ev.MaxLevel}</td><td>{ev.ComponentMarks:F2}</td><td><b>{ev.ObtainedMarks:F2}</b></td></tr>");
                }
                sb.AppendLine($"  </tbody><tfoot><tr><td colspan='5'><b>Assessment Total</b></td><td><b>{aObtained:F2} / {aTotal:F2}</b></td></tr></tfoot></table>");
                sb.AppendLine("</div>");
            }

            // ── Formula note ──────────────────────────────────────────────────
            sb.AppendLine("<div class='formula-note'>Formula: Obtained Marks = (Rubric Level ÷ Max Rubric Level) × Component Marks</div>");
            sb.AppendLine(HtmlFoot());
            return sb.ToString();
        }

        // ── HTML helpers ──────────────────────────────────────────────────────

        private static string HtmlHead(string title) => $@"<!DOCTYPE html>
<html lang='en'><head><meta charset='utf-8'>
<title>{title}</title>
<style>
*{{box-sizing:border-box;margin:0;padding:0}}
body{{font-family:'Segoe UI',Arial,sans-serif;background:#f0ede6;color:#1a1a1a;padding:30px}}
/* Header bar */
.header-bar{{background:linear-gradient(135deg,#062314,#0a3c28);color:#fff;padding:24px 28px;border-radius:10px;margin-bottom:20px}}
.header-bar h1{{font-size:22px;font-weight:700}}
.header-bar p{{font-size:12px;opacity:.75;margin-top:4px}}
/* Student header */
.student-header{{display:flex;align-items:center;gap:24px;background:linear-gradient(135deg,#062314,#0a3c28);color:#fff;padding:28px;border-radius:12px;margin-bottom:24px}}
.avatar{{width:72px;height:72px;border-radius:50%;background:rgba(255,255,255,.2);display:flex;align-items:center;justify-content:center;font-size:26px;font-weight:700;flex-shrink:0;border:3px solid rgba(255,255,255,.4)}}
.student-info{{flex:1}}
.student-info h1{{font-size:24px;font-weight:700;margin-bottom:8px}}
.student-info p{{font-size:13px;opacity:.85;margin:2px 0}}
.info-label{{opacity:.65;margin-right:6px}}
.overall-badge{{text-align:center;padding:16px 20px;border-radius:10px;min-width:100px;flex-shrink:0}}
.pass-badge{{background:rgba(26,107,58,.8)}}
.fail-badge{{background:rgba(139,26,26,.8)}}
.badge-grade{{font-size:32px;font-weight:800;color:#fff}}
.badge-pct{{font-size:14px;color:rgba(255,255,255,.85);margin-top:2px}}
.badge-label{{font-size:11px;color:rgba(255,255,255,.6);margin-top:2px;text-transform:uppercase;letter-spacing:1px}}
/* Cards */
.cards{{display:flex;gap:14px;margin-bottom:24px;flex-wrap:wrap}}
.card{{flex:1;min-width:140px;background:#fff;border-radius:10px;padding:16px 18px;box-shadow:0 2px 8px rgba(0,0,0,.08)}}
.card-value{{font-size:26px;font-weight:800;margin-bottom:2px}}
.card-label{{font-size:11px;color:#666;text-transform:uppercase;letter-spacing:.5px}}
.card-sub{{font-size:11px;color:#999;margin-top:2px}}
/* Section titles */
.section-title{{font-size:15px;font-weight:700;color:#062314;border-left:4px solid #062314;padding-left:10px;margin:24px 0 12px}}
/* Big progress */
.big-progress-wrap{{background:#ddd;border-radius:20px;height:28px;overflow:hidden;margin-bottom:24px}}
.big-progress-bar{{height:100%;background:linear-gradient(90deg,#062314,#1a8a50);border-radius:20px;display:flex;align-items:center;justify-content:flex-end;padding-right:10px;color:#fff;font-size:13px;font-weight:700;min-width:40px;transition:width .3s}}
/* Assessment blocks */
.assessment-block{{background:#fff;border-radius:10px;padding:18px 20px;margin-bottom:18px;box-shadow:0 2px 8px rgba(0,0,0,.07)}}
.assessment-title{{font-size:15px;font-weight:700;color:#062314;margin-bottom:10px}}
.a-grade{{font-size:13px;font-weight:600;margin-left:10px;padding:2px 10px;border-radius:12px;background:#f0f0f0}}
.a-grade.pass{{background:#e6f4ec;color:#1a6b3a}}
.a-grade.fail{{background:#fce8e8;color:#8b1a1a}}
/* Progress bar inline */
.prog-wrap{{background:#e8e8e8;border-radius:10px;height:10px;overflow:hidden;margin:8px 0 14px}}
.prog-bar{{height:100%;border-radius:10px;background:linear-gradient(90deg,#062314,#1a8a50)}}
.prog-bar.low{{background:linear-gradient(90deg,#8b1a1a,#c0392b)}}
/* Detail table */
.detail-table{{width:100%;border-collapse:collapse;font-size:13px;margin-top:8px}}
.detail-table th{{background:#062314;color:#fff;padding:8px 12px;text-align:left;font-weight:600}}
.detail-table td{{padding:7px 12px;border-bottom:1px solid #eee}}
.detail-table tbody tr:nth-child(even){{background:#f9f7f3}}
.detail-table tfoot td{{background:#f0ede6;font-weight:700;padding:8px 12px;border-top:2px solid #062314}}
/* Level badges */
.level-badge{{display:inline-block;padding:2px 10px;border-radius:10px;font-size:12px;font-weight:600}}
.level-4{{background:#e6f4ec;color:#1a6b3a}}
.level-3{{background:#e6eef4;color:#1a3a6b}}
.level-2{{background:#fef9e6;color:#7a5a00}}
.level-1{{background:#fce8e8;color:#8b1a1a}}
/* Class report table */
table{{width:100%;border-collapse:collapse;background:#fff;border-radius:10px;overflow:hidden;box-shadow:0 2px 8px rgba(0,0,0,.07);margin-bottom:20px}}
th{{background:#062314;color:#fff;padding:10px 14px;text-align:left;font-size:13px}}
td{{padding:9px 14px;border-bottom:1px solid #eee;font-size:13px}}
tbody tr:nth-child(even){{background:#f9f7f3}}
.pass{{color:#1a6b3a;font-weight:700}}
.fail{{color:#8b1a1a;font-weight:700}}
/* Summary box */
.summary-box{{display:flex;gap:30px;background:#fff;border-radius:10px;padding:16px 20px;box-shadow:0 2px 8px rgba(0,0,0,.07);margin-bottom:20px;font-size:14px}}
/* Formula */
.formula{{background:#e8f0e8;border-left:4px solid #062314;padding:10px 16px;font-style:italic;font-size:13px;border-radius:0 6px 6px 0;margin-bottom:20px}}
.formula-note{{background:#e8f0e8;border-left:4px solid #062314;padding:10px 16px;font-style:italic;font-size:12px;border-radius:0 6px 6px 0;margin-top:24px;color:#444}}
/* Print */
@media print{{body{{padding:10px;background:#fff}}.assessment-block{{break-inside:avoid}}}}
</style></head><body>
";

        private static string HtmlFoot() =>
            "<p style='margin-top:30px;font-size:11px;color:#999;text-align:center;'>Open in browser → File → Print → Save as PDF &nbsp;|&nbsp; CS104 Database Systems — Evaluation Management System</p></body></html>";

        private static string Card(string label, string value, string sub, string color) =>
            $"<div class='card'><div class='card-value' style='color:{color}'>{value}</div><div class='card-label'>{label}</div><div class='card-sub'>{sub}</div></div>";

        private static string ProgressBar(decimal pct)
        {
            double w = Math.Min((double)pct, 100);
            string cls = pct >= 50 ? "" : " low";
            return $"<div class='prog-wrap'><div class='prog-bar{cls}' style='width:{w:F1}%'></div></div>";
        }

        private static string LevelLabel(int level)
        {
            switch (level)
            {
                case 4: return "Exceptional";
                case 3: return "Good";
                case 2: return "Fair";
                case 1: return "Unsatisfactory";
                default: return "—";
            }
        }

        private static string GetGrade(decimal pct)
        {
            if (pct >= 90) return "A+";
            if (pct >= 85) return "A";
            if (pct >= 80) return "B+";
            if (pct >= 75) return "B";
            if (pct >= 70) return "C+";
            if (pct >= 65) return "C";
            if (pct >= 50) return "D";
            return "F";
        }

        private class FilterItem { public int Id; public string Name; public override string ToString() => Name; }

        public class ReportRow
        {
            public string  StudentName   { get; set; }
            public string  Category      { get; set; }
            public decimal TotalObtained { get; set; }
            public decimal TotalMarks    { get; set; }
            public decimal Percentage    { get; set; }
            public string  Grade         { get; set; }
        }
    }
}
