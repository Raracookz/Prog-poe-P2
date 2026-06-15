using System;
using System.Collections.Generic;
using System.Media;
using System.Linq;
using System.IO;

namespace CyberSecurityChatbotGUI
{
  
    /// Chatbot: Core business logic for cybersecurity awareness chatbot.
    /// Manages response generation, sentiment detection, conversation memory, and personalization.
   
    public class Chatbot
    {
        
        /// Stores keyword responses for each topic - main data structure.
       
        private Dictionary<string, List<string>> responses;

     
        /// Tracks which tips have been shown per topic to avoid repetition.
        
        private Dictionary<string, HashSet<int>> shownTipsTracker;

        
        /// Random object for rotating through varied responses.
        
        private Random random = new Random();

       
        /// Stores user's favourite topic for memory-based recall.
       
        private string favouriteTopic = "";

        
        /// Stores last discussed topic for follow-up questions.
       
        private string lastTopic = "";

        
        /// Stores user's name for personalized responses throughout conversation.
        /// Uses an automatic property as required by the assignment.
       
        public string UserName { get; set; } = "";

       
        /// All available topics for help command.
        
        private List<string> availableTopics;

       
        /// Initializes a new instance of the Chatbot class.
        /// Sets up responses, topic tracking, and available topics list.
        
        public Chatbot()
        {
            responses = new Dictionary<string, List<string>>();
            shownTipsTracker = new Dictionary<string, HashSet<int>>();
            InitializeResponses();
            availableTopics = new List<string>(responses.Keys);
        }


      
        /// Initializes all response dictionaries with comprehensive cybersecurity tips.
        /// Populates the responses dictionary with security advice for each topic.
        
        private void InitializeResponses()
        {
            // Password responses
            responses["password"] = new List<string>()
            {
                "Use strong passwords with at least 12 characters, including uppercase, lowercase, numbers, and symbols.",
                "Avoid using personal information like birthdays or names in your passwords.",
                "Use a different password for every account — reusing passwords puts all your accounts at risk.",
                "Consider using a password manager to securely store and generate complex passwords."
            };

            // Scam responses
            responses["scam"] = new List<string>()
            {
                "Scammers often create urgency to pressure you into acting fast — always pause and verify before clicking any link.",
                "Be cautious of unsolicited messages asking for personal or financial information.",
                "Never click suspicious links from unknown senders — hover over links to see their real destination first.",
                "Legitimate companies never ask for passwords or sensitive data via email or text messages."
            };

            // Privacy responses
            responses["privacy"] = new List<string>()
            {
                "Review your privacy settings regularly on social media and email platforms.",
                "Avoid sharing sensitive information like your address or phone number publicly online.",
                "Use two-factor authentication (2FA) on all important accounts for extra security.",
                "Disable location tracking on your apps and devices unless absolutely necessary."
            };

            // Phishing responses
            responses["phishing"] = new List<string>()
            {
                "Phishing emails mimic legitimate companies to steal your credentials — always verify the sender's email address.",
                "Watch for spelling errors and odd formatting in emails — legitimate companies proofread carefully.",
                "Never download attachments from unknown senders without scanning them with antivirus software.",
                "If you suspect a phishing email, report it directly to the company's official support channel."
            };

            // Malware responses
            responses["malware"] = new List<string>()
            {
                "Keep your operating system and software up-to-date with the latest security patches.",
                "Use reputable antivirus and anti-malware software and run scans regularly.",
                "Avoid downloading software from untrusted websites — only use official sources or app stores.",
                "Be suspicious of free software or cracked versions — they often contain malware hidden inside."
            };

            // WiFi responses
            responses["wifi"] = new List<string>()
            {
                "Never enter sensitive information like passwords on public WiFi networks without a VPN.",
                "Change your WiFi router's default password to a strong, unique one to prevent unauthorized access.",
                "Enable WPA3 encryption (or WPA2 if WPA3 isn't available) on your WiFi network.",
                "Disable automatic WiFi connection to unknown networks — attackers can create fake networks to steal data."
            };

            // Social Engineering responses
            responses["social engineering"] = new List<string>()
            {
                "Social engineers manipulate people into revealing confidential information — always verify identity before sharing details.",
                "Be wary of unsolicited calls claiming to be from tech support or your bank — legitimate companies don't pressure you this way.",
                "Never share your passwords or personal information with anyone, even if they claim to be IT support.",
                "If someone creates urgency or emotional pressure, take it as a red flag and verify through official channels."
            };

            // Two-Factor Authentication responses
            responses["two-factor authentication"] = new List<string>()
            {
                "Two-factor authentication (2FA) requires a second verification step, making it much harder for hackers to access your account.",
                "Use authenticator apps like Google Authenticator or Authy instead of SMS when possible — they're more secure.",
                "Save your backup codes in a secure location in case you lose access to your 2FA device.",
                "Enable 2FA on critical accounts like email, banking, and social media first — these are your most valuable targets."
            };

            responses["2fa"] = responses["two-factor authentication"];

            // VPN responses
            responses["vpn"] = new List<string>()
            {
                "A VPN encrypts your internet traffic and hides your IP address from websites and ISPs.",
                "Use a reputable VPN service from a trusted provider — free VPNs often sell your data to third parties.",
                "Always enable your VPN before connecting to public WiFi networks.",
                "VPNs protect your privacy, but they don't protect you from malware — use both VPN and antivirus software."
            };

            // Ransomware responses
            responses["ransomware"] = new List<string>()
            {
                "Ransomware encrypts your files and demands payment — regular backups are your best defense against it.",
                "Back up your important files to an external drive or cloud storage that's not connected to your main network.",
                "Don't pay ransom — there's no guarantee your files will be recovered, and you'll fund criminal activity.",
                "If you're hit by ransomware, disconnect from the internet immediately and contact law enforcement."
            };

            // Initialize tracker for each topic
            foreach (var topic in responses.Keys)
            {
                shownTipsTracker[topic] = new HashSet<int>();
            }
        }

      
        /// Sets the user's name for personalized responses throughout the conversation.
        
