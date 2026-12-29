using System;
using System.Diagnostics;
using System.Drawing;
using System.Drawing.Drawing2D;
using System.IO;
using System.Runtime.InteropServices;
using System.Threading;
using System.Windows.Forms;

namespace HappProxyGuard
{
    internal sealed class MainForm : Form
    {
        private const string GitHubUrl = "https://github.com/segatop123top-sys/happ-proxy-guard";
        private const string HelpUrl = "https://github.com/segatop123top-sys/happ-proxy-guard/blob/main/docs/TROUBLESHOOTING.md";

        private readonly bool _startHidden;
        private bool _allowVisible;
        private bool _exiting;
        private bool _checking;
        private bool _syncingUi;
        private bool _firstCheckDone;
        private bool _balloonShownForHide;
        private string _lastNotifySignature;

        private AppSettings _settings;
        private GuardEngine _engine;

        private StatusOrb _orb;
        private Label _versionLabel;
        private RoundedPanel _statusCard;
        private Label _statusHeadline;
        private Label _statusDescription;
        private Label _lastCheckLabel;
        private Label _happValueLabel;
        private Label _happSubLabel;
        private Label _proxyValueLabel;
        private Label _proxySubLabel;
        private Label _codexValueLabel;
        private Label _codexSubLabel;
        private Label _footerLabel;
        private RoundedButton _btnCheck;
        private RoundedButton _btnRepair;
        private RoundedButton _btnOpenCodex;
        private RoundedButton _btnLog;
        private RoundedButton _btnHelp;
        private ToggleSwitch _autoFixToggle;
        private ToggleSwitch _autoHealToggle;
        private ToggleSwitch _autoStartToggle;
        private ToolTip _toolTip;

        private NotifyIcon _tray;
        private ContextMenuStrip _trayMenu;
        private ToolStripMenuItem _trayStatusItem;
        private ToolStripMenuItem _trayAutoFixItem;
        private ToolStripMenuItem _trayAutoHealItem;
        private ToolStripMenuItem _trayAutoStartItem;
        private Icon _iconOk;
        private Icon _iconWarn;
        private Icon _iconError;

        private System.Windows.Forms.Timer _timer;
        private EventWaitHandle _showEvent;
        private ManualResetEvent _stopEvent;
        private Thread _showThread;

        [DllImport("dwmapi.dll")]
        private static extern int DwmSetWindowAttribute(IntPtr hwnd, int attribute, ref int value, int size);

        public MainForm(bool startHidden)
        {
            _startHidden = startHidden;
            _allowVisible = !startHidden;
            _settings = AppSettings.Load();
            _engine = new GuardEngine();
            _engine.AutoFix = _settings.AutoFix;
            _engine.AutoHealHapp = _settings.AutoHealHapp;
            Logger.Write("=== Happ Proxy Guard v" + GuardEngine.Version + " запущен ===");

            InitializeComponent();
            InitializeTray();
            if (!IsHandleCreated) CreateHandle();
            InitializeShowListener();
            InitializeTimer();
            SyncToggles();
            BeginCheck(false);
        }

        protected override void SetVisibleCore(bool value)
        {
            if (!_allowVisible)
            {
                if (!IsHandleCreated) CreateHandle();
                value = false;
            }
            base.SetVisibleCore(value);
        }

        protected override void OnHandleCreated(EventArgs e)
        {
            base.OnHandleCreated(e);
            try
            {
                int dark = 1;
                DwmSetWindowAttribute(this.Handle, 20, ref dark, sizeof(int));
            }
            catch
            {
            }
        }

        protected override void OnPaintBackground(PaintEventArgs e)
        {
            using (LinearGradientBrush brush = new LinearGradientBrush(
                this.ClientRectangle,
                Theme.BackgroundTop,
                Theme.BackgroundBottom,
                135f
            ))
            {
                e.Graphics.FillRectangle(brush, this.ClientRectangle);
            }
        }

