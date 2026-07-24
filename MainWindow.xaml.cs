using Google.Apis.Auth.OAuth2;
using Google.Apis.Services;
using Google.Apis.Util.Store;
using Google.Apis.YouTube.v3;
using Google.Apis.YouTube.v3.Data;
using System.IO;
using System.Text;
using System.Windows;
using System.Windows.Media;
using Velopack;
using Velopack.Logging;
using Velopack.Sources;
using MessageBox = System.Windows.MessageBox;

namespace ChatOverlay
{
    /// <summary>
    /// Interaction logic for MainWindow.xaml
    /// </summary>
    public partial class MainWindow : Window
    {
        private bool start = false;
        List<LiveChatMessage> data = [];
        private YouTubeService Service;
        private Video? live;
        public HashSet<string> chat = [];
        public string? PageToken;
        public string client_secretPath;
        private bool logging = false;
        private readonly UpdateManager _um;
        private UpdateInfo? _update;
        private readonly Chat chatOverlay;
        public MainWindow()
        {
            InitializeComponent();
            var source = new GithubSource(
                    repoUrl: "https://github.com/TineTheUnc/ChatOverlay",
                    accessToken: null,
                    false
                );
            _um = new UpdateManager(source);

            TextLog.Text = App.Log.ToString();
            App.Log.LogUpdated += LogUpdated;
            chatOverlay = new();
            chatOverlay.Show();
            UpdateStatus();
            Loaded += OnLoaded;
        }

        private async void OnLoaded(object sender, RoutedEventArgs e)
        {

            Working();
            try
            {
                // ConfigureAwait(true) so that UpdateStatus() is called on the UI thread
                _update = await _um.CheckForUpdatesAsync().ConfigureAwait(true);
            }
            catch (Exception ex)
            {
                App.Log.LogError(ex, "Error checking for updates");
            }
            UpdateStatus();
        }

        private void Window_Closing(object sender, System.ComponentModel.CancelEventArgs e)
        {
            App.Log.LogUpdated -= LogUpdated;
            Stop();
            System.Windows.Application.Current.Shutdown();
        }

        private void ToggleLog(object sender, RoutedEventArgs e)
        {
            if (ScrollLog.Visibility == Visibility.Visible)
            {
                logging = false;
                this.Dispatcher.InvokeAsync(() =>
                {
                    LogButton.Content = "Show Log";
                    ScrollLog.Visibility = Visibility.Collapsed;
                });
            }
            else
            {
                logging = true;
                this.Dispatcher.InvokeAsync(() =>
                {
                    if (TextLog.Text != string.Empty)
                    {
                        LogButton.Content = "Hide Log";
                        ScrollLog.Visibility = Visibility.Visible;
                        ScrollLog.ScrollToEnd();
                    }
                });
            }
        }


        private async void BtnUpdateClick(object sender, RoutedEventArgs e)
        {
            if (_update == null) return;
            Working();
            try
            {
                // ConfigureAwait(true) so that UpdateStatus() is called on the UI thread
                
                await _um.DownloadUpdatesAsync(_update, Progress).ConfigureAwait(true);
            }
            catch (Exception ex)
            {
                App.Log.LogError(ex, "Error downloading updates");
            }
            UpdateStatus();
            _um.ApplyUpdatesAndRestart(_update);
        }
        private void LogUpdated(object? sender, LogUpdatedEventArgs e)
        {
            if (logging)
            {
                this.Dispatcher.InvokeAsync(() =>
                {
                    TextLog.Visibility = Visibility.Visible;
                    ScrollLog.Visibility = Visibility.Visible;
                    TextLog.Text = e.Text;
                    ScrollLog.ScrollToEnd();
                });
            }
        }

        private void Progress(int percent)
        {
            // progress can be sent from other threads
            this.Dispatcher.InvokeAsync(() =>
            {
                TextStatus.Text = $"Downloading ({percent}%)...";
            });
        }

        private void Working()
        {
            App.Log.LogInformation("");
            BtnUpdate.IsEnabled = false;
            TextStatus.Text = "Working...";
        }

        private void UpdateStatus()
        {
            StringBuilder sb = new();
            sb.AppendLine($"Velopack version: {VelopackRuntimeInfo.VelopackNugetVersion}");
            sb.AppendLine($"This app version: {(_um.IsInstalled ? _um.CurrentVersion : "(n/a - not installed)")}");

            if (_update != null)
            {
                sb.AppendLine($"Update available: {_update.TargetFullRelease.Version}");
                BtnUpdate.IsEnabled = true;
            }
            else
            {
                BtnUpdate.IsEnabled = false;
            }

            TextStatus.Text = sb.ToString();
        }

        private void AuthorizationAPI(object sender, RoutedEventArgs e)
        {
            if (APIKey.Text != string.Empty)
            {
                Service = new YouTubeService(new BaseClientService.Initializer
                {
                    ApiKey = APIKey.Text,
                    ApplicationName = "YouTubeLiveChat"
                });
                MessageBox.Show("Authorization Complete");
            }
            else
            {
                MessageBox.Show("Need API Key");
            }
        }

        private void Start(object sender, RoutedEventArgs e)
        {
            if ((string)StartButton.Content == "Start")
            {
                if (InputBox.Text != string.Empty)
                {
                    StartAPI(InputBox.Text);
                }
                else
                {
                    MessageBox.Show("Need live id");
                }
            }
            else
            {
                Stop();
                StartButton.Content = "Start";
                StartButton.Background = new SolidColorBrush(Colors.ForestGreen);
            }
        }

        private async void StartAPI(string LiveId)
        {
            if (Service != null)
            {
                var Live = Service.Videos.List("liveStreamingDetails");
                Live.Id = LiveId;
                var Liveresponse = await Live.ExecuteAsync();
                live = Liveresponse.Items.FirstOrDefault();
                if (live == null)
                {
                    MessageBox.Show("Can not find live stream with LiveId : " + LiveId + "\nYou can get only live stream from your account.\n" + "You can reauthorize if you not connect your account.");
                }
                else
                {
                    start = true;
                    StartButton.Content = "Stop";
                    StartButton.Background = new SolidColorBrush(Colors.Red);
                    RunLoopAsync();
                }
            }
            else
            {
                MessageBox.Show("Authorization first");
            }
        }

        private void Stop()
        {
            start = false;
            live = null;
            data = [];
            chat = [];
            PageToken = null;
        }


        private async void RunLoopAsync()
        {
            while (start)
            {
                var livechat = Service.LiveChatMessages.List(live.LiveStreamingDetails.ActiveLiveChatId, "snippet, authorDetails");
                livechat.MaxResults = 50;
                if (PageToken != null)
                {
                    livechat.PageToken = PageToken;
                }
                var response = await livechat.ExecuteAsync();
                PageToken = response.NextPageToken;
                foreach (var message in response.Items)
                {
                    if (!chat.Contains(message.Id))
                    {
                        chat.Add(message.Id);
                        data.Add(message);
                    }
                }

                if (!string.IsNullOrEmpty(response.OfflineAtDateTimeOffset?.ToString()))
                {
                    Stop();
                    break;
                }
                if (data.Count > 0)
                {
                    await chatOverlay.AddMessages(data);
                }
                await Task.Delay(10000);
            }
        }
    }
}