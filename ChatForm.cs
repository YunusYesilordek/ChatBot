using ChatBot.Services;
using DotNetEnv;
using System.Drawing.Drawing2D;

namespace ChatBot
{
    public partial class ChatForm : Form
    {
        private GeminiService? _geminiService;
        private List<ChatMessage> _conversationHistory;
        private bool _isProcessing = false;
        private Panel? _loadingPanel;

        public ChatForm()
        {
            InitializeComponent();
            _conversationHistory = new List<ChatMessage>();
            this.Load += ChatForm_Load;
        }

        private void ChatForm_Load(object? sender, EventArgs e)
        {
            SetupUI();
            ShowWelcomeMessage();
            InitializeGeminiService();
        }

        private void InitializeGeminiService()
        {
            try
            {
                var envPath = Path.Combine(AppContext.BaseDirectory, ".env");
                
                if (File.Exists(envPath))
                {
                    Env.Load(envPath);
                }
                else
                {
                    var devEnvPath = Path.Combine(Directory.GetCurrentDirectory(), ".env");
                    if (File.Exists(devEnvPath))
                    {
                        Env.Load(devEnvPath);
                    }
                }

                var apiKey = Environment.GetEnvironmentVariable("GEMINI_API_KEY");

                if (string.IsNullOrEmpty(apiKey) || apiKey == "your_api_key_here")
                {
                    UpdateStatus("⚠️ API Key eksik", Color.FromArgb(239, 68, 68));
                    MessageBox.Show(
                        "Gemini API Key bulunamadı!\n\n" +
                        "Lütfen aşağıdaki adımları takip edin:\n" +
                        "1. https://aistudio.google.com/app/apikey adresinden API key alın\n" +
                        "2. Proje klasöründeki .env dosyasını açın\n" +
                        "3. GEMINI_API_KEY=your_api_key_here satırındaki 'your_api_key_here' yerine API key'inizi yazın\n" +
                        "4. Uygulamayı yeniden başlatın",
                        "API Key Gerekli",
                        MessageBoxButtons.OK,
                        MessageBoxIcon.Warning
                    );
                    return;
                }

                _geminiService = new GeminiService(apiKey);
                UpdateStatus("● Bağlı", Color.FromArgb(34, 197, 94));
            }
            catch (Exception ex)
            {
                UpdateStatus("● Bağlantı Hatası", Color.FromArgb(239, 68, 68));
                MessageBox.Show($"Servis başlatılırken hata oluştu: {ex.Message}", "Hata", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        private void SetupUI()
        {
            btnSend.Enabled = false;
            UpdateSendButtonState();

            txtMessage.TextChanged += (s, e) => UpdateSendButtonState();

            // Hover efektleri - daha yumuşak geçişler
            btnSend.MouseEnter += (s, e) => { 
                if (btnSend.Enabled) 
                    btnSend.BackColor = Color.FromArgb(67, 56, 202); 
            };
            btnSend.MouseLeave += (s, e) => { 
                if (btnSend.Enabled) 
                    btnSend.BackColor = Color.FromArgb(79, 70, 229); 
            };
            
            btnNewChat.MouseEnter += (s, e) => btnNewChat.BackColor = Color.FromArgb(249, 250, 251);
            btnNewChat.MouseLeave += (s, e) => btnNewChat.BackColor = Color.White;

            // Input focus efekti
            txtMessage.Enter += (s, e) => { 
                inputWrapper.BackColor = Color.White;
                inputWrapper.BorderStyle = BorderStyle.None;
            };
            txtMessage.Leave += (s, e) => { 
                inputWrapper.BackColor = Color.FromArgb(249, 250, 251);
            };

            this.Resize += ChatForm_Resize;
            ChatForm_Resize(this, EventArgs.Empty);

            toolTip.SetToolTip(txtMessage, "Mesajınızı yazın (Enter: Gönder, Shift+Enter: Yeni satır)");
            toolTip.SetToolTip(btnSend, "Mesajı gönder");
            toolTip.SetToolTip(btnNewChat, "Yeni bir sohbet başlat");
            
            DoubleBuffered = true;
            panelMain.DoubleBuffered(true);
            panelChat.DoubleBuffered(true);
            panelHeader.DoubleBuffered(true);
            panelInput.DoubleBuffered(true);
            
            ApplyRoundedCorners();
            this.Shown += (s, e) => RelayoutMessages();
        }

        private void UpdateSendButtonState()
        {
            bool hasText = !string.IsNullOrWhiteSpace(txtMessage.Text);
            bool canSend = hasText && !_isProcessing;
            
            btnSend.Enabled = canSend;
            
            if (canSend)
            {
                btnSend.BackColor = Color.FromArgb(79, 70, 229);
                btnSend.ForeColor = Color.White;
                btnSend.Cursor = Cursors.Hand;
            }
            else
            {
                btnSend.BackColor = Color.FromArgb(226, 232, 240);
                btnSend.ForeColor = Color.FromArgb(148, 163, 184);
                btnSend.Cursor = Cursors.Default;
            }
        }

        private void ChatForm_Resize(object? sender, EventArgs e)
        {
            int buttonWidth = 120;
            int margin = 24;
            int gap = 12;
            
            inputWrapper.Width = panelInput.Width - buttonWidth - (margin * 2) - gap;
            inputWrapper.Left = margin;
            inputWrapper.Top = 20;
            inputWrapper.Height = 52;
            
            btnSend.Left = panelInput.Width - buttonWidth - margin;
            btnSend.Top = 20;
            btnSend.Width = buttonWidth;
            btnSend.Height = 52;
            
            lblStatus.Left = panelHeader.Width - lblStatus.Width - 24;
            btnNewChat.Left = panelHeader.Width - btnNewChat.Width - 24;
            
            ApplyRoundedCorners();
            RelayoutMessages();
        }

        private void ShowWelcomeMessage()
        {
            var welcomePanel = new Panel
            {
                Width = flowChat.ClientSize.Width - 48,
                AutoSize = true,
                Padding = new Padding(32, 24, 32, 24),
                BackColor = Color.FromArgb(248, 250, 252),
                Margin = new Padding(0, 0, 0, 16)
            };

            var iconLabel = new Label
            {
                AutoSize = true,
                Text = "💬",
                Font = new Font("Segoe UI", 32F),
                Margin = new Padding(0, 0, 0, 12)
            };

            var titleLabel = new Label
            {
                AutoSize = true,
                Text = "Gemini AI ChatBot'a Hoş Geldin!",
                Font = new Font("Segoe UI", 16F, FontStyle.Bold),
                ForeColor = Color.FromArgb(15, 23, 42),
                Margin = new Padding(0, 0, 0, 8)
            };

            var descLabel = new Label
            {
                AutoSize = true,
                MaximumSize = new Size(600, 0),
                Text = "Merhaba! Ben senin AI asistanınım. Sorularını sorabilir, bilgi alabilir veya sohbet edebilirsin. Hızlı ve net yanıtlar vermeye hazırım!",
                Font = new Font("Segoe UI", 11F),
                ForeColor = Color.FromArgb(71, 85, 105),
                Margin = new Padding(0, 0, 0, 16)
            };

            var tipsLabel = new Label
            {
                AutoSize = true,
                MaximumSize = new Size(600, 0),
                Text = "💡 İpucu: Enter ile mesaj gönderebilir, Shift+Enter ile yeni satır ekleyebilirsin.",
                Font = new Font("Segoe UI", 9.5F, FontStyle.Italic),
                ForeColor = Color.FromArgb(100, 116, 139)
            };

            welcomePanel.Controls.Add(iconLabel);
            welcomePanel.Controls.Add(titleLabel);
            welcomePanel.Controls.Add(descLabel);
            welcomePanel.Controls.Add(tipsLabel);

            // Manuel layout
            iconLabel.Location = new Point(32, 24);
            titleLabel.Location = new Point(32, iconLabel.Bottom + 12);
            descLabel.Location = new Point(32, titleLabel.Bottom + 8);
            tipsLabel.Location = new Point(32, descLabel.Bottom + 16);

            flowChat.Controls.Add(welcomePanel);
            ApplyRoundedCorners(welcomePanel, 16);
        }

        private async void btnSend_Click(object sender, EventArgs e)
        {
            await SendMessageAsync();
        }

        private async void txtMessage_KeyDown(object sender, KeyEventArgs e)
        {
            if (e.KeyCode == Keys.Enter && !e.Shift)
            {
                e.SuppressKeyPress = true;
                await SendMessageAsync();
            }
        }

        private async Task SendMessageAsync()
        {
            if (_geminiService == null)
            {
                MessageBox.Show("API servisi başlatılamadı. Lütfen API key'inizi kontrol edin.", "Hata", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }

            var message = txtMessage.Text.Trim();
            if (string.IsNullOrEmpty(message) || _isProcessing)
                return;

            _isProcessing = true;
            txtMessage.Clear();
            btnSend.Text = "⏳";
            UpdateSendButtonState();

            AppendMessage("Sen", message, true);
            _conversationHistory.Add(new ChatMessage("user", message));

            UpdateStatus("● Düşünüyor...", Color.FromArgb(251, 191, 36));
            ShowLoadingMessage();

            try
            {
                var response = await _geminiService.SendMessageAsync(message, _conversationHistory);
                
                RemoveLoadingMessage();
                _conversationHistory.Add(new ChatMessage("model", response));
                
                AppendMessage("Gemini AI", response, false);
                UpdateStatus("● Bağlı", Color.FromArgb(34, 197, 94));
            }
            catch (Exception ex)
            {
                RemoveLoadingMessage();
                AppendMessage("Hata", $"Bir hata oluştu: {ex.Message}", false, true);
                UpdateStatus("● Hata", Color.FromArgb(239, 68, 68));
            }
            finally
            {
                _isProcessing = false;
                btnSend.Text = "Gönder";
                UpdateSendButtonState();
            }
        }

        private void ShowLoadingMessage()
        {
            if (InvokeRequired)
            {
                Invoke(() => ShowLoadingMessage());
                return;
            }

            _loadingPanel = CreateMessageRow("Gemini AI", "Düşünüyor...", false, false, true);
            flowChat.Controls.Add(_loadingPanel);
            flowChat.ScrollControlIntoView(_loadingPanel);
        }

        private void RemoveLoadingMessage()
        {
            if (InvokeRequired)
            {
                Invoke(() => RemoveLoadingMessage());
                return;
            }

            if (_loadingPanel != null && flowChat.Controls.Contains(_loadingPanel))
                flowChat.Controls.Remove(_loadingPanel);
            _loadingPanel = null;
        }

        private void AppendMessage(string sender, string message, bool isUser, bool isError = false)
        {
            if (InvokeRequired)
            {
                BeginInvoke(() => AppendMessage(sender, message, isUser, isError));
                return;
            }

            var row = CreateMessageRow(sender, message, isUser, isError, false);
            flowChat.Controls.Add(row);
            flowChat.ScrollControlIntoView(row);
        }

        private void UpdateStatus(string status, Color color)
        {
            if (InvokeRequired)
            {
                BeginInvoke(() => UpdateStatus(status, color));
                return;
            }
            lblStatus.Text = status;
            lblStatus.ForeColor = color;
        }

        private void panelHeader_Paint(object? sender, PaintEventArgs e)
        {
            var rect = panelHeader.ClientRectangle;
            using var brush = new LinearGradientBrush(
                rect, 
                Color.FromArgb(79, 70, 229), 
                Color.FromArgb(99, 102, 241), 
                LinearGradientMode.Horizontal
            );
            e.Graphics.SmoothingMode = SmoothingMode.AntiAlias;
            e.Graphics.FillRectangle(brush, rect);
        }

        private void ApplyRoundedCorners(Control? control = null, int radius = 12)
        {
            if (control != null)
            {
                SetRoundedRegion(control, radius);
            }
            else
            {
                SetRoundedRegion(btnSend, 12);
                SetRoundedRegion(inputWrapper, 12);
                SetRoundedRegion(btnNewChat, 10);
            }
        }

        private void SetRoundedRegion(Control control, int radius)
        {
            if (control.Width <= 0 || control.Height <= 0) return;
            using var path = new GraphicsPath();
            int d = radius * 2;
            Rectangle r = new Rectangle(0, 0, control.Width, control.Height);
            path.AddArc(r.Left, r.Top, d, d, 180, 90);
            path.AddArc(r.Right - d, r.Top, d, d, 270, 90);
            path.AddArc(r.Right - d, r.Bottom - d, d, d, 0, 90);
            path.AddArc(r.Left, r.Bottom - d, d, d, 90, 90);
            path.CloseFigure();
            control.Region = new Region(path);
        }

        private Panel CreateMessageRow(string sender, string message, bool isUser, bool isError, bool isLoading)
        {
            var row = new Panel
            {
                Width = flowChat.ClientSize.Width - 48,
                AutoSize = true,
                Padding = new Padding(0, 8, 0, 8)
            };

            int maxBubbleWidth = Math.Min(700, row.Width - 100);

            var bubble = new Panel
            {
                AutoSize = true,
                AutoSizeMode = AutoSizeMode.GrowAndShrink,
                Padding = new Padding(20, 16, 20, 16),
                BackColor = isError ? Color.FromArgb(254, 242, 242) :
                             isUser ? Color.FromArgb(237, 233, 254) :
                                      Color.FromArgb(241, 245, 249),
                MaximumSize = new Size(maxBubbleWidth, 0),
                Tag = isUser
            };

            var lblSender = new Label
            {
                AutoSize = true,
                Text = sender,
                Font = new Font("Segoe UI", 10F, FontStyle.Bold),
                ForeColor = isUser ? Color.FromArgb(79, 70, 229) :
                           isError ? Color.FromArgb(239, 68, 68) :
                                     Color.FromArgb(71, 85, 105),
                Margin = new Padding(0, 0, 0, 6)
            };

            var lblText = new Label
            {
                AutoSize = true,
                MaximumSize = new Size(maxBubbleWidth - 40, 0),
                Text = message,
                Font = new Font("Segoe UI", 11F, isLoading ? FontStyle.Italic : FontStyle.Regular),
                ForeColor = isError ? Color.FromArgb(239, 68, 68) : Color.FromArgb(30, 41, 59),
                Margin = new Padding(0)
            };

            var lblTime = new Label
            {
                AutoSize = true,
                Text = DateTime.Now.ToString("HH:mm"),
                Font = new Font("Segoe UI", 9F),
                ForeColor = Color.FromArgb(148, 163, 184),
                Margin = new Padding(0, 8, 0, 0)
            };

            bubble.Controls.Add(lblSender);
            bubble.Controls.Add(lblText);
            bubble.Controls.Add(lblTime);

            lblSender.Location = new Point(20, 16);
            lblText.Location = new Point(20, lblSender.Bottom + 6);
            lblTime.Location = new Point(20, lblText.Bottom + 8);

            bubble.Left = isUser ? row.Width - bubble.Width - 20 : 20;
            row.Controls.Add(bubble);

            ApplyRoundedCorners(bubble, 16);

            if (isLoading)
                _loadingPanel = row;

            return row;
        }

        private void RelayoutMessages()
        {
            int rowWidth = flowChat.ClientSize.Width - 48;
            foreach (Control ctrl in flowChat.Controls)
            {
                if (ctrl is Panel row)
                {
                    row.Width = rowWidth;
                    foreach (Control child in row.Controls)
                    {
                        if (child is Panel bubble && bubble.Tag is bool isUser)
                        {
                            int maxBubbleWidth = Math.Min(700, rowWidth - 100);
                            bubble.MaximumSize = new Size(maxBubbleWidth, 0);
                            bubble.Left = isUser ? row.Width - bubble.Width - 20 : 20;
                            ApplyRoundedCorners(bubble, 16);
                        }
                    }
                }
            }
        }

        private void btnNewChat_Click(object sender, EventArgs e)
        {
            var result = MessageBox.Show(
                "Yeni bir sohbet başlatmak istediğinizden emin misiniz?\nMevcut sohbet geçmişi silinecek.",
                "Yeni Sohbet",
                MessageBoxButtons.YesNo,
                MessageBoxIcon.Question
            );

            if (result == DialogResult.Yes)
            {
                flowChat.Controls.Clear();
                _conversationHistory.Clear();
                ShowWelcomeMessage();
            }
        }

        protected override void OnFormClosing(FormClosingEventArgs e)
        {
            _geminiService?.Dispose();
            base.OnFormClosing(e);
        }
    }

    static class ControlExtensions
    {
        public static void DoubleBuffered(this Control control, bool value)
        {
            var prop = typeof(Control).GetProperty("DoubleBuffered", System.Reflection.BindingFlags.NonPublic | System.Reflection.BindingFlags.Instance);
            prop?.SetValue(control, value, null);
        }
    }
}