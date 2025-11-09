using MauiApp1.Services;

namespace MauiApp1
{
    public partial class SendSmsPage : ContentPage
    {
        private readonly SmsService _smsService;

        public SendSmsPage(SmsService smsService)
        {
            InitializeComponent();
            _smsService = smsService;
            MessageEditor.TextChanged += OnMessageTextChanged;
        }

        private void OnMessageTextChanged(object? sender, TextChangedEventArgs e)
        {
            int charCount = e.NewTextValue?.Length ?? 0;
            CharCountLabel.Text = $"{charCount}/160 characters";
            CharCountLabel.TextColor = charCount > 160 ? Colors.Red : Colors.Gray;
        }

        private async void OnSelectContactClicked(object? sender, EventArgs e)
        {
            try
            {
                var status = await Permissions.CheckStatusAsync<Permissions.ContactsRead>();
                if (status != PermissionStatus.Granted)
                {
                    status = await Permissions.RequestAsync<Permissions.ContactsRead>();
                }

                if (status != PermissionStatus.Granted)
                {
                    await DisplayAlert("Permission Denied", "Contacts permission is required to select a contact", "OK");
                    return;
                }

                var contact = await Microsoft.Maui.ApplicationModel.Communication.Contacts.Default.PickContactAsync();
                if (contact != null && contact.Phones?.Count > 0)
                {
                    PhoneNumberEntry.Text = contact.Phones.First().PhoneNumber;
                }
            }
            catch (Exception ex)
            {
                await DisplayAlert("Error", $"Failed to select contact: {ex.Message}", "OK");
            }
        }

        private async void OnSendSmsClicked(object? sender, EventArgs e)
        {
            if (string.IsNullOrWhiteSpace(PhoneNumberEntry.Text))
            {
                await DisplayAlert("Error", "Please enter a phone number", "OK");
                return;
            }

            if (string.IsNullOrWhiteSpace(MessageEditor.Text))
            {
                await DisplayAlert("Error", "Please enter a message", "OK");
                return;
            }

            try
            {
                var status = await Permissions.CheckStatusAsync<Permissions.Sms>();
                if (status != PermissionStatus.Granted)
                {
                    status = await Permissions.RequestAsync<Permissions.Sms>();
                }

                if (status != PermissionStatus.Granted)
                {
                    await DisplayAlert("Permission Denied", "SMS permission is required to send messages", "OK");
                    return;
                }

                SendButton.IsEnabled = false;
                SendButton.Text = "Sending...";

                bool success = await _smsService.SendSmsAsync(PhoneNumberEntry.Text, MessageEditor.Text);
                
                if (success)
                {
                    await DisplayAlert("Success", "SMS sent successfully!", "OK");
                    MessageEditor.Text = string.Empty;
                    PhoneNumberEntry.Text = string.Empty;
                }
                else
                {
                    await DisplayAlert("Error", "Failed to send SMS", "OK");
                }
            }
            catch (Exception ex)
            {
                await DisplayAlert("Error", $"Failed to send SMS: {ex.Message}", "OK");
            }
            finally
            {
                SendButton.IsEnabled = true;
                SendButton.Text = "Send SMS";
            }
        }
    }
}