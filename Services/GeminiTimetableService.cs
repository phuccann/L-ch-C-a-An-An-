using System.Text;
using System.Text.Json;
using LiquidCalendarAI.Models;

namespace LiquidCalendarAI.Services
{
    public class GeminiTimetableService
    {
        private readonly HttpClient _httpClient = new();
        private readonly string _apiKey;

        public GeminiTimetableService(string apiKey)
        {
            _apiKey = apiKey; // Nhận API Key từ người dùng
        }

        public async Task<List<TimetableEntry>> ParseTimetableAsync(string rawScheduleText, int defaultOffsetMinutes)
        {
            var url = $"https://generativelanguage.googleapis.com/v1beta/models/gemini-2.5-flash:generateContent?key={_apiKey}";

            // Prompt hướng dẫn AI quy đổi thứ sang chuẩn Calendar (CN=1, T2=2..T7=7) và lấy số phút báo trước
            var systemPrompt = $@"
Phân tích thời khóa biểu sau thành danh sách JSON.
Quy tắc:
- day_of_week: Chủ nhật = 1, Thứ 2 = 2, Thứ 3 = 3, Thứ 4 = 4, Thứ 5 = 5, Thứ 6 = 6, Thứ 7 = 7.
- offset_minutes: Nếu văn bản có yêu cầu báo trước bao lâu (vd 30p, 1h, 1h30, 2h) thì quy ra phút; nếu không ghi rõ thì dùng giá trị mặc định là {defaultOffsetMinutes}.
Dữ liệu thời khóa biểu:
{rawScheduleText}";

            var payload = new
            {
                contents = new[] { new { parts = new[] { new { text = systemPrompt } } } },
                generationConfig = new
                {
                    responseMimeType = "application/json",
                    responseSchema = new
                    {
                        type = "ARRAY", // Trả về danh sách nhiều môn học cùng lúc
                        items = new
                        {
                            type = "OBJECT",
                            properties = new
                            {
                                subject = new { type = "STRING" },
                                day_of_week = new { type = "INTEGER" },
                                start_hour = new { type = "INTEGER" },
                                start_minute = new { type = "INTEGER" },
                                offset_minutes = new { type = "INTEGER" }
                            },
                            required = new[] { "subject", "day_of_week", "start_hour", "start_minute", "offset_minutes" }
                        }
                    }
                }
            };

            var content = new StringContent(JsonSerializer.Serialize(payload), Encoding.UTF8, "application/json");
            var response = await _httpClient.PostAsync(url, content);
            response.EnsureSuccessStatusCode();

            var rawJson = await response.Content.ReadAsStringAsync();
            using var doc = JsonDocument.Parse(rawJson);

            var resultText = doc.RootElement
                .GetProperty("candidates")[0]
                .GetProperty("content")
                .GetProperty("parts")[0]
                .GetProperty("text").GetString();

            return string.IsNullOrEmpty(resultText)
                ? new List<TimetableEntry>()
                : JsonSerializer.Deserialize<List<TimetableEntry>>(resultText) ?? new List<TimetableEntry>();
        }
    }
}
