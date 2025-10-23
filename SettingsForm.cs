using System;
using System.Drawing;
using System.Windows.Forms;
using System.Runtime.InteropServices;
using System.IO;
using System.Reflection;

namespace CrosshairOverlay
{
    public class SettingsForm : Form
    {
        private CrosshairConfig config;
        private OverlayForm overlay;
        private NotifyIcon trayIcon;
        
        private TrackBar topBarSlider;
        private TrackBar verticalSlider;
        private TrackBar thicknessSlider;
        private TrackBar gapSlider;
        private TrackBar opacitySlider;
        private Button colorButton;
        private CheckBox outlineCheckbox;

        [DllImport("user32.dll")]
        private static extern bool RegisterHotKey(IntPtr hWnd, int id, int fsModifiers, int vk);

        [DllImport("user32.dll")]
        private static extern bool UnregisterHotKey(IntPtr hWnd, int id);

        private const int HOTKEY_ID = 1;
        private const int VK_F10 = 0x79;

        public SettingsForm()
        {
            config = CrosshairConfig.Load();
            InitializeUI();
            InitializeTray();
            
            overlay = new OverlayForm(config);
            overlay.Show();

            RegisterHotKey(this.Handle, HOTKEY_ID, 0, VK_F10);
        }

        private void InitializeUI()
        {
            this.Text = "Crosshair Overlay Settings";
            this.Size = new Size(400, 500);
            this.FormBorderStyle = FormBorderStyle.FixedDialog;
            this.MaximizeBox = false;
            this.StartPosition = FormStartPosition.CenterScreen;
            this.ShowInTaskbar = false;

            int yPos = 20;
            int spacing = 60;

            AddSlider("Top Bar Width:", ref topBarSlider, config.TopBarWidth, 4, 40, ref yPos, spacing);
            AddSlider("Vertical Height:", ref verticalSlider, config.VerticalLineHeight, 4, 40, ref yPos, spacing);
            AddSlider("Thickness:", ref thicknessSlider, config.Thickness, 1, 5, ref yPos, spacing);
            AddSlider("Center Gap:", ref gapSlider, config.CenterGap, 0, 10, ref yPos, spacing);
            AddSlider("Opacity:", ref opacitySlider, config.Opacity, 50, 255, ref yPos, spacing);

            colorButton = new Button
            {
                Text = "Choose Color",
                Location = new Point(20, yPos),
                Size = new Size(150, 30),
                BackColor = config.GetColor()
            };
            colorButton.Click += ColorButton_Click;
            this.Controls.Add(colorButton);
            yPos += 40;

            outlineCheckbox = new CheckBox
            {
                Text = "Enable Outline",
                Location = new Point(20, yPos),
                Checked = config.OutlineEnabled,
                AutoSize = true
            };
            outlineCheckbox.CheckedChanged += (s, e) => { config.OutlineEnabled = outlineCheckbox.Checked; UpdateOverlay(); };
            this.Controls.Add(outlineCheckbox);
            yPos += 40;

            Button applyButton = new Button
            {
                Text = "Apply & Minimize to Tray",
                Location = new Point(20, yPos),
                Size = new Size(350, 40)
            };
            applyButton.Click += (s, e) => { SaveAndMinimize(); };
            this.Controls.Add(applyButton);
            yPos += 50;

            Label hotkeyLabel = new Label
            {
                Text = "Press F10 to toggle crosshair on/off",
                Location = new Point(20, yPos),
                AutoSize = true,
                Font = new Font(this.Font, FontStyle.Italic)
            };
            this.Controls.Add(hotkeyLabel);

            this.FormClosing += SettingsForm_FormClosing;
        }

        private void AddSlider(string label, ref TrackBar slider, int value, int min, int max, ref int yPos, int spacing)
        {
            Label lbl = new Label
            {
                Text = $"{label} {value}",
                Location = new Point(20, yPos),
                AutoSize = true
            };
            this.Controls.Add(lbl);

            TrackBar localSlider = new TrackBar
            {
                Location = new Point(20, yPos + 20),
                Size = new Size(350, 45),
                Minimum = min,
                Maximum = max,
                Value = value,
                TickFrequency = (max - min) / 10
            };
            
            localSlider.ValueChanged += (s, e) =>
            {
                lbl.Text = $"{label} {localSlider.Value}";
                UpdateConfigFromSliders();
                UpdateOverlay();
            };
            
            slider = localSlider;
            this.Controls.Add(slider);
            yPos += spacing;
        }

        private void ColorButton_Click(object sender, EventArgs e)
        {
            using (ColorDialog dialog = new ColorDialog())
            {
                dialog.Color = Color.FromArgb(config.ColorR, config.ColorG, config.ColorB);
                if (dialog.ShowDialog() == DialogResult.OK)
                {
                    config.ColorR = dialog.Color.R;
                    config.ColorG = dialog.Color.G;
                    config.ColorB = dialog.Color.B;
                    colorButton.BackColor = dialog.Color;
                    UpdateOverlay();
                }
            }
        }

        private void UpdateConfigFromSliders()
        {
            config.TopBarWidth = topBarSlider.Value;
            config.VerticalLineHeight = verticalSlider.Value;
            config.Thickness = thicknessSlider.Value;
            config.CenterGap = gapSlider.Value;
            config.Opacity = opacitySlider.Value;
        }

        private void UpdateOverlay()
        {
            overlay?.UpdateConfig(config);
        }

        private void SaveAndMinimize()
        {
            config.Save();
            this.WindowState = FormWindowState.Minimized;
            this.Hide();
        }