        private void InitializeComponent()
        {
            this.Text = "Happ Proxy Guard";
            this.ClientSize = new Size(900, 660);
            this.FormBorderStyle = FormBorderStyle.FixedSingle;
            this.MaximizeBox = false;
            this.StartPosition = FormStartPosition.CenterScreen;
            this.BackColor = Theme.BackgroundTop;
            this.Font = Theme.Font(9f);
            this.AutoScaleDimensions = new SizeF(96F, 96F);
            this.AutoScaleMode = AutoScaleMode.Dpi;
            this.DoubleBuffered = true;
            this.KeyPreview = true;
            this.ShowInTaskbar = true;
            try
            {
                this.Icon = Icon.ExtractAssociatedIcon(Application.ExecutablePath);
            }
            catch
            {
            }

            _orb = new StatusOrb();
            _orb.Location = new Point(32, 18);
            _orb.Size = new Size(66, 66);
            _orb.SetColor(Theme.Warning);
            this.Controls.Add(_orb);

            Label title = MakeLabel(
                "Happ Proxy Guard",
                Theme.Font(20f, FontStyle.Bold),
                Theme.Text,
                new Point(112, 18),
                new Size(560, 36),
                ContentAlignment.MiddleLeft
            );
            this.Controls.Add(title);

            Label subtitle = MakeLabel(
                "Сторож локального прокси Happ для Codex",
                Theme.Font(9.5f),
                Theme.Muted,
                new Point(114, 54),
                new Size(560, 24),
                ContentAlignment.MiddleLeft
            );
            this.Controls.Add(subtitle);

            _versionLabel = MakeLabel(
                "v" + GuardEngine.Version,
                Theme.Font(9f, FontStyle.Bold),
                Theme.Accent,
                new Point(768, 26),
                new Size(100, 22),
                ContentAlignment.MiddleRight
            );
            this.Controls.Add(_versionLabel);

            _statusCard = new RoundedPanel();
            _statusCard.Location = new Point(32, 100);
            _statusCard.Size = new Size(836, 132);
            _statusCard.CornerRadius = 18;
            _statusCard.FillColor = Theme.Panel;
            _statusCard.BorderColor = Theme.Border;
            this.Controls.Add(_statusCard);

            _statusHeadline = MakeLabel(
                "Проверка...",
                Theme.Font(16f, FontStyle.Bold),
                Theme.Warning,
                new Point(28, 20),
                new Size(600, 30),
                ContentAlignment.MiddleLeft
            );
            _statusCard.Controls.Add(_statusHeadline);

            _statusDescription = MakeLabel(
                "Проверяю доступность локального прокси Happ.",
                Theme.Font(10f),
                Theme.Muted,
                new Point(28, 56),
                new Size(650, 58),
                ContentAlignment.TopLeft
            );
            _statusCard.Controls.Add(_statusDescription);

            _lastCheckLabel = MakeLabel(
                "Последняя проверка: —",
                Theme.Font(8.5f),
                Theme.Muted,
                new Point(640, 22),
                new Size(168, 20),
                ContentAlignment.MiddleRight
            );
            _statusCard.Controls.Add(_lastCheckLabel);

            Label happTitle;
            RoundedPanel happCard = MakeInfoCard(
                new Point(32, 248),
                "HAPP",
                out happTitle,
                out _happValueLabel,
                out _happSubLabel
            );
            this.Controls.Add(happCard);

            Label proxyTitle;
            RoundedPanel proxyCard = MakeInfoCard(
                new Point(317, 248),
                "СИСТЕМНЫЙ ПРОКСИ",
                out proxyTitle,
                out _proxyValueLabel,
                out _proxySubLabel
            );
            this.Controls.Add(proxyCard);

            Label codexTitle;
            RoundedPanel codexCard = MakeInfoCard(
                new Point(602, 248),
                "CODEX",
                out codexTitle,
                out _codexValueLabel,
                out _codexSubLabel
            );
            this.Controls.Add(codexCard);

            _btnCheck = MakeButton("Проверить сейчас", 32, 372, 180, true, OnCheckClick);
            _btnRepair = MakeButton("Починить", 222, 372, 140, false, OnRepairClick);
            _btnOpenCodex = MakeButton("Открыть Codex", 372, 372, 170, false, OnCodexClick);
            _btnLog = MakeButton("Журнал", 552, 372, 130, false, OnLogClick);
            _btnHelp = MakeButton("Инструкция", 692, 372, 176, false, OnHelpClick);
            this.Controls.Add(_btnCheck);
            this.Controls.Add(_btnRepair);
            this.Controls.Add(_btnOpenCodex);
            this.Controls.Add(_btnLog);
            this.Controls.Add(_btnHelp);

            RoundedPanel settingsCard = new RoundedPanel();
            settingsCard.Location = new Point(32, 430);
            settingsCard.Size = new Size(836, 154);
            settingsCard.CornerRadius = 18;
            settingsCard.FillColor = Theme.Panel;
            settingsCard.BorderColor = Theme.Border;
            this.Controls.Add(settingsCard);

            Label settingsTitle = MakeLabel(
                "НАСТРОЙКИ",
                Theme.Font(8.5f, FontStyle.Bold),
                Theme.Muted,
                new Point(24, 14),
                new Size(200, 18),
                ContentAlignment.MiddleLeft
            );
            settingsCard.Controls.Add(settingsTitle);

            _autoFixToggle = new ToggleSwitch();
            _autoFixToggle.Location = new Point(24, 46);
            _autoFixToggle.Size = new Size(46, 26);
            _autoFixToggle.Checked = _settings.AutoFix;
            _autoFixToggle.AccessibleName = "Автокоррекция системного прокси";
            settingsCard.Controls.Add(_autoFixToggle);

            Label autoFixLabel = MakeLabel(
                "Автокоррекция системного прокси",
                Theme.Font(10f, FontStyle.Bold),
                Theme.Text,
                new Point(82, 40),
                new Size(340, 22),
                ContentAlignment.MiddleLeft
            );
            settingsCard.Controls.Add(autoFixLabel);

            Label autoFixHint = MakeLabel(
                "Включать прокси при живом Happ и снимать при падении",
                Theme.Font(8.5f),
                Theme.Muted,
                new Point(82, 64),
                new Size(350, 18),
                ContentAlignment.MiddleLeft
            );
            settingsCard.Controls.Add(autoFixHint);

            _autoHealToggle = new ToggleSwitch();
            _autoHealToggle.Location = new Point(24, 84);
            _autoHealToggle.Size = new Size(46, 26);
            _autoHealToggle.Checked = _settings.AutoHealHapp;
            _autoHealToggle.AccessibleName = "Автоподъём Happ";
            settingsCard.Controls.Add(_autoHealToggle);

            Label autoHealLabel = MakeLabel(
                "Автоподъём Happ",
                Theme.Font(10f, FontStyle.Bold),
                Theme.Text,
                new Point(82, 78),
                new Size(340, 22),
                ContentAlignment.MiddleLeft
            );
            settingsCard.Controls.Add(autoHealLabel);

            Label autoHealHint = MakeLabel(
                "Запускать Happ, если он закрыт, и не рвать Codex",
                Theme.Font(8.5f),
                Theme.Muted,
                new Point(82, 102),
                new Size(370, 18),
                ContentAlignment.MiddleLeft
            );
            settingsCard.Controls.Add(autoHealHint);

            _autoStartToggle = new ToggleSwitch();
            _autoStartToggle.Location = new Point(450, 46);
            _autoStartToggle.Size = new Size(46, 26);
            _autoStartToggle.Checked = AutostartManager.IsEnabled();
            _autoStartToggle.AccessibleName = "Автозапуск при входе в Windows";
            settingsCard.Controls.Add(_autoStartToggle);

            Label autoStartLabel = MakeLabel(
                "Автозапуск при входе в Windows",
                Theme.Font(10f, FontStyle.Bold),
                Theme.Text,
                new Point(508, 40),
                new Size(300, 22),
                ContentAlignment.MiddleLeft
            );
            settingsCard.Controls.Add(autoStartLabel);

            Label autoStartHint = MakeLabel(
                "Запускать сторож в трее вместе с системой",
                Theme.Font(8.5f),
                Theme.Muted,
                new Point(508, 64),
                new Size(300, 18),
                ContentAlignment.MiddleLeft
            );
            settingsCard.Controls.Add(autoStartHint);

            _footerLabel = MakeLabel(
                string.Format("Проверка каждые {0} сек · журнал: {1}", _settings.CheckIntervalSeconds, Path.GetFileName(Logger.LogFile)),
                Theme.Font(8.5f),
                Theme.Muted,
                new Point(32, 610),
                new Size(500, 20),
                ContentAlignment.MiddleLeft
            );
            this.Controls.Add(_footerLabel);

            LinkLabel githubLink = new LinkLabel();
            githubLink.Text = "github.com/segatop123top-sys/happ-proxy-guard";
            githubLink.Font = Theme.Font(8.5f);
            githubLink.LinkColor = Theme.Accent;
            githubLink.ActiveLinkColor = Theme.AccentHover;
            githubLink.VisitedLinkColor = Theme.Accent;
            githubLink.BackColor = Color.Transparent;
            githubLink.AutoSize = true;
            githubLink.Location = new Point(580, 610);
            githubLink.Links.Add(0, githubLink.Text.Length, GitHubUrl);
            githubLink.LinkClicked += delegate(object sender, LinkLabelLinkClickedEventArgs e)
            {
                try
                {
                    Process.Start(new ProcessStartInfo(e.Link.LinkData.ToString()) { UseShellExecute = true });
                }
                catch
                {
                }
            };
            this.Controls.Add(githubLink);

            _autoFixToggle.CheckedChanged += delegate
            {
                if (!_syncingUi) SetAutoFix(_autoFixToggle.Checked);
            };
            _autoHealToggle.CheckedChanged += delegate
            {
                if (!_syncingUi) SetAutoHeal(_autoHealToggle.Checked);
            };
            _autoStartToggle.CheckedChanged += delegate
            {
                if (!_syncingUi) SetAutoStart(_autoStartToggle.Checked);
            };

            _toolTip = new ToolTip();
            _toolTip.AutoPopDelay = 8000;
            _toolTip.InitialDelay = 500;
            _toolTip.ReshowDelay = 100;
            _toolTip.ShowAlways = true;
            _toolTip.SetToolTip(_btnCheck, "Проверить Happ и системный прокси сейчас (F5)");
            _toolTip.SetToolTip(_btnRepair, "Запустить Happ, если он не запущен, и восстановить прокси (F8)");
            _toolTip.SetToolTip(_btnOpenCodex, "Открыть приложение Codex после проверки прокси");
            _toolTip.SetToolTip(_autoFixToggle, "Автоматически держать системный прокси в актуальном состоянии");
            _toolTip.SetToolTip(_autoHealToggle, "Запускать Happ, если он закрыт (при включённой автокоррекции)");
            _toolTip.SetToolTip(_autoStartToggle, "Добавить Happ Proxy Guard в автозагрузку Windows");
        }

