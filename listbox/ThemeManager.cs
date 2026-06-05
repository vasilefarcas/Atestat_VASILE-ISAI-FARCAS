using System;
using System.Drawing;
using System.Windows.Forms;

namespace LICENTA_VASILE_ISAI_FARCAS
{
    public static class ThemeManager
    {
        // Palette
        public static readonly Color Background  = Color.FromArgb(15,  17,  22);
        public static readonly Color Surface     = Color.FromArgb(24,  27,  34);
        public static readonly Color SurfaceAlt  = Color.FromArgb(33,  37,  46);
        public static readonly Color Sidebar     = Color.FromArgb(19,  21,  29);
        public static readonly Color Accent      = Color.FromArgb(99, 102, 241);  // indigo
        public static readonly Color AccentHover = Color.FromArgb(79,  82, 210);
        public static readonly Color Danger      = Color.FromArgb(220,  53,  69);
        public static readonly Color DangerHover = Color.FromArgb(185,  28,  40);
        public static readonly Color Success     = Color.FromArgb( 40, 167,  69);
        public static readonly Color Text        = Color.FromArgb(220, 220, 230);
        public static readonly Color Muted       = Color.FromArgb(130, 130, 155);
        public static readonly Color Border      = Color.FromArgb( 50,  54,  68);

        private static readonly Font DefaultFont = new Font("Segoe UI", 9.5F, FontStyle.Regular, GraphicsUnit.Point);
        private static readonly Font BoldFont    = new Font("Segoe UI", 9.5F, FontStyle.Bold,    GraphicsUnit.Point);
        private static readonly Font TitleFont   = new Font("Segoe UI", 13F,  FontStyle.Bold,    GraphicsUnit.Point);

        public static void Apply(Form form)
        {
            if (form == null) return;
            form.BackColor = Background;
            form.ForeColor = Text;
            try { form.Font = DefaultFont; } catch { }
            ApplyToAll(form.Controls);
        }

        private static void ApplyToAll(Control.ControlCollection controls)
        {
            foreach (Control c in controls)
                ApplyToControl(c);
        }

        private static void ApplyToControl(Control c)
        {
            if (c == null) return;

            if (c is TextBox tb)
            {
                tb.BackColor = SurfaceAlt;
                tb.ForeColor = Text;
                tb.BorderStyle = BorderStyle.FixedSingle;
                tb.Font = DefaultFont;
                // no recursion needed
                return;
            }

            if (c is ComboBox cb)
            {
                cb.BackColor = SurfaceAlt;
                cb.ForeColor = Text;
                cb.FlatStyle = FlatStyle.Flat;
                cb.Font = DefaultFont;
                return;
            }

            if (c is ListBox lb)
            {
                lb.BackColor = SurfaceAlt;
                lb.ForeColor = Text;
                lb.Font = DefaultFont;
                return;
            }

            if (c is DataGridView dgv)
            {
                StyleDataGridView(dgv);
                return;
            }

            if (c is Button btn)
            {
                StyleButton(btn);
                return;
            }

            if (c is Label lbl)
            {
                lbl.ForeColor = Text;
                lbl.BackColor = Color.Transparent;
                try { lbl.Font = lbl.Font.Size >= 14f ? TitleFont : DefaultFont; } catch { }
                return;
            }

            if (c is PictureBox)
                return; // leave images untouched

            // Panels and everything else: paint dark, then recurse into children
            try { c.BackColor = Surface; }   catch { }
            try { c.ForeColor = Text; }      catch { }
            try { c.Font = DefaultFont; }    catch { }

            ApplyToAll(c.Controls);
        }

        private static void StyleButton(Button btn)
        {
            string t = btn.Text ?? "";
            bool isDanger  = t == "Sterge"  || t.Contains("Delete") || t.Contains("Remove");
            bool isSuccess = t.Contains("Add") || t.Contains("Adauga") || t.Contains("Register");
            bool isNeutral = t == "Iesire"   || t == "Exit"  || t.Contains("Cancel") || t.Contains("Close");

            Color normal, hover;
            if (isDanger)       { normal = Danger;  hover = DangerHover; }
            else if (isNeutral) { normal = SurfaceAlt; hover = Border;   }
            else if (isSuccess) { normal = Success; hover = Color.FromArgb(30, 140, 55); }
            else                { normal = Accent;  hover = AccentHover; }

            btn.FlatStyle = FlatStyle.Flat;
            btn.UseVisualStyleBackColor = false;
            btn.BackColor = normal;
            btn.ForeColor = Color.White;
            btn.Font = DefaultFont;
            btn.Cursor = Cursors.Hand;
            try
            {
                btn.FlatAppearance.BorderSize = 0;
                btn.FlatAppearance.MouseOverBackColor  = hover;
                btn.FlatAppearance.MouseDownBackColor  = AccentHover;
            }
            catch { }
        }

        private static void StyleDataGridView(DataGridView dgv)
        {
            dgv.BackgroundColor = Surface;
            dgv.GridColor = Border;
            dgv.BorderStyle = BorderStyle.None;
            dgv.CellBorderStyle = DataGridViewCellBorderStyle.SingleHorizontal;
            dgv.EnableHeadersVisualStyles = false;
            dgv.Font = DefaultFont;
            dgv.RowHeadersVisible = false;
            dgv.SelectionMode = DataGridViewSelectionMode.FullRowSelect;

            // Column headers
            dgv.ColumnHeadersDefaultCellStyle.BackColor = SurfaceAlt;
            dgv.ColumnHeadersDefaultCellStyle.ForeColor = Text;
            dgv.ColumnHeadersDefaultCellStyle.Font = BoldFont;
            dgv.ColumnHeadersDefaultCellStyle.SelectionBackColor = SurfaceAlt;
            dgv.ColumnHeadersDefaultCellStyle.SelectionForeColor = Text;
            dgv.ColumnHeadersDefaultCellStyle.Padding = new Padding(6, 4, 6, 4);
            dgv.ColumnHeadersBorderStyle = DataGridViewHeaderBorderStyle.None;

            // Row headers
            dgv.RowHeadersDefaultCellStyle.BackColor = Surface;
            dgv.RowHeadersDefaultCellStyle.ForeColor = Muted;

            // Normal rows
            dgv.DefaultCellStyle.BackColor = Background;
            dgv.DefaultCellStyle.ForeColor = Text;
            dgv.DefaultCellStyle.SelectionBackColor = Accent;
            dgv.DefaultCellStyle.SelectionForeColor = Color.White;
            dgv.DefaultCellStyle.Padding = new Padding(6, 4, 6, 4);

            // Alternating rows — slightly lighter so data is scannable
            dgv.AlternatingRowsDefaultCellStyle.BackColor = Surface;
            dgv.AlternatingRowsDefaultCellStyle.ForeColor = Text;
            dgv.AlternatingRowsDefaultCellStyle.SelectionBackColor = Accent;
            dgv.AlternatingRowsDefaultCellStyle.SelectionForeColor = Color.White;
        }
    }
}
