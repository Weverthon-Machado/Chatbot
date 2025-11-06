using System;

namespace ML_2025.Models
{
    public class ChatLogRecord
    {
        public string Id { get; set; } = string.Empty;
        public DateTime TimestampUtc { get; set; }
        public string UserMessage { get; set; } = string.Empty;
        public string BotMessage { get; set; } = string.Empty;
        public bool Prediction { get; set; }
        public float Probability { get; set; }
        public bool? Useful { get; set; } = null;
    }
}
