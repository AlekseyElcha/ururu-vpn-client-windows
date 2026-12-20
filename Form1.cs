using Microsoft.Win32;
using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Diagnostics;
using System.Drawing;
using System.IO;
using System.Linq;
using System.Net.Http;
using System.Net.Http.Json;
using System.Reflection;
using System.Runtime.InteropServices;
using System.Text;
using System.Text.Json.Serialization;
using System.Threading.Tasks;
using System.Windows.Forms;

namespace ururu_vpn_client
{
    public partial class Form1 : Form
    {
        private Process _coreProcess;
        private NotifyIcon _notifyIcon;
        private readonly HttpClient _http = new HttpClient();

        private string _currentSubUrl = "";

        private bool _isCleanedUp = false;
        private readonly string _configPath = Path.Combine(AppDomain.CurrentDomain.BaseDirectory, "sub_url.txt");
        private const string ApiUrl = "http://127.0.0.1:8080";
        private const int ProxyPort = 10808;
        private bool _isConnected = false;

        [DllImport("wininet.dll")]
        private static extern bool InternetSetOption(IntPtr hinternet, int dwOption, IntPtr lpBuffer, int dwBufferLength);
        public Form1()
        {
            InitializeComponent();

            _notifyIcon = new NotifyIcon
            {
                Icon = this.Icon ?? SystemIcons.Information,
                Visible = true,
                Text = "УруруVPN"
            };

            LoadSubscriptionUrl();

            Application.ApplicationExit += (s, e) => CleanupOnExit();

            Microsoft.Win32.SystemEvents.SessionEnding += (s, e) => CleanupOnExit();
        }

        protected override async void OnLoad(EventArgs e)
        {
            base.OnLoad(e);

            if (!string.IsNullOrEmpty(_currentSubUrl))
            {
                await LoadServersAsync(_currentSubUrl);
            }

            StartGoCore();
        }

        private void ShowWindowsNotification(string title, string message, ToolTipIcon iconType = ToolTipIcon.Info)
        {
            _notifyIcon.ShowBalloonTip(3000, title, message, iconType);
        }

        private void Form1_Load(object sender, EventArgs e)
        {
            
        }

        private void SaveSubscriptionUrl(string url)
        {
            try
            {
                File.WriteAllText(_configPath, url.Trim());
            }
            catch { }
        }

        private void LoadSubscriptionUrl()
        {
            try
            {
                if (File.Exists(_configPath))
                {
                    _currentSubUrl = File.ReadAllText(_configPath).Trim();
                }
            }
            catch { }
        }


        private string ExtractCoreExe()
        {
            string tempPath = Path.Combine(Path.GetTempPath(), "ururu-core.exe");
            string resourceName = "ururu_vpn_client.ururu-core.exe";

            using (Stream resourceStream = Assembly.GetExecutingAssembly().GetManifestResourceStream(resourceName))
            {
                if (resourceStream == null)
                {
                    string available = string.Join(", ", Assembly.GetExecutingAssembly().GetManifestResourceNames());
                    throw new Exception($"Resource not found. Contact developer.");
                }

                if (!File.Exists(tempPath) || new FileInfo(tempPath).Length != resourceStream.Length)
                {
                    using (FileStream fileStream = new FileStream(tempPath, FileMode.Create, FileAccess.Write))
                    {
                        resourceStream.CopyTo(fileStream);
                    }
                }
            }

            return tempPath;
        }

        private void StartGoCore()
        {
            try
            {
                string coreExePath = ExtractCoreExe();

                _coreProcess = new Process
                {
                    StartInfo = new ProcessStartInfo
                    {
                        FileName = coreExePath,
                        WorkingDirectory = Path.GetDirectoryName(coreExePath),
                        UseShellExecute = false,
                        CreateNoWindow = true,
                    }
                };
                _coreProcess.Start();
            }
            catch (Exception ex)
            {
                MessageBox.Show("Ошибка запуска ядра: " + ex.Message);
            }
        }

        private async void btnUpdateSubscription_Click(object sender, EventArgs e)
        {
            await LoadServersAsync(_currentSubUrl);
        }

