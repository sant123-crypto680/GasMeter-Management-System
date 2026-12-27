namespace gas_meter_frontend.Services
{
    public enum ToastLevel
    {
        Success,
        Info,
        Warning,
        Error
    }

    public sealed class ToastMessage
    {
        public string Title { get; init; } = string.Empty;
        public string Message { get; init; } = string.Empty;
        public ToastLevel Level { get; init; } = ToastLevel.Info;
        public int DurationMs { get; init; } = 3500;
    }

    /// <summary>
    /// Scoped notification service for displaying filter and action popups across Blazor pages.
    /// </summary>
    public class ToastService
    {
        public event Action<ToastMessage>? OnShow;
        public event Action? OnHide;

        public void ShowSuccess(string message, string title = "Filter Applied", int durationMs = 3500)
        {
            Show(title, message, ToastLevel.Success, durationMs);
        }

        public void ShowInfo(string message, string title = "Filter Updated", int durationMs = 3000)
        {
            Show(title, message, ToastLevel.Info, durationMs);
        }

        public void ShowWarning(string message, string title = "No Matching Records", int durationMs = 4000)
        {
            Show(title, message, ToastLevel.Warning, durationMs);
        }

        public void ShowError(string message, string title = "Filter Error", int durationMs = 4500)
        {
            Show(title, message, ToastLevel.Error, durationMs);
        }

        public void Hide()
        {
            OnHide?.Invoke();
        }

        private void Show(string title, string message, ToastLevel level, int durationMs)
        {
            OnShow?.Invoke(new ToastMessage
            {
                Title = title,
                Message = message,
                Level = level,
                DurationMs = durationMs
            });
        }
    }
}
