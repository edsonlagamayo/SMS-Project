using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace MauiApp1.Models
{
    public class SmsGroup
    {
        public string PhoneNumber { get; set; } = string.Empty;
        public List<SmsMessage> Messages { get; set; } = new List<SmsMessage>();
        public SmsMessage? LatestMessage => Messages.OrderByDescending(m => m.Date).FirstOrDefault();
        public int UnreadCount => Messages.Count(m => !m.IsRead && m.Type == 1);
        public int TotalMessages => Messages.Count;
    }
}
