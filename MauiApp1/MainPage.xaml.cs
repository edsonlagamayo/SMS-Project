using MauiApp1.Models;
using MauiApp1.Services;
using System.Collections.ObjectModel;
using SmsMessage = MauiApp1.Models.SmsMessage;

namespace MauiApp1
{
    public partial class MainPage : ContentPage
    {
        private readonly SmsService _smsService;
        private ObservableCollection<SmsGroupCollection> _smsGroups;
        private int _currentPage = 0;
        private const int PAGE_SIZE = 100;

        public MainPage(SmsService smsService)
        {
            InitializeComponent();
            _smsService = smsService;
            _smsGroups = new ObservableCollection<SmsGroupCollection>();
        }

        protected override async void OnAppearing()
        {
            base.OnAppearing();
            await LoadSmsAsync();
        }

        private async Task LoadSmsAsync()
        {
            try
            {
                // Check and request SMS permission
                var permissionStatus = await _smsService.CheckAndRequestSmsPermissionAsync();

                if (permissionStatus != PermissionStatus.Granted)
                {
                    // Show "No Access" message and hide SMS list
                    NoAccessLabel.IsVisible = true;
                    RefreshView.IsVisible = false;
                    return;
                }

                // Hide "No Access" message and show SMS list
                NoAccessLabel.IsVisible = false;
                RefreshView.IsVisible = true;

                // Read SMS messages with pagination
                var messages = await _smsService.ReadSmsAsync(PAGE_SIZE, _currentPage);

                if (messages == null || messages.Count == 0)
                {
                    await DisplayAlert("Info", "No SMS messages found", "OK");
                    return;
                }

                // Group messages by phone number
                var groupedMessages = _smsService.GetSmsGroupedByNumber(messages);

                // Clear and populate the collection
                _smsGroups.Clear();
                foreach (var group in groupedMessages)
                {
                    _smsGroups.Add(new SmsGroupCollection(group));
                }

                // Bind to CollectionView
                SmsCollectionView.ItemsSource = _smsGroups;
            }
            catch (Exception ex)
            {
                await DisplayAlert("Error", $"Failed to load SMS: {ex.Message}", "OK");
            }
        }

        private async void OnRefreshing(object sender, EventArgs e)
        {
            try
            {
                // Reset to first page
                _currentPage = 0;

                // Reload SMS
                await LoadSmsAsync();
            }
            catch (Exception ex)
            {
                await DisplayAlert("Error", $"Failed to refresh: {ex.Message}", "OK");
            }
            finally
            {
                // Stop the refreshing animation
                RefreshView.IsRefreshing = false;
            }
        }
    }

    // Wrapper class for grouped CollectionView binding
    public class SmsGroupCollection : ObservableCollection<SmsMessage>
    {
        public string PhoneNumber { get; set; } = string.Empty;
        public int TotalMessages { get; set; }
        public int UnreadCount { get; set; }

        public SmsGroupCollection(SmsGroup group)
        {
            PhoneNumber = group.PhoneNumber;
            TotalMessages = group.TotalMessages;
            UnreadCount = group.UnreadCount;

            foreach (var message in group.Messages)
            {
                Add(message);
            }
        }
    }
}