using System.Text.Json.Serialization;

namespace LiquidCalendarAI.Models
{
    public class TimetableEntry
    {
        [JsonPropertyName("subject")]
        public string Subject { get; set; } = string.Empty; // Tên môn học / sự kiện

        [JsonPropertyName("day_of_week")]
        public int DayOfWeek { get; set; } // 2=Thứ 2, 3=Thứ 3, ..., 7=Thứ 7, 1=Chủ Nhật (chuẩn Java.Util.Calendar)

        [JsonPropertyName("start_hour")]
        public int StartHour { get; set; } // Giờ bắt đầu tiết học (0-23)

        [JsonPropertyName("start_minute")]
        public int StartMinute { get; set; } // Phút bắt đầu tiết học (0-59)

        [JsonPropertyName("offset_minutes")]
        public int OffsetMinutes { get; set; } // Số phút báo trước (30, 60, 90, 120)
    }
}
