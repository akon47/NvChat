using System.ComponentModel;
using System.Windows;
using System.Windows.Data;
using Hwans.Wpf.Controls;
using NvChat.Localization;
using NvChat.Services;
using NvChat.ViewModels;

namespace NvChat.Views;

/// <summary>
/// 이 앱 창의 기반 클래스. 제목 표시줄 · 창 버튼 · 유리 배경은 공용 <see cref="ThemedWindow"/> 가 맡고,
/// 여기서는 뷰모델의 닫기 요청 프로토콜과 본문 확대 배율, 창 버튼의 이름(화면 낭독기용)을 잇는다.
/// </summary>
public class WindowView : ThemedWindow
{
    private bool _closeConfirmed;
    private WindowViewModel? _boundViewModel;

    public WindowView()
    {
        SetBinding(ContentScaleProperty, new Binding(nameof(AppearanceService.Scale)) { Source = AppearanceService.Instance });
        UpdateCaptionNames();
        LocalizationManager.Instance.LanguageChanged += UpdateCaptionNames;
        DataContextChanged += OnDataContextChanged;
    }

    /// <summary>
    /// 뷰모델의 닫기 요청 프로토콜(RequestClose/CloseRequested)을 사용할지 여부.
    /// 여러 창이 하나의 WindowViewModel 을 공유하는 경우(메인/빠른채팅) 서로를 닫아버리므로, 자체 닫기 정책을 가진 창은 false 로 재정의한다.
    /// </summary>
    protected virtual bool UsesViewModelCloseProtocol => true;

    protected override void OnClosing(CancelEventArgs e)
    {
        base.OnClosing(e);

        // 뷰모델과 결합되어 있고 아직 닫기가 확정되지 않았다면, 실제 닫기를 취소하고 뷰모델의 닫기 요청 프로토콜을 태운다.
        if (UsesViewModelCloseProtocol && _boundViewModel is not null && !_closeConfirmed && !e.Cancel)
        {
            e.Cancel = true;
            Dispatcher.BeginInvoke(() => _boundViewModel.RequestClose());
        }
    }

    protected override void OnClosed(EventArgs e)
    {
        LocalizationManager.Instance.LanguageChanged -= UpdateCaptionNames;
        base.OnClosed(e);
    }

    private void OnDataContextChanged(object sender, DependencyPropertyChangedEventArgs e)
    {
        if (_boundViewModel is not null) _boundViewModel.CloseRequested -= OnViewModelCloseRequested;
        _boundViewModel = e.NewValue as WindowViewModel;
        // 프로토콜을 쓰지 않는 창은 공유 뷰모델의 CloseRequested 에 반응하지 않는다.
        if (_boundViewModel is not null && UsesViewModelCloseProtocol) _boundViewModel.CloseRequested += OnViewModelCloseRequested;
    }

    private void OnViewModelCloseRequested(object? sender, EventArgs e)
    {
        _closeConfirmed = true;
        Close();
    }

    private void UpdateCaptionNames()
    {
        foreach (string name in (string[])["Minimize", "Maximize", "Restore", "Close"]) Resources[$"Win_{name}Text"] = LocalizationManager.Instance[$"Win{name}"];
    }
}
