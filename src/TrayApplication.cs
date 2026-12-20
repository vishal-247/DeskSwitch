using System;
using System.Drawing;
using System.Threading;
using System.Windows.Forms;

namespace DeskSwitch
{
    internal sealed class TrayApplication : ApplicationContext
    {
        private readonly AppSettings _settings;
        private readonly MouseHook _mouseHook;
        private readonly NotifyIcon _notifyIcon;
        private readonly ToolStripMenuItem _statusMenuItem;
        private readonly ToolStripMenuItem _enabledMenuItem;
        private readonly Icon _activeIcon;
        private readonly Icon _pausedIcon;
        private SettingsForm _openSettingsForm;

        public TrayApplication()
        {
            _settings = AppSettings.Load();
            _activeIcon = IconFactory.CreateTrayIcon(true);
            _pausedIcon = IconFactory.CreateTrayIcon(false);

            SynchronizationContext uiContext = SynchronizationContext.Current;
            if (uiContext == null)
            {
                uiContext = new WindowsFormsSynchronizationContext();
                SynchronizationContext.SetSynchronizationContext(uiContext);
            }

            _mouseHook = new MouseHook(uiContext);
            _mouseHook.ApplySettings(_settings);
            _mouseHook.Install();

            ContextMenuStrip menu = new ContextMenuStrip();

            _statusMenuItem = new ToolStripMenuItem();
            _statusMenuItem.Enabled = false;

            _enabledMenuItem = new ToolStripMenuItem("Enabled");
            _enabledMenuItem.CheckOnClick = false;
            _enabledMenuItem.Click += OnToggleEnabled;

            ToolStripMenuItem settingsMenuItem = new ToolStripMenuItem("Settings...");
            settingsMenuItem.Click += OnOpenSettings;

            ToolStripMenuItem exitMenuItem = new ToolStripMenuItem("Exit");
            exitMenuItem.Click += OnExit;

            menu.Items.Add(_statusMenuItem);
            menu.Items.Add(new ToolStripSeparator());
            menu.Items.Add(_enabledMenuItem);
            menu.Items.Add(settingsMenuItem);
            menu.Items.Add(new ToolStripSeparator());
            menu.Items.Add(exitMenuItem);

            _notifyIcon = new NotifyIcon();
            _notifyIcon.ContextMenuStrip = menu;
            _notifyIcon.Visible = true;
            _notifyIcon.DoubleClick += OnOpenSettings;

            UpdateTrayState();
        }

        private void UpdateTrayState()
        {
            bool enabled = _settings.Enabled;
            _notifyIcon.Icon = enabled ? _activeIcon : _pausedIcon;
            _notifyIcon.Text = enabled
                ? "DeskSwitch \u2014 Active (Middle-drag to switch)"
                : "DeskSwitch \u2014 Paused";
            _statusMenuItem.Text = enabled ? "DeskSwitch \u2014 Active" : "DeskSwitch \u2014 Paused";
            _enabledMenuItem.Checked = enabled;
        }

        private void OnToggleEnabled(object sender, EventArgs e)
        {
            _settings.Enabled = !_settings.Enabled;
            _mouseHook.ApplySettings(_settings);
            SaveSettingsSafely();
            UpdateTrayState();
        }

        private void OnOpenSettings(object sender, EventArgs e)
        {
            if (_openSettingsForm != null && !_openSettingsForm.IsDisposed)
            {
                _openSettingsForm.WindowState = FormWindowState.Normal;
                _openSettingsForm.Activate();
                return;
            }

            using (SettingsForm form = new SettingsForm(_settings))
            {
                _openSettingsForm = form;
                try
                {
                    if (form.ShowDialog() == DialogResult.OK)
                    {
                        _settings.Enabled = form.ResultSettings.Enabled;
                        _settings.DragThresholdPx = form.ResultSettings.DragThresholdPx;
                        _settings.NaturalDirection = form.ResultSettings.NaturalDirection;
                        _settings.EnableVerticalGestures = form.ResultSettings.EnableVerticalGestures;
                        _settings.Clamp();

                        _mouseHook.ApplySettings(_settings);
                        SaveSettingsSafely();
                        UpdateTrayState();
                    }
                }
                finally
                {
                    _openSettingsForm = null;
                }
            }
        }

        private void SaveSettingsSafely()
        {
            try
            {
                _settings.Save();
            }
            catch (Exception ex)
            {
                MessageBox.Show(
                    "Could not save settings:\n" + ex.Message,
                    "DeskSwitch",
                    MessageBoxButtons.OK,
                    MessageBoxIcon.Warning);
            }
        }

        private void OnExit(object sender, EventArgs e)
        {
            ExitThread();
        }

        protected override void ExitThreadCore()
        {
            if (_openSettingsForm != null && !_openSettingsForm.IsDisposed)
                _openSettingsForm.Close();

            _notifyIcon.Visible = false;
            _mouseHook.Dispose();
            _notifyIcon.Dispose();
            _activeIcon.Dispose();
            _pausedIcon.Dispose();

            base.ExitThreadCore();
        }
    }
}
