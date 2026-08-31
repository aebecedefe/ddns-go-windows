using Microsoft.Win32;
using System.Diagnostics;
using YamlDotNet.Serialization;
using YamlDotNet.Serialization.NamingConventions;

namespace ddns_go
{
    
    public partial class Form1 : Form
    {
        public Form1()
        {
            InitializeComponent();
            this.Shown += Form1_Shown;
        }
        
        public static class ConfigManager
        {
            private static readonly string ConfigPath = System.IO.Path.Combine(
                AppDomain.CurrentDomain.BaseDirectory, "config_ddns-go-windows.yaml");
            private static readonly ISerializer _ser = new SerializerBuilder()
                .WithNamingConvention(CamelCaseNamingConvention.Instance).Build();
            private static readonly IDeserializer _deser = new DeserializerBuilder()
                .WithNamingConvention(CamelCaseNamingConvention.Instance)
                .IgnoreUnmatchedProperties().Build();
            public static async Task<Appconfig> Load(Action<string>? log = null)
            {
                var defaultConfig = new Appconfig();
                if (!File.Exists(ConfigPath))
                {
                    Save(defaultConfig);
                    log?.Invoke("创建配置文件");
                    return defaultConfig;
                }
                try
                {
                    var yaml = File.ReadAllText(ConfigPath);
                    return _deser.Deserialize<Appconfig>(yaml) ?? defaultConfig;
                }
                catch (Exception)
                {
                    return defaultConfig;
                }
            }
            public static void Save(Appconfig config) =>
                File.WriteAllText(ConfigPath, _ser.Serialize(config));
        }

        private Process? _ddnsGoProcess;
        private const string RunKey = @"SOFTWARE\Microsoft\Windows\CurrentVersion\Run";
        private const string AppName = "ddns-go-windows";
        private void StartDdnsGo()
        {
            if (_ddnsGoProcess != null && !_ddnsGoProcess.HasExited)
            {
                AppendLog("⚠️ ddns-go 已在运行中");
            }
            string baseDir = AppContext.BaseDirectory;
            string exePath = Path.Combine(baseDir, "ddns-go.exe");
            AppendLog($" ddns-go {exePath}");
            if (!File.Exists(exePath)) { AppendLog($"❌ 文件不存在: {exePath}"); return; }
            try
            {
                var psi = new ProcessStartInfo
                {
                    FileName = exePath,
                    Arguments = "-c config.yaml",
                    WorkingDirectory = baseDir,
                    UseShellExecute = false,
                    RedirectStandardOutput = true,
                    RedirectStandardError = true,
                    CreateNoWindow = true,
                    StandardOutputEncoding = System.Text.Encoding.UTF8,
                    StandardErrorEncoding = System.Text.Encoding.UTF8,
                };
                _ddnsGoProcess = new Process { StartInfo = psi, EnableRaisingEvents = true };
                _ddnsGoProcess.OutputDataReceived += (s, e) =>
                {
                    if (e.Data != null)
                        AppendLog(e.Data);
                };
                _ddnsGoProcess.Exited += (s, e) =>
                {
                    AppendLog($"ℹ️ ddns-go 已退出，退出码: {_ddnsGoProcess.ExitCode}");
                };

                _ddnsGoProcess.Start();
                _ddnsGoProcess.BeginOutputReadLine();
                _ddnsGoProcess.BeginErrorReadLine();
                AppendLog("✅ ddns-go 已启动");
            }
            catch (Exception ex) { AppendLog($"❌ 启动失败: {ex.Message}"); }
        }
        private void AppendLog(string message,Color? color = null)
        {
            string line = $"[{DateTime.Now:HH:mm:ss}]{message}{Environment.NewLine}";
            if (LogOutput_RichTextBox.InvokeRequired)
            {
                LogOutput_RichTextBox.BeginInvoke(new Action(() =>
                {
                    LogOutput_RichTextBox.AppendText(line);
                    LogOutput_RichTextBox.ScrollToCaret();
                }));
            }
            else
            {
                LogOutput_RichTextBox.AppendText(line);
                LogOutput_RichTextBox.ScrollToCaret();
            }
        }
        private void StopDdnsGo()
        {
            if (_ddnsGoProcess != null && !_ddnsGoProcess.HasExited)
            {
                _ddnsGoProcess.Kill();
                _ddnsGoProcess.WaitForExit(3000);
                AppendLog("🛑 ddns-go 已手动停止");
            }
            _ddnsGoProcess?.Dispose();
            _ddnsGoProcess = null;
        }
        private void StartProcess_button_Click(object sender, EventArgs e)
        {
            StartDdnsGo();
        }
        private static readonly string Config_Path = System.IO.Path.Combine(
                AppDomain.CurrentDomain.BaseDirectory, "config.yaml");
        private void ProcessConfig_button1_Click(object sender, EventArgs e)
        {
            if (!File.Exists(Config_Path))
            {
                AppendLog("配置文件不存在或目录错误");
                return;
            }
            Process.Start(new ProcessStartInfo(Config_Path) {UseShellExecute = true});
        }
        private void StopProcess_button_Click(object sender, EventArgs e)
        {
            StopDdnsGo();
        }
        private void StartWeb_button_Click(object sender, EventArgs e)
        {
            Process.Start(new ProcessStartInfo("http://localhost:9876") { UseShellExecute = true });
        }

