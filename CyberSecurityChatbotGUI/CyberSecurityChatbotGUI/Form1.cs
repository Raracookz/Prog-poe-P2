using System;
using System.Threading;
using System.Threading.Tasks;

namespace CyberSecurityChatbotGUI
{
    /// Delegate that matches the signature of Chatbot.GetResponse().
    /// Defines the contract for handling chatbot responses.
   
    public delegate string ResponseHandler(string input);

    
    /// Form1: Main UI for Cybersecurity Awareness Chatbot.
    /// Handles all visual elements and user interactions.
    /// Delegates all business logic to the Chatbot class.
    
    public partial class Form1 : Form
    {
        // UI Controls
        private Panel? pnlHeader;
        private Label? lblTitle;
        private RichTextBox? rtbChat;
        private TextBox? txtUserInput;
        private Button? btnSend;
        private Button? btnClear;
        private Button? btnReset;
        private Label? lblStatus;
        private Label? lblPlaceholder;

        // Chatbot instance
        private Chatbot bot = new Chatbot();

        // Delegate instance for response handling
        private ResponseHandler? responseHandler;

        // Color scheme constants
        private const string COLOR_DARK_BG = "#0A0E1A";
        private const string COLOR_HEADER = "#0D1B2A";
        private const string COLOR_CHAT_BG = "#0D1B2A";
        private const string COLOR_CYAN = "#00D4FF";
        private const string COLOR_BLUE = "#0078D4";
        private const string COLOR_BLUE_HOVER = "#0099FF";
        private const string COLOR_INPUT_BG = "#1A2744";
        private const string COLOR_WHITE = "#FFFFFF";
        private const string COLOR_GREEN = "#00D700";

        
        /// Initializes a new instance of the Form1 class.
        /// Sets up visual styles, initializes controls, and wires up event handlers.
        
        public Form1()
        {
            // Enable visual styles
            Application.EnableVisualStyles();

            // Initialize component container
            var components = new System.ComponentModel.Container();

            // Assign the delegate to the Chatbot's GetResponse method
            responseHandler = bot.GetResponse;

            // Setup form
            InitializeForm();
            InitializeControls();
            AttachEventHandlers();
        }

        
        /// Initializes form properties with professional modern styling
        
        private void InitializeForm()
        {
            this.AutoScaleMode = AutoScaleMode.Font;
            this.ClientSize = new Size(900, 650);
            this.Text = "🔒 Cybersecurity Awareness Bot";
            this.BackColor = ColorTranslator.FromHtml(COLOR_DARK_BG);
            this.Font = new Font("Segoe UI", 10F, FontStyle.Regular);
            this.FormBorderStyle = FormBorderStyle.FixedSingle;
            this.MaximizeBox = false;
            this.MinimizeBox = true;
            this.StartPosition = FormStartPosition.CenterScreen;
            this.Icon = null;
        }

        
        /// Creates and initializes all UI controls including chat display, input field, and buttons.
        /// Sets up the visual layout with custom colors and styling.
        