        private async Task LoadServersAsync(string subUrl)
        {
            if (string.IsNullOrEmpty(_currentSubUrl.Trim()))
            {
                return;
            }

            btnUpdateSubscription.Enabled = false;
            lblStatus.Text = "Получение подписки...";

            try
            {
                string requestUrl = $"{ApiUrl}/servers?url={Uri.EscapeDataString(_currentSubUrl)}";
                var servers = await _http.GetFromJsonAsync<List<ServerNode>>(requestUrl);

                cmbServers.DataSource = servers;
                cmbServers.DisplayMember = "Name";
                lblStatus.Text = $"Подписка обновлена ";
                ShowWindowsNotification("УруруVPN", "Подписка обновлена!", ToolTipIcon.Info);
            }
            catch (Exception ex)
            {
                MessageBox.Show($"Ошибка загрузки:{ex.Message}");
                lblStatus.Text = "Ошибка обновления";
                ShowWindowsNotification("УруруVPN", "Не удалось обновить подписку.", ToolTipIcon.Error);
            }
            finally
            {
                btnUpdateSubscription.Enabled = true;
            }
        }

        private async void btnToggle_Click(object sender, EventArgs e)
        {
            btnToggle.Enabled = false;
            try
            {
                if (!_isConnected)
                {
                    if (!(cmbServers.SelectedItem is ServerNode selected))
                    {
                        MessageBox.Show("Выберите инбаунд из списка");
                        return;
                    }

                    var payload = new
                    {
                        rawUri = selected.RawUri,
                        port = ProxyPort
                    };
                    var resp = await _http.PostAsJsonAsync($"{ApiUrl}/start", payload);
                    resp.EnsureSuccessStatusCode();

                    SetSystemProxy(true, $"127.0.0.1:{ProxyPort}");
                    _isConnected = true;
                    btnToggle.Text = "Отключить";
                    lblStatus.Text = $"Подключено: {selected.Name}";
                    ShowWindowsNotification("УруруVPN", $"Подключено к {selected.Name}", ToolTipIcon.Info);
                }
                else
                {
                    await DisconnectAsync();
                }
            } 
            catch (Exception ex)
            {
                ShowWindowsNotification("УруруVPN", $"Не удалось подключиться.", ToolTipIcon.Error);
                MessageBox.Show($"Ошибка подключения: {ex.Message}");
            }
            finally
            {
                btnToggle.Enabled = true;
            }
        }

        public async Task DisconnectAsync()
        {
            SetSystemProxy(false, "");
            try
            {
                await _http.PostAsync($"{ApiUrl}/stop", null);
                ShowWindowsNotification("УруруVPN", "VPN отключен", ToolTipIcon.Info);
            } catch { }
            _isConnected = false;
            btnToggle.Text = "Подключить";
            lblStatus.Text = "Отключено";
        }

        private void SetSystemProxy(bool enable, string address)
        {
            using (var key = Registry.CurrentUser.OpenSubKey(@"Software\Microsoft\Windows\CurrentVersion\Internet Settings", true))
            {
                if (key == null)
                {
                    return;
                }

                key.SetValue("ProxyEnable", enable ? 1 : 0);
                if (enable)
                {
                    key.SetValue("ProxyServer", address);
                }
            }

            InternetSetOption(IntPtr.Zero, 39, IntPtr.Zero, 0);
            InternetSetOption(IntPtr.Zero, 37, IntPtr.Zero, 0);
        }

        private void CleanupOnExit()
        {
            if (_isCleanedUp) return;
            _isCleanedUp = true;

            try
            {
                SetSystemProxy(false, "");
            }
            catch { }

            try
            {
                if (_coreProcess != null && !_coreProcess.HasExited)
                {
                    _coreProcess.Kill();
                    _coreProcess.WaitForExit(1500);
                }
                _coreProcess?.Dispose();
            }
            catch { }

            try
            {
                if (_notifyIcon != null)
                {
                    _notifyIcon.Visible = false;
                    _notifyIcon.Dispose();
                }
            }
            catch { }
        }

        public class ServerNode
        {
            [JsonPropertyName("name")]
            public string Name { get; set; }

            [JsonPropertyName("raw_uri")]
            public string RawUri { get; set; }
        }

        private async void btnEditSub_Click(object sender, EventArgs e)
        {
            using (var dialog = new SubscriptionForms(_currentSubUrl))
            {
                if (dialog.ShowDialog(this) == DialogResult.OK)
                {
                    _currentSubUrl = dialog.SubscriptionUrl;
                    SaveSubscriptionUrl(_currentSubUrl);

                    await LoadServersAsync(_currentSubUrl);
                }
            }
        }
    }
}