        public void SetUserName(string name)
        {
            UserName = name;
        }

       
        /// Gets the user's stored name from the automatic property.
       
        public string GetUserName()
        {
            return UserName;
        }

       
        /// Resets the bot's internal state for starting a new conversation.
        /// Clears favourite topic, last topic, and user name.
        
        public void Reset()
        {
            favouriteTopic = "";
            lastTopic = "";
            UserName = "";
        }

  
        /// Gets a formatted list of all available topics for display in the chat window.
       
        public string GetAvailableTopics()
        {
            var topics = responses.Keys.Where(k => k != "2fa").OrderBy(k => k).ToList();
            string topicList = "🔒 Here's what I can help you with:\n\n";
            for (int i = 0; i < topics.Count; i++)
            {
                topicList += $"• {char.ToUpper(topics[i][0]) + topics[i].Substring(1)}\n";
            }
            topicList += "\nType any of these topics to get started!";
            return topicList;
        }

        
        /// Gets a tip from a specific topic, rotating through available tips and avoiding repetition.
        /// Resets the tracker when all tips have been shown.
        
        private string GetTopicTip(string topic)
        {
            if (!responses.ContainsKey(topic))
                return "";

            List<string> tips = responses[topic];
            HashSet<int> shown = shownTipsTracker[topic];

            // If all tips have been shown, reset the tracker
            if (shown.Count >= tips.Count)
            {
                shown.Clear();
            }

            // Find a tip that hasn't been shown yet
            int index;
            do
            {
                index = random.Next(tips.Count);
            } while (shown.Contains(index) && shown.Count < tips.Count);

            shown.Add(index);
            return tips[index];
        }

        
        /// Plays a WAV file greeting sound from the application directory.
        /// Uses AppDomain.CurrentDomain.BaseDirectory to locate the file regardless of working directory.
        /// Gracefully handles failures without crashing.
       
