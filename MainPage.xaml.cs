using LiquidCalendarAI.Services;
#if ANDROID
using LiquidCalendarAI.Platforms.Android;
#endif

namespace LiquidCalendarAI
{
    public partial class MainPage : ContentPage
    {
        public MainPage()
        {
            InitializeComponent();
            // Tự động nạp lại API Key đã lưu từ lần mở trước
            ApiKeyEntry.Text = Preferences.Get("GeminiApiKey", string.Empty);
        }

        private int GetSelectedOffsetMinutes()
        {
            return OffsetPicker.SelectedIndex switch
            {
                0 => 30,
                1 => 60,
                2 => 90,
                3 => 120,
                _ => 60
            };
        }

        private async void OnSyncClicked(object sender, EventArgs e)
        {
            var apiKey = ApiKeyEntry.Text?.Trim();
            var rawText = ScheduleEditor.Text?.Trim();

            if (string.IsNullOrEmpty(apiKey) || string.IsNullOrEmpty(rawText))
            {
                StatusLabel.Text = "Vui lòng nhập Gemini API Key và thời khóa biểu!";
                return;
            }

            // Lưu API Key vào bộ nhớ cục bộ để lần sau không cần nhập lại
            Preferences.Set("GeminiApiKey", apiKey);

            try
            {
                SyncButton.IsEnabled = false;
                StatusLabel.Text = "Gemini AI đang bóc tách thời khóa biểu...";

                var service = new GeminiTimetableService(apiKey);
                var entries = await service.ParseTimetableAsync(rawText, GetSelectedOffsetMinutes());

                if (entries.Count == 0)
                {
                    StatusLabel.Text = "Không tìm thấy lịch học hợp lệ trong văn bản.";
                    return;
                }

                StatusLabel.Text = $"Đã nhận diện {entries.Count} buổi học. Đang đồng bộ sang Samsung Clock...";

#if ANDROID
                await SamsungClockSyncService.SyncAllAlarmsAsync(entries);
#endif
                StatusLabel.Text = $"Hoàn tất! Đã cài {entries.Count} báo thức lặp lại trên điện thoại.";
            }
            catch (Exception ex)
            {
                StatusLabel.Text = $"Lỗi xử lý: {ex.Message}";
            }
            finally
            {
                SyncButton.IsEnabled = true;
            }
        }
    }
}