        private Label MakeLabel(string text, Font font, Color color, Point location, Size size, ContentAlignment alignment)
        {
            Label label = new Label();
            label.Text = text;
            label.Font = font;
            label.ForeColor = color;
            label.BackColor = Color.Transparent;
            label.Location = location;
            label.Size = size;
            label.TextAlign = alignment;
            label.AutoSize = false;
            label.UseMnemonic = false;
            return label;
        }

        private RoundedPanel MakeInfoCard(
            Point location,
            string title,
            out Label titleLabel,
            out Label valueLabel,
            out Label subLabel
        )
        {
            RoundedPanel card = new RoundedPanel();
            card.Location = location;
            card.Size = new Size(266, 108);
            card.CornerRadius = 14;
            card.FillColor = Theme.Panel;
            card.BorderColor = Theme.Border;

            titleLabel = MakeLabel(
                title,
                Theme.Font(8.5f, FontStyle.Bold),
                Theme.Muted,
                new Point(20, 16),
                new Size(226, 18),
                ContentAlignment.MiddleLeft
            );
            card.Controls.Add(titleLabel);

            valueLabel = MakeLabel(
                "—",
                Theme.Font(13f, FontStyle.Bold),
                Theme.Text,
                new Point(20, 38),
                new Size(226, 28),
                ContentAlignment.MiddleLeft
            );
            card.Controls.Add(valueLabel);

            subLabel = MakeLabel(
                "—",
                Theme.Font(9f),
                Theme.Muted,
                new Point(20, 68),
                new Size(226, 24),
                ContentAlignment.MiddleLeft
            );
            card.Controls.Add(subLabel);
            return card;
        }