        private void InitializeControls()
        {
            // Header Panel
            pnlHeader = new Panel();
            pnlHeader.BackColor = ColorTranslator.FromHtml(COLOR_HEADER);
            pnlHeader.Dock = DockStyle.Top;
            pnlHeader.Height = 80;
            pnlHeader.Padding = new Padding(20, 15, 20, 15);

            // Title Label
            lblTitle = new Label();
            lblTitle.Text = "🔒 Cybersecurity Awareness Bot";
            lblTitle.Font = new Font("Segoe UI", 20F, FontStyle.Bold);
            lblTitle.ForeColor = ColorTranslator.FromHtml(COLOR_CYAN);
            lblTitle.BackColor = ColorTranslator.FromHtml(COLOR_HEADER);
            lblTitle.Dock = DockStyle.Fill;
            lblTitle.TextAlign = ContentAlignment.MiddleCenter;
            pnlHeader.Controls.Add(lblTitle);

            // Chat RichTextBox
            rtbChat = new RichTextBox();
            rtbChat.Name = "rtbChat";
            rtbChat.Location = new Point(15, 95);
            rtbChat.Size = new Size(870, 440);
            rtbChat.ReadOnly = true;
            rtbChat.BackColor = ColorTranslator.FromHtml(COLOR_CHAT_BG);
            rtbChat.ForeColor = ColorTranslator.FromHtml(COLOR_WHITE);
            rtbChat.Font = new Font("Segoe UI", 10F, FontStyle.Regular);
            rtbChat.BorderStyle = BorderStyle.FixedSingle;
            rtbChat.Margin = new Padding(0);

            // Input TextBox with placeholder - lightened for visibility
            txtUserInput = new TextBox();
            txtUserInput.Name = "txtUserInput";
            txtUserInput.Location = new Point(15, 550);
            txtUserInput.Size = new Size(575, 35);
            txtUserInput.BackColor = ColorTranslator.FromHtml("#2A3F5F");
            txtUserInput.ForeColor = ColorTranslator.FromHtml("#E8E8E8");
            txtUserInput.Font = new Font("Segoe UI", 11F, FontStyle.Regular);
            txtUserInput.BorderStyle = BorderStyle.FixedSingle;
            txtUserInput.Multiline = false;

            // Placeholder label (behind textbox, shows when empty)
            lblPlaceholder = new Label();
            lblPlaceholder.Text = "Type your message here...";
            lblPlaceholder.Location = new Point(22, 555);
            lblPlaceholder.Size = new Size(560, 25);
            lblPlaceholder.ForeColor = ColorTranslator.FromHtml(COLOR_WHITE);
            lblPlaceholder.Font = new Font("Segoe UI", 11F, FontStyle.Italic);
            lblPlaceholder.Enabled = true;
            lblPlaceholder.BackColor = Color.Transparent;

            // Send Button
            btnSend = new Button();
            btnSend.Name = "btnSend";
            btnSend.Text = "Send";
            btnSend.Location = new Point(600, 550);
            btnSend.Size = new Size(80, 35);
            btnSend.BackColor = ColorTranslator.FromHtml(COLOR_BLUE);
            btnSend.ForeColor = ColorTranslator.FromHtml(COLOR_WHITE);
            btnSend.Font = new Font("Segoe UI", 11F, FontStyle.Bold);
            btnSend.FlatStyle = FlatStyle.Flat;
            btnSend.FlatAppearance.BorderSize = 0;
            btnSend.Cursor = Cursors.Hand;

            // Clear Button
            btnClear = new Button();
            btnClear.Name = "btnClear";
            btnClear.Text = "Clear";
            btnClear.Location = new Point(690, 550);
            btnClear.Size = new Size(80, 35);
            btnClear.BackColor = ColorTranslator.FromHtml(COLOR_BLUE);
            btnClear.ForeColor = ColorTranslator.FromHtml(COLOR_WHITE);
            btnClear.Font = new Font("Segoe UI", 11F, FontStyle.Bold);
            btnClear.FlatStyle = FlatStyle.Flat;
            btnClear.FlatAppearance.BorderSize = 0;
            btnClear.Cursor = Cursors.Hand;

            // Reset Button
            btnReset = new Button();
            btnReset.Name = "btnReset";
            btnReset.Text = "New Chat";
            btnReset.Location = new Point(780, 550);
            btnReset.Size = new Size(105, 35);
            btnReset.BackColor = ColorTranslator.FromHtml(COLOR_BLUE);
            btnReset.ForeColor = ColorTranslator.FromHtml(COLOR_WHITE);
            btnReset.Font = new Font("Segoe UI", 11F, FontStyle.Bold);
            btnReset.FlatStyle = FlatStyle.Flat;
            btnReset.FlatAppearance.BorderSize = 0;
            btnReset.Cursor = Cursors.Hand;

            // Status Label
            lblStatus = new Label();
            lblStatus.Name = "lblStatus";
            lblStatus.Text = "🟢 Bot is ready";
            lblStatus.Location = new Point(15, 595);
            lblStatus.Size = new Size(200, 30);
            lblStatus.Font = new Font("Segoe UI", 10F, FontStyle.Regular);
            lblStatus.ForeColor = ColorTranslator.FromHtml(COLOR_GREEN);
            lblStatus.BackColor = ColorTranslator.FromHtml(COLOR_DARK_BG);

            // Separator line
            var separator = new Label();
            separator.BackColor = ColorTranslator.FromHtml(COLOR_HEADER);
            separator.Height = 2;
            separator.Dock = DockStyle.Top;

            // Add all controls to form
            this.Controls.Add(lblStatus);
            this.Controls.Add(btnReset);
            this.Controls.Add(btnClear);
            this.Controls.Add(btnSend);
            this.Controls.Add(lblPlaceholder);
            this.Controls.Add(txtUserInput);
            this.Controls.Add(rtbChat);
            this.Controls.Add(separator);
            this.Controls.Add(pnlHeader);
        }

        
        /// Attaches event handlers to all controls for user interactions.
        /// Wires up click, hover, key press, and text change events.
        