        private void InitializeTray()
        {
            Icon trayIconImage;
            try
            {
                string base64Icon = "AAABAAEAEBAAAAEAIABoBAAAFgAAACgAAAAQAAAAIAAAAAEAIAAAAAAAAAQAAAAAAAAAAAAAAAAAAAAAAAAAAAAAAAAAAAAAAAAAAAAAAAAAAAAAAAAAAAAAAAAAAAAAAAAAAAAAAAAAAAAAAAAAAAAAAAAAAAAAAAAAAAAAAAAAAAAAAAAAAAAAAAAAAAAAAAAAAAAAAAAAAAAAAAAAAAAAAAAAAAAAAAAAAAAAAAAAAAAAAAAAAAAAAAAAAAAAAAAAAAAAAAAAAAAAAAAAAAAAAAAAAAAAAAAAAAAAAAAAAAAAAAAAAAAAAAAAAAAAAAAAAAAAAAAAAAAAAAAAAAAAAAAAAAAAAAAAAAAAAAAAAAAAAAAAAAAAAAAAAAAAAAAAAAAAAAAAAAAAAAAAAAAAAAAAAAAAAAAAAAAAAAAAAAAAAAAAAAAAAAAAAAAAAAAAAAAAAAAAAAAAAAAAAAAAAAAAAAAAAAAAAAAAAAAAAAAAAAAAAAAAAAAAAAAAAAAAAAAAAAAAAAAAAAAAAAAAAAAAAAAAAAAA/wD/AP8A/wAAAAAAAAAAAAAAAAAAAAAAAAAAAAAAAAAAAAAAAAAAAAAAAAAAAAAAAAAAAAAAAAAAAAAAAAAAAP8A/wD/AP8AAAAAAAAAAAAAAAAAAAAAAAAAAAAAAAAAAAAAAAAAAAAAAAAAAAAAAAAAAAAAAAAAAAAAAAAAAAD/AP8A/wD/AAAAAAAAAAAAAAAAAAAAAAAAAAAAAAAAAAAAAAAAAAAAAAAAAAAAAAAAAAAAAAAAAP8A/wD/AP8A/wD/AP8A/wD/AP8A/wD/AAAAAAAAAAAAAAAAAAAAAAAAAAAAAAAAAAAAAAAAAAAAAAAAAAAAAAAAAAAAAAAAAAAAAAAAAAAAAAAAAAAAAAAAAAAAAAAAAAAAAAAAAAAAAAAAAAAAAAAAAAAAAAAAAAAAAAAAAAAAAAAAAAAAAAAAAAAAAAAAAAAAAAAAAAAAAAAAAAAAAAAAAAAAAAAAAAAAAAAAAAAAAAAAAAAAAAAAAAAAAAAAAAAAAAAAAAAAAAAAAAAAAAAAAAAAAAAAAAAAAAAAAAAAAAAAAAAAAAAAAAAAAAAAAAAAAAAAAAAAAAAAAAAAAAAAAAAAAAAAAAAAAAAAAAAAAAAAAAAAAAAAAAAAAAAAAAAAAAAAAAAAAAAAAAAAAAAAAAAAAAAAAAAAAAAAAAAAAAAAAAAAAAAAAAAAAAAAAAAAAAAAAAAAAAAAAAAAAAAAAAAAAAAAAAAAAAAAAAAAAAAAAAAAAAAAAAAAAAAAAAAAAAAAAAAAAAAAAAAAAAAAAAAAAAAAAAAAAAAAAAAAAAAAAAAAAAAAAAAAAAAAAAAAAAAAAAAAAAAAAAAAAAAAAAAAAAAAAAAAAAAAAAAAAAAAAAAAAAAAAAAAAAAAAAAAAAAAAAAAAAAA//8AAP//AAD//wAA//8AAP//AAD+fwAA/n8AAP5/AAD4HwAA//8AAP//AAD//wAA//8AAP//AAD//wAA//8AAA==";
                byte[] iconBytes = Convert.FromBase64String(base64Icon);
                using (MemoryStream ms = new MemoryStream(iconBytes))
                {
                    trayIconImage = new Icon(ms);
                }
            }
            catch
            {
                trayIconImage = SystemIcons.Application;
            }

            trayIcon = new NotifyIcon
            {
                Icon = trayIconImage,
                Visible = true,
                Text = "Crosshair Overlay"
            };

            ContextMenuStrip menu = new ContextMenuStrip();
            menu.Items.Add("Show Settings", null, (s, e) => { this.Show(); this.WindowState = FormWindowState.Normal; });
            menu.Items.Add("Exit", null, (s, e) => { Application.Exit(); });
            trayIcon.ContextMenuStrip = menu;

            trayIcon.DoubleClick += (s, e) => { this.Show(); this.WindowState = FormWindowState.Normal; };
        }

        private void SettingsForm_FormClosing(object sender, FormClosingEventArgs e)
        {
            if (e.CloseReason == CloseReason.UserClosing)
            {
                e.Cancel = true;
                SaveAndMinimize();
            }
        }

        protected override void WndProc(ref Message m)
        {
            if (m.Msg == 0x0312 && m.WParam.ToInt32() == HOTKEY_ID)
            {
                overlay?.ToggleVisibility();
            }
            base.WndProc(ref m);
        }

        protected override void OnFormClosed(FormClosedEventArgs e)
        {
            UnregisterHotKey(this.Handle, HOTKEY_ID);
            trayIcon?.Dispose();
            overlay?.Close();
            base.OnFormClosed(e);
        }
    }
}