        private RoundedButton MakeButton(string text, int x, int y, int width, bool primary, EventHandler onClick)
        {
            RoundedButton button = new RoundedButton();
            button.Text = text;
            button.AccessibleName = text;
            button.Font = Theme.Font(9.5f, FontStyle.Bold);
            button.Location = new Point(x, y);
            button.Size = new Size(width, 42);
            if (primary)
            {
                button.FillColor = Theme.Accent;
                button.HoverColor = Theme.AccentHover;
                button.PressedColor = Theme.AccentPressed;
                button.TextColor = Theme.PrimaryText;
                button.BorderColor = Theme.Accent;
                button.BorderThickness = 0;
            }
            button.Click += onClick;
            return button;
        }

        private void InitializeTray()
        {
            _iconOk = AppIcon.CreateStatusIcon(Theme.Success);
            _iconWarn = AppIcon.CreateStatusIcon(Theme.Warning);
            _iconError = AppIcon.CreateStatusIcon(Theme.Danger);

            _tray = new NotifyIcon();
            _tray.Icon = _iconWarn;
            _tray.Text = "Happ Proxy Guard";
            _tray.Visible = true;
            _tray.MouseClick += delegate(object sender, MouseEventArgs e)
            {
                if (e.Button == MouseButtons.Left) ShowFromTray();
            };
            _tray.DoubleClick += delegate { ShowFromTray(); };

            _trayMenu = new ContextMenuStrip();
            _trayMenu.Renderer = new DarkMenuRenderer();
            _trayMenu.BackColor = Theme.Panel;
            _trayMenu.ForeColor = Theme.Text;
            _trayMenu.Font = Theme.Font(9.5f);
            _trayMenu.ShowImageMargin = false;

            _trayStatusItem = new ToolStripMenuItem("Проверка...");
            _trayStatusItem.Enabled = false;
            _trayStatusItem.Font = Theme.Font(9.5f, FontStyle.Bold);
            _trayStatusItem.ForeColor = Theme.Muted;
            _trayMenu.Items.Add(_trayStatusItem);
            _trayMenu.Items.Add(new ToolStripSeparator());

            ToolStripMenuItem openItem = new ToolStripMenuItem("Открыть Happ Proxy Guard");
            openItem.Font = Theme.Font(9.5f, FontStyle.Bold);
            openItem.Click += delegate { ShowFromTray(); };
            _trayMenu.Items.Add(openItem);

            ToolStripMenuItem checkItem = new ToolStripMenuItem("Проверить сейчас");
            checkItem.Click += delegate { BeginCheck(true); };
            _trayMenu.Items.Add(checkItem);

            ToolStripMenuItem repairItem = new ToolStripMenuItem("Починить");
            repairItem.Click += delegate { BeginRepair(); };
            _trayMenu.Items.Add(repairItem);

            ToolStripMenuItem codexItem = new ToolStripMenuItem("Открыть Codex");
            codexItem.Click += delegate { BeginOpenCodex(); };
            _trayMenu.Items.Add(codexItem);

            _trayMenu.Items.Add(new ToolStripSeparator());

            _trayAutoFixItem = new ToolStripMenuItem("Автокоррекция системного прокси");
            _trayAutoFixItem.Click += delegate { SetAutoFix(!_settings.AutoFix); };
            _trayMenu.Items.Add(_trayAutoFixItem);

            _trayAutoHealItem = new ToolStripMenuItem("Автоподъём Happ");
            _trayAutoHealItem.Click += delegate { SetAutoHeal(!_settings.AutoHealHapp); };
            _trayMenu.Items.Add(_trayAutoHealItem);

            _trayAutoStartItem = new ToolStripMenuItem("Автозапуск при входе в Windows");
            _trayAutoStartItem.Click += delegate { SetAutoStart(!AutostartManager.IsEnabled()); };
            _trayMenu.Items.Add(_trayAutoStartItem);

            _trayMenu.Items.Add(new ToolStripSeparator());

            ToolStripMenuItem logItem = new ToolStripMenuItem("Открыть журнал");
            logItem.Click += delegate { OpenLog(); };
            _trayMenu.Items.Add(logItem);

            ToolStripMenuItem helpItem = new ToolStripMenuItem("Инструкция");
            helpItem.Click += delegate { OpenHelp(); };
            _trayMenu.Items.Add(helpItem);

            _trayMenu.Items.Add(new ToolStripSeparator());

            ToolStripMenuItem exitItem = new ToolStripMenuItem("Выход");
            exitItem.Click += delegate { ExitApp(); };
            _trayMenu.Items.Add(exitItem);

            _tray.ContextMenuStrip = _trayMenu;
            UpdateTrayMenu();
        }

