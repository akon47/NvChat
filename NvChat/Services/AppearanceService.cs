using System.ComponentModel;
using Hwans.Wpf.Theming;

namespace NvChat.Services;

/// <summary>
/// 화면의 모양: 테마 · 유리 배경 · 본문 확대 배율. 색을 갈아 끼우는 일은 공용 라이브러리의 <see cref="ThemeManager"/> 가 하고,
/// 여기서는 설정에 저장하는 글자 값과 이어 준다.
/// </summary>
public sealed class AppearanceService : INotifyPropertyChanged
{
    public const double MinScale = 0.8;
    public const double MaxScale = 1.6;

    public static readonly string[] Themes = Enum.GetNames<AppTheme>();
    public static readonly string[] Glasses = Enum.GetNames<WindowGlass>();

    private double _scale = 1.0;

    public static AppearanceService Instance { get; } = new();

    private AppearanceService() => ThemeManager.UsePalette("pack://application:,,,/NvChat;component/Themes/");

    public event PropertyChangedEventHandler? PropertyChanged;

    /// <summary>본문 확대 배율. 창(WindowView)이 본문에 건다.</summary>
    public double Scale
    {
        get => _scale;
        set
        {
            double clamped = Math.Round(Math.Clamp(double.IsFinite(value) ? value : 1.0, MinScale, MaxScale), 2);
            if (Math.Abs(clamped - _scale) < 0.001) return;
            _scale = clamped;
            PropertyChanged?.Invoke(this, new PropertyChangedEventArgs(nameof(Scale)));
        }
    }

    /// <summary>설정값(<see cref="Themes"/> · <see cref="Glasses"/> 의 이름)을 적용한다. 모르는 값은 기본값으로 본다.</summary>
    public void Apply(string? theme, string? glass)
    {
        ThemeManager.Glass = Enum.TryParse(glass, out WindowGlass wanted) ? wanted : WindowGlass.None;
        ThemeManager.Apply(Enum.TryParse(theme, out AppTheme preference) ? preference : AppTheme.System);
    }
}
