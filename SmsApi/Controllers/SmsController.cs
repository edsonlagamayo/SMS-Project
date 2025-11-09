using Microsoft.AspNetCore.Mvc;
using SmsApi.Models;

namespace SmsApi.Controllers
{
    [ApiController]
    [Route("api/[controller]")]
    public class SmsController : ControllerBase
    {
        private static readonly List<SmsMessage> _smsMessages = new();

        [HttpPost("send")]
        public ActionResult<SmsResponse> SendSms([FromBody] SendSmsRequest request)
        {
            if (string.IsNullOrWhiteSpace(request.PhoneNumber) || string.IsNullOrWhiteSpace(request.Message))
            {
                return BadRequest(new SmsResponse { Success = false, Message = "Phone number and message are required" });
            }

            var sms = new SmsMessage
            {
                PhoneNumber = request.PhoneNumber,
                Message = request.Message,
                Status = "Sent"
            };

            _smsMessages.Add(sms);

            return Ok(new SmsResponse
            {
                Success = true,
                Message = "SMS queued successfully",
                MessageId = sms.Id
            });
        }

        [HttpGet("messages")]
        public ActionResult<List<SmsMessage>> GetMessages([FromQuery] string? phoneNumber = null)
        {
            if (string.IsNullOrWhiteSpace(phoneNumber))
            {
                return Ok(_smsMessages.OrderByDescending(m => m.SentAt).ToList());
            }

            return Ok(_smsMessages.Where(m => m.PhoneNumber == phoneNumber)
                                   .OrderByDescending(m => m.SentAt)
                                   .ToList());
        }

        [HttpGet("messages/{id}")]
        public ActionResult<SmsMessage> GetMessage(string id)
        {
            var message = _smsMessages.FirstOrDefault(m => m.Id == id);
            if (message == null)
            {
                return NotFound(new { Message = "SMS not found" });
            }
            return Ok(message);
        }

        [HttpDelete("messages/{id}")]
        public ActionResult DeleteMessage(string id)
        {
            var message = _smsMessages.FirstOrDefault(m => m.Id == id);
            if (message == null)
            {
                return NotFound(new { Message = "SMS not found" });
            }

            _smsMessages.Remove(message);
            return Ok(new { Message = "SMS deleted successfully" });
        }

        [HttpGet("stats")]
        public ActionResult GetStats()
        {
            return Ok(new
            {
                TotalMessages = _smsMessages.Count,
                SentToday = _smsMessages.Count(m => m.SentAt.Date == DateTime.UtcNow.Date),
                UniqueRecipients = _smsMessages.Select(m => m.PhoneNumber).Distinct().Count()
            });
        }
    }
}