        private void InitializeShowListener()
        {
            _showEvent = new EventWaitHandle(false, EventResetMode.AutoReset, "Local\\HappProxyGuard.Show");
            _stopEvent = new ManualResetEvent(false);
            _showThread = new Thread(delegate()
            {
                WaitHandle[] handles = new WaitHandle[] { _showEvent, _stopEvent };
                while (true)
                {
                    int index = WaitHandle.WaitAny(handles);
                    if (index == 1) break;
                    try
                    {
                        BeginInvoke(new Action(ShowFromTray));
                    }
                    catch
                    {
                        break;
                    }
                }
            });
            _showThread.IsBackground = true;
            _showThread.Start();
        }

        private void InitializeTimer()
        {
            _timer = new System.Windows.Forms.Timer();
            _timer.Interval = Math.Max(5, _settings.CheckIntervalSeconds) * 1000;
            _timer.Tick += delegate { BeginCheck(false); };
            _timer.Start();
        }

        private void SyncToggles()
        {
            _syncingUi = true;
            _autoFixToggle.Checked = _settings.AutoFix;
            _autoHealToggle.Checked = _settings.AutoHealHapp;
            _autoStartToggle.Checked = AutostartManager.IsEnabled();
            _syncingUi = false;
        }

        private void UpdateTrayMenu()
        {
            if (_trayAutoFixItem != null)
            {
                _trayAutoFixItem.Text = (_settings.AutoFix ? "✓ " : "○ ") + "Автокоррекция системного прокси";
            }
            if (_trayAutoHealItem != null)
            {
                _trayAutoHealItem.Text = (_settings.AutoHealHapp ? "✓ " : "○ ") + "Автоподъём Happ";
            }
            if (_trayAutoStartItem != null)
            {
                _trayAutoStartItem.Text = (AutostartManager.IsEnabled() ? "✓ " : "○ ") + "Автозапуск при входе в Windows";
            }
        }

