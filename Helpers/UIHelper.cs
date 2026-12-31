using System.Drawing;
using System.Windows.Forms;

namespace PowerBiEmailManager.Helpers
{
    /// <summary>
    /// UI Helper for Office 365 Design System Palette & Modern Button Styling.
    /// </summary>
    public static class UIHelper
    {
        public static readonly Color PrimaryBlue = Color.FromArgb(15, 108, 189);
        public static readonly Color PrimaryHover = Color.FromArgb(17, 94, 163);
        public static readonly Color AmberWarning = Color.FromArgb(217, 119, 6);
        public static readonly Color AmberHover = Color.FromArgb(180, 83, 9);
        public static readonly Color DangerRed = Color.FromArgb(196, 43, 28);
        public static readonly Color DangerHover = Color.FromArgb(168, 32, 19);

        public static void StylePrimaryButton(Button btn)
        {
            btn.BackColor = PrimaryBlue;
            btn.ForeColor = Color.White;
            btn.FlatStyle = FlatStyle.Flat;
            btn.FlatAppearance.BorderSize = 0;
            btn.Cursor = Cursors.Hand;
            btn.Font = new Font("Segoe UI", 9.5F, FontStyle.Bold);
        }

        public static void StyleSecondaryButton(Button btn)
        {
            btn.BackColor = Color.FromArgb(243, 244, 246);
            btn.ForeColor = Color.FromArgb(31, 41, 55);
            btn.FlatStyle = FlatStyle.Flat;
            btn.FlatAppearance.BorderColor = Color.FromArgb(209, 213, 219);
            btn.FlatAppearance.BorderSize = 1;
            btn.Cursor = Cursors.Hand;
            btn.Font = new Font("Segoe UI", 9.5F, FontStyle.Bold);
        }

        public static void StyleAmberButton(Button btn)
        {
            btn.BackColor = AmberWarning;
            btn.ForeColor = Color.White;
            btn.FlatStyle = FlatStyle.Flat;
            btn.FlatAppearance.BorderSize = 0;
            btn.Cursor = Cursors.Hand;
            btn.Font = new Font("Segoe UI", 9.5F, FontStyle.Bold);
        }

        public static void StyleDangerButton(Button btn)
        {
            btn.BackColor = DangerRed;
            btn.ForeColor = Color.White;
            btn.FlatStyle = FlatStyle.Flat;
            btn.FlatAppearance.BorderSize = 0;
            btn.Cursor = Cursors.Hand;
            btn.Font = new Font("Segoe UI", 9.5F, FontStyle.Bold);
        }
    }
}
