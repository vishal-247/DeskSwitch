using System;
using System.Drawing;
using System.Windows.Forms;

namespace DeskSwitch
{
    internal sealed class SettingsForm : Form
    {
        private CheckBox _enabledCheckBox;
        private TrackBar _thresholdTrackBar;
        private NumericUpDown _thresholdNumeric;
        private RadioButton _naturalRadio;
        private RadioButton _directionalRadio;
        private CheckBox _verticalCheckBox;
        private Button _resetButton;
        private Button _saveButton;
        private Button _cancelButton;
        private Icon _windowIcon;
        private bool _syncingThreshold;

        public AppSettings ResultSettings { get; private set; }

        public SettingsForm(AppSettings currentSettings)
        {
            ResultSettings = currentSettings.Clone();
            InitializeComponents();
            LoadValues(ResultSettings);
        }

        private void InitializeComponents()
        {
            Text = "DeskSwitch Settings";
            FormBorderStyle = FormBorderStyle.FixedDialog;
            MaximizeBox = false;
            MinimizeBox = false;
            StartPosition = FormStartPosition.CenterScreen;
            ShowInTaskbar = true;
            AutoScaleMode = AutoScaleMode.Font;
            Font = new Font("Segoe UI", 9.5f, FontStyle.Regular);
            BackColor = Color.FromArgb(248, 249, 251);
            ClientSize = new Size(470, 456);

            _windowIcon = IconFactory.CreateTrayIcon(true);
            Icon = _windowIcon;

            // Header panel
            Panel header = new Panel();
            header.Dock = DockStyle.Top;
            header.Height = 64;
            header.BackColor = Color.White;

            Label titleLabel = new Label();
            titleLabel.Text = "DeskSwitch";
            titleLabel.Font = new Font("Segoe UI", 14f, FontStyle.Bold);
            titleLabel.ForeColor = Color.FromArgb(24, 28, 34);
            titleLabel.Location = new Point(20, 10);
            titleLabel.AutoSize = true;

            Label subtitleLabel = new Label();
            subtitleLabel.Text = "Switch Windows virtual desktops by middle-button dragging";
            subtitleLabel.Font = new Font("Segoe UI", 8.75f, FontStyle.Regular);
            subtitleLabel.ForeColor = Color.FromArgb(98, 106, 118);
            subtitleLabel.Location = new Point(21, 37);
            subtitleLabel.AutoSize = true;

            Panel headerBorder = new Panel();
            headerBorder.Dock = DockStyle.Bottom;
            headerBorder.Height = 1;
            headerBorder.BackColor = Color.FromArgb(228, 232, 238);

            header.Controls.Add(titleLabel);
            header.Controls.Add(subtitleLabel);
            header.Controls.Add(headerBorder);

            // Enable toggle
            _enabledCheckBox = new CheckBox();
            _enabledCheckBox.Text = "Enable middle-button desktop switching";
            _enabledCheckBox.Font = new Font("Segoe UI", 9.5f, FontStyle.Bold);
            _enabledCheckBox.ForeColor = Color.FromArgb(24, 28, 34);
            _enabledCheckBox.Location = new Point(22, 82);
            _enabledCheckBox.AutoSize = true;

            // Threshold group
            GroupBox thresholdGroup = new GroupBox();
            thresholdGroup.Text = "Drag Threshold";
            thresholdGroup.ForeColor = Color.FromArgb(40, 46, 56);
            thresholdGroup.Location = new Point(20, 116);
            thresholdGroup.Size = new Size(430, 86);

            _thresholdTrackBar = new TrackBar();
            _thresholdTrackBar.Minimum = AppSettings.MinThresholdPx;
            _thresholdTrackBar.Maximum = AppSettings.MaxThresholdPx;
            _thresholdTrackBar.TickFrequency = 20;
            _thresholdTrackBar.SmallChange = 5;
            _thresholdTrackBar.LargeChange = 20;
            _thresholdTrackBar.Location = new Point(12, 24);
            _thresholdTrackBar.Size = new Size(314, 36);
            _thresholdTrackBar.ValueChanged += OnTrackBarValueChanged;

            _thresholdNumeric = new NumericUpDown();
            _thresholdNumeric.Minimum = AppSettings.MinThresholdPx;
            _thresholdNumeric.Maximum = AppSettings.MaxThresholdPx;
            _thresholdNumeric.Increment = 5;
            _thresholdNumeric.Location = new Point(334, 26);
            _thresholdNumeric.Size = new Size(60, 25);
            _thresholdNumeric.ValueChanged += OnNumericValueChanged;

            Label pxLabel = new Label();
            pxLabel.Text = "px";
            pxLabel.ForeColor = Color.FromArgb(90, 98, 110);
            pxLabel.Location = new Point(398, 29);
            pxLabel.AutoSize = true;

            Label thresholdHint = new Label();
            thresholdHint.Text = "Lower values trigger faster; higher values prevent accidental drags.";
            thresholdHint.Font = new Font("Segoe UI", 8.25f, FontStyle.Regular);
            thresholdHint.ForeColor = Color.FromArgb(105, 112, 124);
            thresholdHint.Location = new Point(14, 58);
            thresholdHint.AutoSize = true;

            thresholdGroup.Controls.Add(_thresholdTrackBar);
            thresholdGroup.Controls.Add(_thresholdNumeric);
            thresholdGroup.Controls.Add(pxLabel);
            thresholdGroup.Controls.Add(thresholdHint);

            // Direction group
            GroupBox directionGroup = new GroupBox();
            directionGroup.Text = "Drag Direction";
            directionGroup.ForeColor = Color.FromArgb(40, 46, 56);
            directionGroup.Location = new Point(20, 212);
            directionGroup.Size = new Size(430, 102);

            _naturalRadio = new RadioButton();
            _naturalRadio.Text = "Swipe / Natural (like trackpad)";
            _naturalRadio.Font = new Font("Segoe UI", 9.0f, FontStyle.Bold);
            _naturalRadio.Location = new Point(14, 22);
            _naturalRadio.AutoSize = true;

            Label naturalDesc = new Label();
            naturalDesc.Text = "Drag left \u2192 right desktop, drag right \u2192 left desktop";
            naturalDesc.Font = new Font("Segoe UI", 8.25f, FontStyle.Regular);
            naturalDesc.ForeColor = Color.FromArgb(105, 112, 124);
            naturalDesc.Location = new Point(32, 42);
            naturalDesc.AutoSize = true;

            _directionalRadio = new RadioButton();
            _directionalRadio.Text = "Directional";
            _directionalRadio.Font = new Font("Segoe UI", 9.0f, FontStyle.Bold);
            _directionalRadio.Location = new Point(14, 62);
            _directionalRadio.AutoSize = true;

            Label directionalDesc = new Label();
            directionalDesc.Text = "Drag left \u2192 left desktop, drag right \u2192 right desktop";
            directionalDesc.Font = new Font("Segoe UI", 8.25f, FontStyle.Regular);
            directionalDesc.ForeColor = Color.FromArgb(105, 112, 124);
            directionalDesc.Location = new Point(32, 81);
            directionalDesc.AutoSize = true;

            directionGroup.Controls.Add(_naturalRadio);
            directionGroup.Controls.Add(naturalDesc);
            directionGroup.Controls.Add(_directionalRadio);
            directionGroup.Controls.Add(directionalDesc);

            // Vertical gestures group
            GroupBox verticalGroup = new GroupBox();
            verticalGroup.Text = "Vertical Gestures";
            verticalGroup.ForeColor = Color.FromArgb(40, 46, 56);
            verticalGroup.Location = new Point(20, 324);
            verticalGroup.Size = new Size(430, 72);

            _verticalCheckBox = new CheckBox();
            _verticalCheckBox.Text = "Enable up/down middle-button gestures";
            _verticalCheckBox.Font = new Font("Segoe UI", 9.0f, FontStyle.Bold);
            _verticalCheckBox.Location = new Point(14, 22);
            _verticalCheckBox.AutoSize = true;

            Label verticalDesc = new Label();
            verticalDesc.Text = "Drag up \u2192 Task View (Win + Tab), drag down \u2192 Show Desktop (Win + D)";
            verticalDesc.Font = new Font("Segoe UI", 8.25f, FontStyle.Regular);
            verticalDesc.ForeColor = Color.FromArgb(105, 112, 124);
            verticalDesc.Location = new Point(32, 44);
            verticalDesc.AutoSize = true;

            verticalGroup.Controls.Add(_verticalCheckBox);
            verticalGroup.Controls.Add(verticalDesc);

            // Footer buttons
            _resetButton = new Button();
            _resetButton.Text = "Reset Defaults";
            _resetButton.Location = new Point(20, 410);
            _resetButton.Size = new Size(108, 30);
            _resetButton.UseVisualStyleBackColor = true;
            _resetButton.Click += OnResetClick;

            _saveButton = new Button();
            _saveButton.Text = "Save";
            _saveButton.Location = new Point(280, 410);
            _saveButton.Size = new Size(80, 30);
            _saveButton.BackColor = Color.FromArgb(0, 120, 212);
            _saveButton.ForeColor = Color.White;
            _saveButton.FlatStyle = FlatStyle.Flat;
            _saveButton.FlatAppearance.BorderSize = 0;
            _saveButton.Click += OnSaveClick;

            _cancelButton = new Button();
            _cancelButton.Text = "Cancel";
            _cancelButton.DialogResult = DialogResult.Cancel;
            _cancelButton.Location = new Point(370, 410);
            _cancelButton.Size = new Size(80, 30);
            _cancelButton.UseVisualStyleBackColor = true;

            AcceptButton = _saveButton;
            CancelButton = _cancelButton;

            Controls.Add(header);
            Controls.Add(_enabledCheckBox);
            Controls.Add(thresholdGroup);
            Controls.Add(directionGroup);
            Controls.Add(verticalGroup);
            Controls.Add(_resetButton);
            Controls.Add(_saveButton);
            Controls.Add(_cancelButton);
        }

