namespace ChatBot
{
    partial class ChatForm
    {
        private System.ComponentModel.IContainer components = null;

        protected override void Dispose(bool disposing)
        {
            if (disposing && (components != null))
            {
                components.Dispose();
            }
            base.Dispose(disposing);
        }

        #region Windows Form Designer generated code

        private void InitializeComponent()
        {
            this.components = new System.ComponentModel.Container();
            
            this.panelMain = new Panel();
            this.panelHeader = new Panel();
            this.lblTitle = new Label();
            this.lblStatus = new Label();
            this.btnNewChat = new Button();
            this.panelChat = new Panel();
            this.flowChat = new FlowLayoutPanel();
            this.panelInput = new Panel();
            this.inputWrapper = new Panel();
            this.txtMessage = new TextBox();
            this.btnSend = new Button();
            this.panelSidebar = new Panel();
            this.lblInfo = new Label();
            this.toolTip = new ToolTip(this.components);
            
            this.SuspendLayout();
            
            // =====================
            // panelMain
            // =====================
            this.panelMain.BackColor = Color.FromArgb(248, 250, 252);
            this.panelMain.Dock = DockStyle.Fill;
            this.panelMain.Controls.Add(this.panelChat);
            this.panelMain.Controls.Add(this.panelInput);
            this.panelMain.Controls.Add(this.panelHeader);
            
            // =====================
            // panelHeader
            // =====================
            this.panelHeader.BackColor = Color.FromArgb(79, 70, 229);
            this.panelHeader.Dock = DockStyle.Top;
            this.panelHeader.Height = 80;
            this.panelHeader.Controls.Add(this.btnNewChat);
            this.panelHeader.Controls.Add(this.lblStatus);
            this.panelHeader.Controls.Add(this.lblTitle);
            this.panelHeader.Paint += new PaintEventHandler(this.panelHeader_Paint);
            
            // lblTitle
            this.lblTitle.AutoSize = true;
            this.lblTitle.Font = new Font("Segoe UI", 20F, FontStyle.Bold);
            this.lblTitle.ForeColor = Color.White;
            this.lblTitle.Location = new Point(32, 22);
            this.lblTitle.Text = "💬 Gemini ChatBot";
            
            // lblStatus
            this.lblStatus.Anchor = AnchorStyles.Top | AnchorStyles.Right;
            this.lblStatus.AutoSize = true;
            this.lblStatus.Font = new Font("Segoe UI", 10F, FontStyle.Bold);
            this.lblStatus.ForeColor = Color.White;
            this.lblStatus.Location = new Point(850, 30);
            this.lblStatus.Text = "● Bağlı";
            this.lblStatus.BackColor = Color.Transparent;
            
            // btnNewChat
            this.btnNewChat.Anchor = AnchorStyles.Top | AnchorStyles.Right;
            this.btnNewChat.BackColor = Color.White;
            this.btnNewChat.FlatStyle = FlatStyle.Flat;
            this.btnNewChat.FlatAppearance.BorderSize = 0;
            this.btnNewChat.Font = new Font("Segoe UI", 10F, FontStyle.Bold);
            this.btnNewChat.ForeColor = Color.FromArgb(79, 70, 229);
            this.btnNewChat.Location = new Point(880, 20);
            this.btnNewChat.Size = new Size(140, 40);
            this.btnNewChat.Text = "✨ Yeni Sohbet";
            this.btnNewChat.Cursor = Cursors.Hand;
            this.btnNewChat.Click += new EventHandler(this.btnNewChat_Click);
            
            // =====================
            // panelChat
            // =====================
            this.panelChat.BackColor = Color.FromArgb(248, 250, 252);
            this.panelChat.Dock = DockStyle.Fill;
            this.panelChat.Padding = new Padding(24);
            this.panelChat.Controls.Add(this.flowChat);
            
            // flowChat
            this.flowChat.Dock = DockStyle.Fill;
            this.flowChat.AutoScroll = true;
            this.flowChat.FlowDirection = FlowDirection.TopDown;
            this.flowChat.WrapContents = false;
            this.flowChat.BackColor = Color.FromArgb(248, 250, 252);
            this.flowChat.Padding = new Padding(0);
            
            // =====================
            // panelInput
            // =====================
            this.panelInput.BackColor = Color.White;
            this.panelInput.Dock = DockStyle.Bottom;
            this.panelInput.Height = 92;
            this.panelInput.Padding = new Padding(24, 20, 24, 20);
            this.panelInput.Controls.Add(this.btnSend);
            this.panelInput.Controls.Add(this.inputWrapper);
            
            // inputWrapper
            this.inputWrapper.BackColor = Color.FromArgb(249, 250, 251);
            this.inputWrapper.Location = new Point(24, 20);
            this.inputWrapper.Size = new Size(700, 52);
            this.inputWrapper.Padding = new Padding(16, 14, 16, 14);
            this.inputWrapper.Controls.Add(this.txtMessage);
            
            // txtMessage
            this.txtMessage.Dock = DockStyle.Fill;
            this.txtMessage.BackColor = Color.FromArgb(249, 250, 251);
            this.txtMessage.BorderStyle = BorderStyle.None;
            this.txtMessage.Font = new Font("Segoe UI", 12F);
            this.txtMessage.ForeColor = Color.FromArgb(30, 41, 59);
            this.txtMessage.PlaceholderText = "Mesajınızı buraya yazın...";
            this.txtMessage.KeyDown += new KeyEventHandler(this.txtMessage_KeyDown);
            
            // btnSend
            this.btnSend.Anchor = AnchorStyles.Top | AnchorStyles.Right;
            this.btnSend.BackColor = Color.FromArgb(79, 70, 229);
            this.btnSend.FlatStyle = FlatStyle.Flat;
            this.btnSend.FlatAppearance.BorderSize = 0;
            this.btnSend.Font = new Font("Segoe UI", 11F, FontStyle.Bold);
            this.btnSend.ForeColor = Color.White;
            this.btnSend.Size = new Size(120, 52);
            this.btnSend.Text = "Gönder";
            this.btnSend.Cursor = Cursors.Hand;
            this.btnSend.Click += new EventHandler(this.btnSend_Click);
            
            // =====================
            // panelSidebar (gizli)
            // =====================
            this.panelSidebar.BackColor = Color.White;
            this.panelSidebar.Dock = DockStyle.Left;
            this.panelSidebar.Width = 0;
            this.panelSidebar.Visible = false;
            
            // =====================
            // Form
            // =====================
            this.AutoScaleDimensions = new SizeF(7F, 15F);
            this.AutoScaleMode = AutoScaleMode.Font;
            this.BackColor = Color.FromArgb(248, 250, 252);
            this.ClientSize = new Size(1100, 700);
            this.Controls.Add(this.panelMain);
            this.Controls.Add(this.panelSidebar);
            this.MinimumSize = new Size(900, 600);
            this.Name = "ChatForm";
            this.StartPosition = FormStartPosition.CenterScreen;
            this.Text = "Gemini AI ChatBot";
            
            this.ResumeLayout(false);
        }

        #endregion

        private Panel panelMain;
        private Panel panelHeader;
        private Panel panelChat;
        private Panel panelInput;
        private Panel panelSidebar;
        private Panel inputWrapper;
        private Label lblTitle;
        private Label lblStatus;
        private Label lblInfo;
        private FlowLayoutPanel flowChat;
        private TextBox txtMessage;
        private Button btnSend;
        private Button btnNewChat;
        private ToolTip toolTip;
    }
}