        public void PlayGreeting()
        {
            try
            {
                string soundPath = Path.Combine(AppDomain.CurrentDomain.BaseDirectory, "greeting.wav");

                if (!File.Exists(soundPath))
                {
                    // File doesn't exist, silently continue
                    return;
                }

                SoundPlayer player = new SoundPlayer(soundPath);
                player.PlaySync();
            }
            catch (Exception ex)
            {
                // Log error silently to prevent application crashes
                // Error is logged but doesn't interrupt user experience
                System.Diagnostics.Debug.WriteLine($"Greeting audio error: {ex.Message}");
            }
        }

       
        /// Main method to generate chatbot responses with sentiment detection, memory, and personalization.
        /// Analyzes user input and returns contextual, personalized security tips.
        
        public string GetResponse(string input)
        {
            input = input.ToLower();

            // Sentiment detection with immediate actionable tips
            if (input.Contains("worried"))
            {
                string tip = GetTopicTip("scam");
                string name = !string.IsNullOrEmpty(UserName) ? $", {UserName}," : "";
                return $"It's understandable to feel worried about cybersecurity threats{name}. Let me help you stay safe with this tip: {tip}";
            }

            if (input.Contains("frustrated"))
            {
                string tip = GetTopicTip("password");
                string name = !string.IsNullOrEmpty(UserName) ? $", {UserName}," : "";
                return $"Cybersecurity can feel overwhelming sometimes{name}, but learning small safety habits makes a big difference. Here's something practical: {tip}";
            }

            if (input.Contains("curious"))
            {
                string name = !string.IsNullOrEmpty(UserName) ? $", {UserName}," : "";
                return $"Curiosity is great{name}! Learning about cybersecurity helps you stay protected online. What topics interest you most?";
            }

            // Memory detection - store favourite topic
            if (input.Contains("interested in"))
            {
                foreach (var topic in responses.Keys)
                {
                    if (input.Contains(topic))
                    {
                        favouriteTopic = topic;
                        string name = !string.IsNullOrEmpty(UserName) ? $", {UserName}," : "";
                        return $"Excellent{name}! I'll remember that you're interested in {topic}. Would you like me to share some tips on that topic?";
                    }
                }
            }

            // Handle "help" or "what can you do" command
            if (input.Contains("help") || input.Contains("what can you") || input.Contains("what can i"))
            {
                return GetAvailableTopics();
            }

            // Handle clear command
            if (input == "clear")
            {
                return "CLEAR_CHAT";
            }

            // Handle exit/bye command
            if (input.Contains("exit") || input.Contains("bye") || input.Contains("goodbye"))
            {
                string name = !string.IsNullOrEmpty(UserName) ? $", {UserName}" : "";
                return $"Thank you for learning with me today{name}! Stay safe online and remember: security awareness is your best defense. 🔒";
            }

            // Follow-up flow with actual tips from memory
            if (input.Contains("tell me more") || input.Contains("another tip") || input.Contains("more"))
            {
                if (!string.IsNullOrEmpty(favouriteTopic))
                {
                    string tip = GetTopicTip(favouriteTopic);
                    string name = !string.IsNullOrEmpty(UserName) ? $", {UserName}," : "";
                    return $"Here's another tip about {favouriteTopic}{name}: {tip}";
                }

                if (!string.IsNullOrEmpty(lastTopic))
                {
                    string tip = GetTopicTip(lastTopic);
                    string name = !string.IsNullOrEmpty(UserName) ? $", {UserName}," : "";
                    return $"Here's more about {lastTopic}{name}: {tip}";
                }

                return "I'm here to help! Would you like to learn about any specific cybersecurity topic?";
            }

            // Keyword recognition - pull actual tips with personalization
            foreach (var keyword in responses.Keys)
            {
                if (input.Contains(keyword))
                {
                    lastTopic = keyword;
                    string tip = GetTopicTip(keyword);
                    string name = !string.IsNullOrEmpty(UserName) ? $", {UserName}," : "";
                    return $"Here's a tip for you{name}: {tip}";
                }
            }

            // Default response when no keywords match
            return "I'm not sure I understand. Could you try rephrasing? Type 'help' to see what topics I can assist with.";
        }
    }
}
