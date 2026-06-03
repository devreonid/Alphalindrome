using System;
using System.Linq;
using System.Windows;
using System.Windows.Media;
using Microsoft.Win32;
using System.Runtime.InteropServices;
using System.Windows.Interop;

namespace Alphalindrome
{
    public partial class MainWindow : Window
    {
        [DllImport("dwmapi.dll")]
        private static extern int DwmSetWindowAttribute(IntPtr hwnd, int attr, ref int attrValue, int attrSize);

        private const int DWMWA_USE_IMMERSIVE_DARK_MODE = 20;
        private const int DWMWA_SYSTEMBACKDROP_TYPE = 38;

        public MainWindow()
        {
            InitializeComponent();

            SystemEvents.UserPreferenceChanged += SystemEvents_UserPreferenceChanged;

        }

        private void SystemEvents_UserPreferenceChanged(object sender, UserPreferenceChangedEventArgs e)
        {
            if (e.Category == UserPreferenceCategory.General)
            {
                Dispatcher.Invoke(() => ApplyModernTheme());
            }
        }

        protected override void OnClosed(EventArgs e)
        {
            SystemEvents.UserPreferenceChanged -= SystemEvents_UserPreferenceChanged;
            base.OnClosed(e);
        }

        private SolidColorBrush GetColor(string hexCode)
        {
            return new SolidColorBrush((Color)ColorConverter.ConvertFromString(hexCode));
        }

        protected override void OnSourceInitialized(EventArgs e)
        {
            base.OnSourceInitialized(e);

            IntPtr windowHandle = new WindowInteropHelper(this).Handle;

            if (IsWindows11OrNewer())
            {
                HwndSource mainWindowSrc = HwndSource.FromHwnd(windowHandle);
                if (mainWindowSrc != null && mainWindowSrc.CompositionTarget != null)
                {
                    mainWindowSrc.CompositionTarget.BackgroundColor = Colors.Transparent;
                }

                int backdropType = 2; // 2 = Mica, 3 = Acrylic
                DwmSetWindowAttribute(windowHandle, DWMWA_SYSTEMBACKDROP_TYPE, ref backdropType, Marshal.SizeOf(typeof(int)));
            }

            ApplyModernTheme();
        }

        private void ApplyModernTheme()
        {
            bool isLightMode = true;
            IntPtr windowHandle = new WindowInteropHelper(this).Handle;

            try
            {
                string registryKeyPath = @"Software\Microsoft\Windows\CurrentVersion\Themes\Personalize";
                using (RegistryKey key = Registry.CurrentUser.OpenSubKey(registryKeyPath))
                {
                    if (key != null && key.GetValue("AppsUseLightTheme") != null)
                    {
                        isLightMode = (int)key.GetValue("AppsUseLightTheme") == 1;
                    }
                }
            }
            catch { }

            if (IsWindows11OrNewer())
            {
                MainGrid.Background = Brushes.Transparent;
            }
            else
            {
                MainGrid.Background = isLightMode ? GetColor("#FAFAFA") : GetColor("#000000");
            }

            if (isLightMode)
            {
                // OS border/title bar Light Mode
                int isDark = 0;
                DwmSetWindowAttribute(windowHandle, DWMWA_USE_IMMERSIVE_DARK_MODE, ref isDark, Marshal.SizeOf(typeof(int)));

                CardBorder.Background = IsWindows11OrNewer() ? GetColor("#B3FFFFFF") : GetColor("#FFFFFF");
                CardBorder.BorderBrush = GetColor("#EAEAEA");

                TitleText.Foreground = GetColor("#000000");
                SubtitleText.Foreground = GetColor("#666666");

                InputContainer.Background = IsWindows11OrNewer() ? GetColor("#B3F0F0F0") : GetColor("#F0F0F0");
                InputContainer.BorderBrush = GetColor("#EAEAEA");
                InputTextBox.Foreground = GetColor("#000000");

                ActionBtn.Background = GetColor("#000000");
                ActionBtn.Foreground = GetColor("#FFFFFF");

                FooterTeam.Foreground = GetColor("#666666");
                FooterMembers.Foreground = GetColor("#999999");
            }
            else
            {
                // OS border/title bar Dark Mode
                int isDark = 1;
                DwmSetWindowAttribute(windowHandle, DWMWA_USE_IMMERSIVE_DARK_MODE, ref isDark, Marshal.SizeOf(typeof(int)));

                CardBorder.Background = IsWindows11OrNewer() ? GetColor("#B3111111") : GetColor("#111111");
                CardBorder.BorderBrush = GetColor("#333333");

                TitleText.Foreground = GetColor("#FFFFFF");
                SubtitleText.Foreground = GetColor("#A0A0A0");

                InputContainer.Background = IsWindows11OrNewer() ? GetColor("#B3050505") : GetColor("#050505");
                InputContainer.BorderBrush = GetColor("#222222");
                InputTextBox.Foreground = GetColor("#FFFFFF");

                ActionBtn.Background = GetColor("#FFFFFF");
                ActionBtn.Foreground = GetColor("#000000");

                FooterTeam.Foreground = GetColor("#888888");
                FooterMembers.Foreground = GetColor("#555555");
            }
        }

        private bool IsWindows11OrNewer()
        {
            return Environment.OSVersion.Version.Major >= 10 && Environment.OSVersion.Version.Build >= 22000;
        }

        private void CheckButton_Click(object sender, RoutedEventArgs e)
        {
            string rawInput = InputTextBox.Text;

            string cleanedString = new string(rawInput
                                    .Where(char.IsLetterOrDigit)
                                    .Select(char.ToLower)
                                    .ToArray());

            ResultContainer.Visibility = Visibility.Visible;

            if (string.IsNullOrEmpty(cleanedString))
            {
                ResultContainer.Background = GetColor("#FFF4E5");
                ResultTextBlock.Text = "Invalid input. Please enter letters or digits.";
                ResultTextBlock.Foreground = GetColor("#FF9800");
                return;
            }

            if (IsPalindrome(cleanedString))
            {
                ResultContainer.Background = GetColor("#E8F5E9");
                ResultTextBlock.Text = $"\"{rawInput}\" IS a Palindrome.";
                ResultTextBlock.Foreground = GetColor("#2E7D32");
            }
            else
            {
                ResultContainer.Background = GetColor("#FFEBEE");
                ResultTextBlock.Text = $"\"{rawInput}\" IS NOT a Palindrome.";
                ResultTextBlock.Foreground = GetColor("#C62828");
            }
        }

        private bool IsPalindrome(string text)
        {
            int left = 0;
            int right = text.Length - 1;

            while (left < right)
            {
                if (text[left] != text[right]) return false;
                left++;
                right--;
            }
            return true;
        }
    }
}