        private async void Form1_FormClosing(object sender, FormClosingEventArgs e)
        {
            e.Cancel = true;
            InfoOutput_label.Text = "最小化到托盘";
            InfoOutput_label.Refresh();
            await Task.Delay(1000);
            BeginInvoke(new Action(() =>
            {
                InfoOutput_label.Text = "";
                Hide();
            }));
        }
        public bool _isStartupMinimize = false;
        private async void Form1_Load(object sender, EventArgs e)
        {
            notifyIcon.Icon = SystemIcons.Application;
            notifyIcon.Visible = true;
            var _config = await ConfigManager.Load(msg => AppendLog(msg));
            notifyicon_checkBox.Checked = _config.StartMinmized;
            StartDdnsGo();
            using var key = Registry.CurrentUser.OpenSubKey(RunKey);
            bool isAutoStart = key?.GetValue(AppName) != null;
            BootStart_checkBox.Checked = isAutoStart;
            if (_config.StartMinmized)
            {
                WindowState = FormWindowState.Minimized;
                ShowInTaskbar = false;
            }
            
        }

        private void Form1_Shown(object? sender, EventArgs e)
        {
            if (!ShowInTaskbar)
            {
                Hide();
                ShowInTaskbar = true;
                Visible = false;
            }
                
        }
        private void notifyIcon_MouseDoubleClick(object sender, MouseEventArgs e)
        {
            InfoOutput_label.Text = "";
            InfoOutput_label.Refresh();
            if (Visible)
            {
                Hide();
                AppendLog("隐藏窗口");
            }
            else
            {
                Show();
                WindowState = FormWindowState.Normal;
                Activate();
                AppendLog("显示窗口");
            }
        }

        private void 退出ToolStripMenuItem_Click(object sender, EventArgs e)
        {
            StopDdnsGo();
            notifyIcon.Visible = false;
            notifyIcon.Dispose();
            Environment.Exit(0);
        }

        private void 启动服务ToolStripMenuItem_Click(object sender, EventArgs e)
        {
            StartDdnsGo();
        }

        private void 关闭服务ToolStripMenuItem_Click(object sender, EventArgs e)
        {
            StopDdnsGo();
        }

        private void 打开Web页面ToolStripMenuItem_Click(object sender, EventArgs e)
        {
            Process.Start(new ProcessStartInfo("http://localhost:9876") { UseShellExecute = true });
        }

        private void BootStart_checkBox_CheckedChanged(object sender, EventArgs e)
        {
            try
            {
                using var key = Registry.CurrentUser.CreateSubKey(RunKey);
                if (BootStart_checkBox.Checked)
                {
                    key.SetValue(AppName, Application.ExecutablePath);
                    AppendLog("设置开机自启");
                }
                else
                {
                    key.DeleteValue(AppName, false);
                    AppendLog("取消开机自启");
                }
            }
            catch (Exception ex)
            {
                AppendLog($"设置开机自启失败：{ex.Message}");
                BootStart_checkBox.Checked = !BootStart_checkBox.Checked;
            }


        }

        private void notifyicon_checkBox_CheckedChanged(object sender, EventArgs e)
        {
            var Config = new Appconfig();
            Config.StartMinmized = notifyicon_checkBox.Checked;
            ConfigManager.Save(Config);
            AppendLog(notifyicon_checkBox.Checked ? "✅ 已启用最小化到托盘" : "❌ 已禁用最小化到托盘");
        }

        private void Stop_button_Click(object sender, EventArgs e)
        {
            StopDdnsGo();
            notifyIcon.Visible = false;
            notifyIcon.Dispose();
            Environment.Exit(0 );
        }
    }

    public class Appconfig
    {
        public bool StartMinmized { get; set; } = false;
    }

}