        private void BeginCheck(bool manual)
        {
            if (_checking || _exiting) return;
            _checking = true;
            SetActionButtonsEnabled(false);
            bool autoFix = _settings.AutoFix;

            ThreadPool.QueueUserWorkItem(delegate
            {
                GuardCheckResult result = null;
                string error = null;
                try
                {
                    result = _engine.Check(autoFix);
                }
                catch (Exception exception)
                {
                    error = exception.Message;
                    Logger.Write("ERROR check: " + exception.Message);
                }

                try
                {
                    BeginInvoke(new Action(delegate
                    {
                        _checking = false;
                        SetActionButtonsEnabled(true);
                        if (result != null)
                        {
                            ApplyResult(result, manual);
                        }
                        else
                        {
                            ShowCheckError(error);
                        }
                    }));
                }
                catch
                {
                }
            });
        }

        private void ApplyResult(GuardCheckResult result, bool manual)
        {
            Color color = Theme.ColorForKind(result.Kind);
            _statusHeadline.Text = result.Headline;
            _statusHeadline.ForeColor = color;
            _statusDescription.Text = result.Description;
            _statusCard.BorderColor = Color.FromArgb(80, color);
            _orb.SetColor(color);

            _happValueLabel.Text = GuardEngine.ProxyServer;
            if (result.HappHealthy)
            {
                _happSubLabel.Text = "отвечает";
                _happSubLabel.ForeColor = Theme.Success;
            }
            else if (result.HappProcessRunning)
            {
                _happSubLabel.Text = "запущен, но не отвечает";
                _happSubLabel.ForeColor = Theme.Warning;
            }
            else
            {
                _happSubLabel.Text = "не запущен";
                _happSubLabel.ForeColor = Theme.Warning;
            }

            if (result.SystemProxyEnabled)
            {
                _proxyValueLabel.Text = "включён";
                if (result.SystemProxyServer == GuardEngine.ProxyServer)
                {
                    _proxySubLabel.Text = GuardEngine.ProxyServer;
                    _proxySubLabel.ForeColor = Theme.Success;
                }
                else
                {
                    _proxySubLabel.Text = result.SystemProxyServer;
                    _proxySubLabel.ForeColor = Theme.Warning;
                }
            }
            else
            {
                _proxyValueLabel.Text = "выключен";
                _proxySubLabel.Text = "не используется";
                _proxySubLabel.ForeColor = Theme.Muted;
            }

            _codexValueLabel.Text = result.CodexRunning ? "запущен" : "не запущен";
            _codexSubLabel.Text = "ChatGPT.exe · OpenAI.Codex";
            _codexSubLabel.ForeColor = result.CodexRunning ? Theme.Success : Theme.Muted;

            _lastCheckLabel.Text = "Последняя проверка: " + result.CheckedAt.ToString("HH:mm:ss");
            _trayStatusItem.Text = "● " + result.Headline;
            _trayStatusItem.Tag = color;
            _tray.Icon = result.Kind == GuardStatusKind.Ok
                ? _iconOk
                : (result.Kind == GuardStatusKind.Error ? _iconError : _iconWarn);
            string tooltip = "Happ Proxy Guard: " + result.Headline;
            if (tooltip.Length > 63) tooltip = tooltip.Substring(0, 60) + "...";
            _tray.Text = tooltip;
            UpdateTrayMenu();

            string signature = string.Format(
                "{0}|{1}|{2}|{3}|{4}|{5}|{6}",
                (int)result.Kind,
                result.Headline,
                result.Description,
                result.HappHealthy,
                result.SystemProxyEnabled,
                result.SystemProxyServer,
                result.CodexRunning
            );
            if (signature != _lastNotifySignature)
            {
                _lastNotifySignature = signature;
                Logger.Write("STATUS: " + result.Headline + " — " + result.Description);
                if (_firstCheckDone && !manual)
                {
                    ShowBalloon(
                        "Happ Proxy Guard",
                        result.Headline + ". " + result.Description,
                        result.Kind == GuardStatusKind.Ok ? ToolTipIcon.Info : ToolTipIcon.Warning
                    );
                }
            }
            if (manual)
            {
                ShowBalloon(
                    "Happ Proxy Guard",
                    result.Headline + ". " + result.Description,
                    result.Kind == GuardStatusKind.Ok ? ToolTipIcon.Info : ToolTipIcon.Warning
                );
            }
            _firstCheckDone = true;
        }

        private void ShowCheckError(string message)
        {
            string text = message == null ? "Неизвестная ошибка" : message;
            _statusHeadline.Text = "Ошибка проверки";
            _statusHeadline.ForeColor = Theme.Danger;
            _statusDescription.Text = text;
            _statusCard.BorderColor = Color.FromArgb(80, Theme.Danger);
            _orb.SetColor(Theme.Danger);
            Logger.Write("ERROR: " + text);
        }

