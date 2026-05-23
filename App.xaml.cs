using System.Windows;
using System.Windows.Media;

namespace UEPluginBuildTool;

public partial class App : Application
{
    public bool IsDarkTheme { get; private set; } = true;

    protected override void OnStartup(StartupEventArgs e)
    {
        base.OnStartup(e);
        ApplyTheme(IsDarkTheme);
    }

    public void SwitchTheme()
    {
        IsDarkTheme = !IsDarkTheme;
        ApplyTheme(IsDarkTheme);
    }

    private void ApplyTheme(bool dark)
    {
        var t = dark ? DarkTheme() : LightTheme();

        void SetBrush(object key, Color color) =>
            Resources[key] = new SolidColorBrush(color);

        // Window / panel backgrounds
        SetBrush("BrushBgPrimary", t.BgPrimary);
        SetBrush("BrushBgSecondary", t.BgSecondary);
        SetBrush("BrushBgTertiary", t.BgTertiary);
        SetBrush("BrushBgInput", t.BgInput);
        SetBrush("BrushBgHover", t.BgHover);
        SetBrush("BrushBgSelection", t.BgSelection);
        SetBrush("BrushBgLog", t.BgLog);

        // Text colors
        SetBrush("BrushTextPrimary", t.TextPrimary);
        SetBrush("BrushTextSecondary", t.TextSecondary);
        SetBrush("BrushTextMuted", t.TextMuted);
        SetBrush("BrushTextInput", t.TextInput);

        // Borders
        SetBrush("BrushBorder", t.Border);

        // Accent colors
        SetBrush("BrushAccentBlue", t.AccentBlue);
        SetBrush("BrushAccentGreen", t.AccentGreen);
        SetBrush("BrushAccentRed", t.AccentRed);
        SetBrush("BrushAccentOrange", t.AccentOrange);
        SetBrush("BrushAccentYellow", t.AccentYellow);

        // System color overrides (fixes ComboBox dropdown, popup backgrounds)
        SetBrush(SystemColors.WindowBrushKey, t.BgInput);
        SetBrush(SystemColors.WindowTextBrushKey, t.TextInput);
        SetBrush(SystemColors.ControlBrushKey, t.BgPrimary);
        SetBrush(SystemColors.ControlTextBrushKey, t.TextPrimary);
        SetBrush(SystemColors.HighlightBrushKey, t.BgSelection);
        SetBrush(SystemColors.HighlightTextBrushKey, Colors.White);
    }

    private static Color R(byte r, byte g, byte b) => Color.FromRgb(r, g, b);

    private static ThemeColors DarkTheme() => new(
        BgPrimary: R(0x1E, 0x1E, 0x1E),
        BgSecondary: R(0x25, 0x25, 0x26),
        BgTertiary: R(0x2D, 0x2D, 0x2D),
        BgInput: R(0x3C, 0x3C, 0x3C),
        BgHover: R(0x26, 0x4F, 0x78),
        BgSelection: R(0x00, 0x7A, 0xCC),
        BgLog: R(0x1E, 0x1E, 0x1E),
        TextPrimary: R(0xCC, 0xCC, 0xCC),
        TextSecondary: R(0x99, 0x99, 0x99),
        TextMuted: R(0x5A, 0x5A, 0x5A),
        TextInput: R(0xCC, 0xCC, 0xCC),
        Border: R(0x3C, 0x3C, 0x3C),
        AccentBlue: R(0x00, 0x7A, 0xCC),
        AccentGreen: R(0x4E, 0xC9, 0xB0),
        AccentRed: R(0xF4, 0x47, 0x47),
        AccentOrange: R(0xCE, 0x91, 0x78),
        AccentYellow: R(0xDC, 0xDC, 0xAA)
    );

    private static ThemeColors LightTheme() => new(
        BgPrimary: R(0xFF, 0xFF, 0xFF),
        BgSecondary: R(0xF3, 0xF3, 0xF3),
        BgTertiary: R(0xEC, 0xEC, 0xEC),
        BgInput: R(0xFF, 0xFF, 0xFF),
        BgHover: R(0xD4, 0xE2, 0xF0),
        BgSelection: R(0x00, 0x7A, 0xCC),
        BgLog: R(0xFA, 0xFA, 0xFA),
        TextPrimary: R(0x33, 0x33, 0x33),
        TextSecondary: R(0x71, 0x71, 0x71),
        TextMuted: R(0x99, 0x99, 0x99),
        TextInput: R(0x33, 0x33, 0x33),
        Border: R(0xE0, 0xE0, 0xE0),
        AccentBlue: R(0x00, 0x7A, 0xCC),
        AccentGreen: R(0x09, 0x86, 0x58),
        AccentRed: R(0xD7, 0x3A, 0x49),
        AccentOrange: R(0xA5, 0x53, 0x53),
        AccentYellow: R(0x89, 0x55, 0x03)
    );

    private record ThemeColors(
        Color BgPrimary, Color BgSecondary, Color BgTertiary,
        Color BgInput, Color BgHover, Color BgSelection, Color BgLog,
        Color TextPrimary, Color TextSecondary, Color TextMuted, Color TextInput,
        Color Border,
        Color AccentBlue, Color AccentGreen, Color AccentRed, Color AccentOrange, Color AccentYellow);
}