        private void AttachEventHandlers()
        {
            if (btnSend != null)
            {
                btnSend.Click += BtnSend_Click;
                btnSend.MouseEnter += BtnSend_MouseEnter;
                btnSend.MouseLeave += BtnSend_MouseLeave;
            }

            if (btnClear != null)
            {
                btnClear.Click += BtnClear_Click;
                btnClear.MouseEnter += BtnClear_MouseEnter;
                btnClear.MouseLeave += BtnClear_MouseLeave;
            }

            if (btnReset != null)
            {
                btnReset.Click += BtnReset_Click;
                btnReset.MouseEnter += BtnReset_MouseEnter;
                btnReset.MouseLeave += BtnReset_MouseLeave;
            }

            if (txtUserInput != null)
            {
                txtUserInput.KeyDown += TxtUserInput_KeyDown;
                txtUserInput.TextChanged += TxtUserInput_TextChanged;
            }

            this.Load += Form1_Load;
        }

        
        /// Handles the Form Load event.
        /// Plays the greeting sound and displays the welcome message asking for the user's name.
        
        private void Form1_Load(object sender, EventArgs e)
        {
            try
            {
                bot.PlayGreeting();
            }
            catch (Exception ex)
            {
                // Log greeting error but continue
                System.Diagnostics.Debug.WriteLine($"Form load - greeting error: {ex.Message}");
            }

            if (rtbChat != null)
            {
                AppendBotMessage("Welcome to the Cybersecurity Awareness Bot! 🔒\n\nI'm here to help you learn about cybersecurity best practices and stay safe online.\n\n");
                AppendBotMessage("What's your name? (So I can give you personalized responses)\n");
            }
        }

        
        /// Appends a bot message to the chat display in cyan color.
        
        private void AppendBotMessage(string message)
        {
            if (rtbChat == null)
                return;

            int startIndex = rtbChat.TextLength;
            rtbChat.AppendText("Bot: " + message + "\n");

            int endIndex = rtbChat.TextLength;
            rtbChat.Select(startIndex, endIndex - startIndex);
            rtbChat.SelectionColor = ColorTranslator.FromHtml(COLOR_CYAN);
            rtbChat.Select(rtbChat.TextLength, 0);
        }

        
        /// Appends a user message to the chat display in white color.
        
        private void AppendUserMessage(string message)
        {
            if (rtbChat == null)
                return;

            int startIndex = rtbChat.TextLength;
            rtbChat.AppendText("You: " + message + "\n");

            int endIndex = rtbChat.TextLength;
            rtbChat.Select(startIndex, endIndex - startIndex);
            rtbChat.SelectionColor = ColorTranslator.FromHtml(COLOR_WHITE);
            rtbChat.Select(rtbChat.TextLength, 0);
        }

        /// Shows a brief typing indicator before displaying the bot response.
        /// Provides visual feedback that the bot is processing the input.
        
        private void ShowTypingIndicator()
        {
            if (rtbChat == null)
                return;

            // Brief pause for typing effect without appending text
            Application.DoEvents();
            Thread.Sleep(600);
        }

        
        /// Handles the Send button click event.
        /// Triggers processing of the user's input.
        
        private void BtnSend_Click(object sender, EventArgs e)
        {
            ProcessUserInput();
        }

        
        /// Handles the Clear button click event.
        /// Clears the chat display without resetting bot memory.
        
        private void BtnClear_Click(object sender, EventArgs e)
        {
            if (rtbChat != null)
            {
                rtbChat.Clear();
            }
        }

        
        /// Processes user input from the text box.
        /// Displays the message, gets a bot response, and updates the chat display.
        /// On first interaction, stores the user's name.
        