        private void BeginRepair()
        {
            if (_checking || _exiting) return;
            _checking = true;
            SetActionButtonsEnabled(false);
            _statusHeadline.Text = "Починка...";
            _statusHeadline.ForeColor = Theme.Warning;
            _statusDescription.Text = "Проверяю Happ и пытаюсь восстановить прокси.";
            _orb.SetColor(Theme.Warning);

            ThreadPool.QueueUserWorkItem(delegate
            {
                RepairOutcome outcome = null;
                GuardCheckResult result = null;
                try
                {
                    outcome = _engine.Repair();
                    result = _engine.Check(_settings.AutoFix);
                }
                catch (Exception exception)
                {
                    Logger.Write("ERROR repair: " + exception.Message);
                    outcome = new RepairOutcome
                    {
                        Success = false,
                        StartedHapp = false,
                        Message = "Ошибка починки: " + exception.Message
                    };
                }

                try
                {
                    BeginInvoke(new Action(delegate
                    {
                        _checking = false;
                        SetActionButtonsEnabled(true);
                        if (result != null) ApplyResult(result, true);
                        if (outcome != null && outcome.Success)
                        {
                            ShowBalloon("Happ Proxy Guard", outcome.Message, ToolTipIcon.Info);
                        }
                        else
                        {
                            ShowRepairFailed(outcome == null ? "Не удалось выполнить починку." : outcome.Message);
                        }
                    }));
                }
                catch
                {
                }
            });
        }

        private void ShowRepairFailed(string message)
        {
            string text = message + Environment.NewLine + Environment.NewLine +
                "Что сделать:" + Environment.NewLine +
                "1. Откройте Happ." + Environment.NewLine +
                "2. Подключитесь к VPN." + Environment.NewLine +
                "3. Убедитесь, что Happ отвечает, и нажмите «Проверить сейчас»." + Environment.NewLine +
                Environment.NewLine +
                "Подробная инструкция — в кнопке «Инструкция».";
            MessageBox.Show(
                this,
                text,
                "Happ Proxy Guard",
                MessageBoxButtons.OK,
                MessageBoxIcon.Warning
            );
        }

        private void BeginOpenCodex()
        {
            if (_checking || _exiting) return;
            _checking = true;
            SetActionButtonsEnabled(false);

            ThreadPool.QueueUserWorkItem(delegate
            {
                OperationOutcome outcome = null;
                try
                {
                    outcome = _engine.OpenCodex();
                }
                catch (Exception exception)
                {
                    outcome = new OperationOutcome
                    {
                        Success = false,
                        Message = "Не удалось запустить Codex: " + exception.Message
                    };
                }

                try
                {
                    BeginInvoke(new Action(delegate
                    {
                        _checking = false;
                        SetActionButtonsEnabled(true);
                        if (outcome != null && outcome.Success)
                        {
                            ShowBalloon("Happ Proxy Guard", outcome.Message, ToolTipIcon.Info);
                            BeginCheck(false);
                        }
                        else
                        {
                            MessageBox.Show(
                                this,
                                outcome == null ? "Не удалось запустить Codex." : outcome.Message,
                                "Happ Proxy Guard",
                                MessageBoxButtons.OK,
                                MessageBoxIcon.Warning
                            );
                        }
                    }));
                }
                catch
                {
                }
            });
        }

        private void SetActionButtonsEnabled(bool enabled)
        {
            _btnCheck.Enabled = enabled;
            _btnRepair.Enabled = enabled;
            _btnOpenCodex.Enabled = enabled;
        }

        private void SetAutoFix(bool value)
        {
            _settings.AutoFix = value;
            _engine.AutoFix = value;
            _settings.Save();
            Logger.Write("Автокоррекция системного прокси: " + (value ? "вкл" : "выкл"));
            SyncToggles();
            UpdateTrayMenu();
            BeginCheck(false);
        }

        private void SetAutoStart(bool value)
        {
            try
            {
                AutostartManager.SetEnabled(value);
                Logger.Write("Автозапуск: " + (value ? "вкл" : "выкл"));
            }
            catch (Exception exception)
            {
                Logger.Write("ERROR автозапуск: " + exception.Message);
                MessageBox.Show(
                    this,
                    "Не удалось изменить автозапуск: " + exception.Message,
                    "Happ Proxy Guard",
                    MessageBoxButtons.OK,
                    MessageBoxIcon.Warning
                );
            }
            SyncToggles();
            UpdateTrayMenu();
        }

