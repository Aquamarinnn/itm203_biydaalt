namespace WinFormsApp1
{
    internal static class AppTheme
    {
        private static bool HighContrast => SystemInformation.HighContrast;

        internal static Color Background => HighContrast ? SystemColors.Control : Color.FromArgb(243, 242, 250);
        internal static Color Surface => HighContrast ? SystemColors.Window : Color.White;
        internal static Color Text => HighContrast ? SystemColors.WindowText : Color.FromArgb(35, 29, 55);
        internal static Color Muted => HighContrast ? SystemColors.WindowText : Color.FromArgb(90, 82, 113);
        internal static Color Border => HighContrast ? SystemColors.WindowText : Color.FromArgb(222, 217, 236);
        internal static Color Accent => HighContrast ? SystemColors.Highlight : Color.FromArgb(83, 55, 169);
        internal static Color AccentText => HighContrast ? SystemColors.HighlightText : Color.White;
        internal static Color Tint => HighContrast ? SystemColors.Window : Color.FromArgb(237, 231, 251);
        internal static Color Danger => HighContrast ? SystemColors.WindowText : Color.FromArgb(160, 41, 69);

        internal static Button CreateButton(string text, bool primary = false, bool danger = false)
        {
            var button = new Button
            {
                Text = text,
                AutoSize = true,
                MinimumSize = new Size(76, 34),
                Padding = new Padding(10, 3, 10, 3),
                UseVisualStyleBackColor = HighContrast
            };
            if (HighContrast)
            {
                return button;
            }

            button.FlatStyle = FlatStyle.Flat;
            button.BackColor = primary ? Accent : Surface;
            button.ForeColor = primary ? AccentText : danger ? Danger : Text;
            button.FlatAppearance.BorderColor = primary ? Accent : Border;
            button.FlatAppearance.MouseOverBackColor = primary ? Color.FromArgb(69, 45, 150) : Tint;
            button.FlatAppearance.MouseDownBackColor = primary ? Color.FromArgb(59, 35, 131) : Background;
            return button;
        }
    }
}
