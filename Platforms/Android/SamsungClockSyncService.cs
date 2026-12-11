#if ANDROID
using Android.Content;
using Android.Provider;
using Java.Util;
using LiquidCalendarAI.Models;

namespace LiquidCalendarAI.Platforms.Android
{
    public static class SamsungClockSyncService
    {
        public static async Task SyncAllAlarmsAsync(List<TimetableEntry> entries)
        {
            foreach (var entry in entries)
            {
                // 1. Tính toán giờ báo thức sau khi trừ lùi thời gian đệm (30p, 1h, 1h30, 2h)
                var totalStartMinutes = entry.StartHour * 60 + entry.StartMinute;
                var alarmTotalMinutes = totalStartMinutes - entry.OffsetMinutes;
                var targetDay = entry.DayOfWeek;

                // Nếu trừ lùi bị âm (VD: học 0h30 sáng, báo trước 1h -> lùi về 23h30 ngày hôm trước)
                if (alarmTotalMinutes < 0)
                {
                    alarmTotalMinutes += 24 * 60;
                    targetDay = targetDay == 1 ? 7 : targetDay - 1;
                }

                int alarmHour = alarmTotalMinutes / 60;
                int alarmMinute = alarmTotalMinutes % 60;

                // 2. Tạo danh sách ngày lặp lại trong tuần theo thời khóa biểu
                var daysList = new ArrayList();
                daysList.Add(Java.Lang.Integer.ValueOf(targetDay));

                // 3. Khởi tạo Intent đẩy vào Samsung Clock
                var intent = new Intent(AlarmClock.ActionSetAlarm);
                intent.PutExtra(AlarmClock.ExtraMessage, $"[{entry.OffsetMinutes}p trước] {entry.Subject}");
                intent.PutExtra(AlarmClock.ExtraHour, alarmHour);
                intent.PutExtra(AlarmClock.ExtraMinutes, alarmMinute);
                intent.PutExtra(AlarmClock.ExtraDays, daysList); // Lặp lại hàng tuần đúng thứ học
                intent.PutExtra(AlarmClock.ExtraSkipUi, true);    // Tự động lưu ngầm không mở popup
                intent.AddFlags(ActivityFlags.NewTask);

                Platform.CurrentActivity?.StartActivity(intent);

                // Nghỉ 700ms giữa mỗi Intent để Samsung Clock kịp ghi nhận đủ tất cả báo thức
                await Task.Delay(700);
            }
        }
    }
}
#endif