        private void SetAutoHeal(bool value)
        {
            _settings.AutoHealHapp = value;
            _engine.AutoHealHapp = value;
            _settings.Save();
            Logger.Write("Автоподъём Happ: " + (value ? "вкл" : "выкл"));
            SyncToggles();
            UpdateTrayMenu();
            BeginCheck(false);
        }

        private void OnCheckClick(object sender, EventArgs e)
        {
            BeginCheck(true);
        }

        private void OnRepairClick(object sender, EventArgs e)
        {
            BeginRepair();
        }

        private void OnCodexClick(object sender, EventArgs e)
        {
            BeginOpenCodex();
        }

        private void OnLogClick(object sender, EventArgs e)
        {
            OpenLog();
        }

        private void OnHelpClick(object sender, EventArgs e)
        {
            OpenHelp();
        }

        private void OpenLog()
        {
            try
            {
                if (!File.Exists(Logger.LogFile))
                {
                    Logger.Write("Журнал создан");
                }
                Process.Start(new ProcessStartInfo("notepad.exe", "\"" + Logger.LogFile + "\"") { UseShellExecute = false });
            }
            catch (Exception exception)
            {
                Logger.Write("ERROR открыть журнал: " + exception.Message);
            }
        }

        private void OpenHelp()
        {
            try
            {
                string local = Path.Combine(AppDomain.CurrentDomain.BaseDirectory, "docs", "TROUBLESHOOTING.md");
                if (File.Exists(local))
                {
                    Process.Start(new ProcessStartInfo(local) { UseShellExecute = true });
                }
                else
                {
                    Process.Start(new ProcessStartInfo(HelpUrl) { UseShellExecute = true });
                }
            }
            catch
            {
            }
        }

        private void ShowFromTray()
        {
            if (_exiting) return;
            _allowVisible = true;
            Show();
            if (WindowState == FormWindowState.Minimized)
            {
                WindowState = FormWindowState.Normal;
            }
            Activate();
            BringToFront();
        }

        private void HideToTray()
        {
            _allowVisible = false;
            Hide();
            if (!_balloonShownForHide)
            {
                _balloonShownForHide = true;
                ShowBalloon(
                    "Happ Proxy Guard",
                    "Сторож свёрнут в трей. Правый клик по иконке — меню.",
                    ToolTipIcon.Info
                );
            }
        }

        private void ShowBalloon(string title, string message, ToolTipIcon icon)
        {
            try
            {
                if (_tray == null || !_tray.Visible) return;
                if (message == null) message = "";
                if (message.Length > 240) message = message.Substring(0, 237) + "...";
                _tray.ShowBalloonTip(3500, title, message, icon);
            }
            catch
            {
            }
        }

        private void ExitApp()
        {
            if (_exiting) return;
            _exiting = true;
            try
            {
                if (_timer != null) _timer.Stop();
            }
            catch
            {
            }
            Close();
        }

        protected override void OnFormClosing(FormClosingEventArgs e)
        {
            if (!_exiting && e.CloseReason == CloseReason.UserClosing && _settings.MinimizeToTray)
            {
                e.Cancel = true;
                HideToTray();
                return;
            }
            base.OnFormClosing(e);
        }

        protected override void OnFormClosed(FormClosedEventArgs e)
        {
            _exiting = true;
            try
            {
                if (_timer != null)
                {
                    _timer.Stop();
                    _timer.Dispose();
                }
            }
            catch
            {
            }
            try
            {
                if (_stopEvent != null) _stopEvent.Set();
            }
            catch
            {
            }
            try
            {
                if (_tray != null)
                {
                    _tray.Visible = false;
                    _tray.Dispose();
                }
            }
            catch
            {
            }
            try
            {
                if (_iconOk != null) _iconOk.Dispose();
                if (_iconWarn != null) _iconWarn.Dispose();
                if (_iconError != null) _iconError.Dispose();
            }
            catch
            {
            }
            try
            {
                if (_trayMenu != null) _trayMenu.Dispose();
            }
            catch
            {
            }
            try
            {
                if (_showThread != null) _showThread.Join(500);
            }
            catch
            {
            }
            try
            {
                if (_stopEvent != null) _stopEvent.Dispose();
                if (_showEvent != null) _showEvent.Dispose();
            }
            catch
            {
            }
            Logger.Write("=== Happ Proxy Guard остановлен ===");
            base.OnFormClosed(e);
        }

        protected override void OnKeyDown(KeyEventArgs e)
        {
            if (e.KeyCode == Keys.F5)
            {
                BeginCheck(true);
                e.Handled = true;
                return;
            }
            if (e.KeyCode == Keys.F8)
            {
                BeginRepair();
                e.Handled = true;
                return;
            }
            base.OnKeyDown(e);
        }
    }
}