        private void LoadValues(AppSettings settings)
        {
            _enabledCheckBox.Checked = settings.Enabled;
            SetThresholdValue(settings.DragThresholdPx);
            if (settings.NaturalDirection)
                _naturalRadio.Checked = true;
            else
                _directionalRadio.Checked = true;
            _verticalCheckBox.Checked = settings.EnableVerticalGestures;
        }

        private void SetThresholdValue(int value)
        {
            if (value < AppSettings.MinThresholdPx)
                value = AppSettings.MinThresholdPx;
            if (value > AppSettings.MaxThresholdPx)
                value = AppSettings.MaxThresholdPx;

            _syncingThreshold = true;
            _thresholdTrackBar.Value = value;
            _thresholdNumeric.Value = value;
            _syncingThreshold = false;
        }

        private void OnTrackBarValueChanged(object sender, EventArgs e)
        {
            if (_syncingThreshold)
                return;
            SetThresholdValue(_thresholdTrackBar.Value);
        }

        private void OnNumericValueChanged(object sender, EventArgs e)
        {
            if (_syncingThreshold)
                return;
            SetThresholdValue((int)_thresholdNumeric.Value);
        }

        private void OnResetClick(object sender, EventArgs e)
        {
            LoadValues(new AppSettings());
        }

        private void OnSaveClick(object sender, EventArgs e)
        {
            ResultSettings = new AppSettings();
            ResultSettings.Enabled = _enabledCheckBox.Checked;
            ResultSettings.DragThresholdPx = (int)_thresholdNumeric.Value;
            ResultSettings.NaturalDirection = _naturalRadio.Checked;
            ResultSettings.EnableVerticalGestures = _verticalCheckBox.Checked;
            ResultSettings.Clamp();

            DialogResult = DialogResult.OK;
            Close();
        }

        protected override void Dispose(bool disposing)
        {
            if (disposing && _windowIcon != null)
            {
                _windowIcon.Dispose();
                _windowIcon = null;
            }
            base.Dispose(disposing);
        }
    }
}
