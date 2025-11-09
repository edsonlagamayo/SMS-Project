using MauiApp1.Models;
using SmsMessage = MauiApp1.Models.SmsMessage;

namespace MauiApp1.Services
{
    public class SmsService
    {
        public async Task<PermissionStatus> CheckAndRequestSmsPermissionAsync()
        {
            try
            {
                PermissionStatus status = await Permissions.CheckStatusAsync<Permissions.Sms>();

                if (status == PermissionStatus.Granted)
                    return status;

                if (status == PermissionStatus.Denied && DeviceInfo.Platform == DevicePlatform.iOS)
                {
                    return status;
                }

                if (Permissions.ShouldShowRationale<Permissions.Sms>())
                {
                    // Additional rationale can be shown here if needed
                }

                status = await Permissions.RequestAsync<Permissions.Sms>();
                return status;
            }
            catch (Exception)
            {
                return PermissionStatus.Unknown;
            }
        }

        public async Task<List<SmsMessage>> ReadSmsAsync(int pageSize = 100, int pageNumber = 0)
        {
            var messages = new List<SmsMessage>();

            try
            {
#if ANDROID
                await Task.Run(() =>
                {
                    string INBOX = "content://sms";
                    string[] reqCols = new string[] { "_id", "thread_id", "address", "body", "date", "type", "read" };
                    
                    Android.Net.Uri uri = Android.Net.Uri.Parse(INBOX);
                    
                    // Calculate offset for pagination
                    int offset = pageNumber * pageSize;
                    string sortOrder = "date DESC LIMIT " + pageSize + " OFFSET " + offset;
                    
                    var cursor = Microsoft.Maui.ApplicationModel.Platform.CurrentActivity?.ContentResolver?.Query(
                        uri, reqCols, null, null, sortOrder);

                    if (cursor != null && cursor.MoveToFirst())
                    {
                        do
                        {
                            var message = new SmsMessage
                            {
                                Id = cursor.GetString(cursor.GetColumnIndex(reqCols[0])) ?? string.Empty,
                                ThreadId = cursor.GetString(cursor.GetColumnIndex(reqCols[1])) ?? string.Empty,
                                Address = cursor.GetString(cursor.GetColumnIndex(reqCols[2])) ?? string.Empty,
                                Body = cursor.GetString(cursor.GetColumnIndex(reqCols[3])) ?? string.Empty,
                                Date = DateTimeOffset.FromUnixTimeMilliseconds(
                                    long.Parse(cursor.GetString(cursor.GetColumnIndex(reqCols[4])) ?? "0")).DateTime,
                                Type = int.Parse(cursor.GetString(cursor.GetColumnIndex(reqCols[5])) ?? "0"),
                                IsRead = cursor.GetString(cursor.GetColumnIndex(reqCols[6])) == "1"
                            };

                            messages.Add(message);

                        } while (cursor.MoveToNext());

                        cursor.Close();
                    }
                });
#endif
            }
            catch (Exception ex)
            {
                // Log error or handle exception
                System.Diagnostics.Debug.WriteLine($"Error reading SMS: {ex.Message}");
            }

            return messages;
        }

        public List<SmsGroup> GetSmsGroupedByNumber(List<SmsMessage> messages)
        {
            try
            {
                var grouped = messages
                    .GroupBy(m => m.Address)
                    .Select(g => new SmsGroup
                    {
                        PhoneNumber = g.Key,
                        Messages = g.OrderByDescending(m => m.Date).ToList()
                    })
                    .OrderByDescending(g => g.LatestMessage?.Date)
                    .ToList();

                return grouped;
            }
            catch (Exception ex)
            {
                System.Diagnostics.Debug.WriteLine($"Error grouping SMS: {ex.Message}");
                return new List<SmsGroup>();
            }
        }

        public async Task<bool> SendSmsAsync(string phoneNumber, string message)
        {
            try
            {
#if ANDROID
                await Task.Run(() =>
                {
#pragma warning disable CA1422
                    var smsManager = Android.Telephony.SmsManager.Default;
#pragma warning restore CA1422
                    smsManager?.SendTextMessage(phoneNumber, null, message, null, null);
                });
                return true;
#else
                var smsMessage = new Microsoft.Maui.ApplicationModel.Communication.SmsMessage
                {
                    Recipients = new List<string> { phoneNumber },
                    Body = message
                };
                await Sms.Default.ComposeAsync(smsMessage);
                return true;
#endif
            }
            catch (Exception ex)
            {
                System.Diagnostics.Debug.WriteLine($"Error sending SMS: {ex.Message}");
                return false;
            }
        }
    }
}