        private void ProcessUserInput()
        {
            if (rtbChat == null || txtUserInput == null)
                return;

            string userInput = txtUserInput.Text.Trim();

            // Input validation - show inline message instead of MessageBox
            if (string.IsNullOrWhiteSpace(userInput))
            {
                AppendBotMessage("⚠️ Please type something first.");
                rtbChat.ScrollToCaret();
                return;
            }

            // Display user message
            AppendUserMessage(userInput);

            // Store name on first interaction (if bot hasn't stored it yet)
            if (string.IsNullOrEmpty(bot.GetUserName()))
            {
                bot.SetUserName(userInput);
                AppendBotMessage($"Nice to meet you, {userInput}! 👋 Now, what would you like to learn about? Type 'help' to see available topics.\n");
            }
            else
            {
                // Show typing indicator
                ShowTypingIndicator();

                // Get bot response through the delegate
                string response = responseHandler!(userInput);

                // Handle special commands
                if (response == "CLEAR_CHAT")
                {
                    rtbChat.Clear();
                    return;
                }

                // Display bot response
                AppendBotMessage(response);

                // Update status
                if (lblStatus != null)
                {
                    lblStatus.Text = "🟢 Bot is ready";
                }
            }

            // Clear input and scroll to bottom
            txtUserInput.Clear();
            rtbChat.ScrollToCaret();
        }


        
        /// Handles the TextBox KeyDown event.
        /// Allows sending a message by pressing the Enter key.
        
        private void TxtUserInput_KeyDown(object sender, KeyEventArgs e)
        {
            if (e.KeyCode == Keys.Return)
            {
                ProcessUserInput();
                e.SuppressKeyPress = true;
            }
        }

        
        /// Handles the TextBox TextChanged event.
        /// Shows or hides the placeholder label based on whether the input is empty.
        
        private void TxtUserInput_TextChanged(object sender, EventArgs e)
        {
            if (lblPlaceholder == null || txtUserInput == null)
                return;

            lblPlaceholder.Visible = string.IsNullOrEmpty(txtUserInput.Text);
        }

        
        /// Handles the Send button mouse enter event.
        /// Changes the button color to a lighter blue for hover effect.
        
        private void BtnSend_MouseEnter(object sender, EventArgs e)
        {
            if (btnSend != null)
            {
                btnSend.BackColor = ColorTranslator.FromHtml(COLOR_BLUE_HOVER);
            }
        }

        
        /// Handles the Send button mouse leave event.
        /// Restores the button to its original blue color.
        
        private void BtnSend_MouseLeave(object sender, EventArgs e)
        {
            if (btnSend != null)
            {
                btnSend.BackColor = ColorTranslator.FromHtml(COLOR_BLUE);
            }
        }

        
        /// Handles the Clear button mouse enter event.
        /// Changes the button color to a lighter blue for hover effect.
        
        private void BtnClear_MouseEnter(object sender, EventArgs e)
        {
            if (btnClear != null)
            {
                btnClear.BackColor = ColorTranslator.FromHtml(COLOR_BLUE_HOVER);
            }
        }

        
        /// Handles the Clear button mouse leave event.
        /// Restores the button to its original blue color.
       
        private void BtnClear_MouseLeave(object sender, EventArgs e)
        {
            if (btnClear != null)
            {
                btnClear.BackColor = ColorTranslator.FromHtml(COLOR_BLUE);
            }
        }

        
        /// Handles the Reset (New Chat) button click event.
        /// Resets the bot's internal state, clears the chat, and asks for the user's name again.
        
        private void BtnReset_Click(object sender, EventArgs e)
        {
            // Reset the bot's internal state
            bot.Reset();

            // Clear the chat display
            if (rtbChat != null)
            {
                rtbChat.Clear();
            }

            // Clear the input field
            if (txtUserInput != null)
            {
                txtUserInput.Clear();
            }

            // Redisplay welcome message and ask for name
            if (rtbChat != null)
            {
                AppendBotMessage("Welcome to the Cybersecurity Awareness Bot! 🔒\n\nI'm here to help you learn about cybersecurity best practices and stay safe online.\n\n");
                AppendBotMessage("What's your name? (So I can give you personalized responses)\n");
            }

            // Update status
            if (lblStatus != null)
            {
                lblStatus.Text = "🟢 Bot is ready";
            }

            rtbChat?.ScrollToCaret();
        }

        
        /// Handles the Reset (New Chat) button mouse enter event.
        /// Changes the button color to a lighter blue for hover effect.
        
        private void BtnReset_MouseEnter(object sender, EventArgs e)
        {
            if (btnReset != null)
            {
                btnReset.BackColor = ColorTranslator.FromHtml(COLOR_BLUE_HOVER);
            }
        }

       
        /// Handles the Reset (New Chat) button mouse leave event.
        /// Restores the button to its original blue color.
        
        private void BtnReset_MouseLeave(object sender, EventArgs e)
        {
            if (btnReset != null)
            {
                btnReset.BackColor = ColorTranslator.FromHtml(COLOR_BLUE);
            }
        }
    }
}
