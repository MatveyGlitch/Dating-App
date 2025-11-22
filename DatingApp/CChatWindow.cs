using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;

namespace DatingApp
{
    public partial class CChatWindow : Form
    {
        private Conversation conversation;

        public CChatWindow(Conversation conv)
        {
            InitializeComponent();
            conversation = conv;

            Text = $"Чат с {conversation.WithUser.Login}";
            SetupForm();
        }

        private void SetupForm()
        {
            lstMessages.Items.Clear();
            foreach (var msg in conversation.Messages)
                lstMessages.Items.Add(msg);

            txtMessageInput.Clear();

            btnSendMessage.Click += btnSendMessage_Click;
            btnCloseChat.Click += btnCloseChat_Click;
        }

        // Отправить сообщение
        private async void btnSendMessage_Click(object sender, EventArgs e)
        {
            string text = txtMessageInput.Text.Trim();
            if (string.IsNullOrEmpty(text))
                return;

            string myMsg = $"Вы ({DateTime.Now:HH:mm}): {text}";
            conversation.Messages.Add(myMsg);
            conversation.LastMessageDate = DateTime.Now;
            lstMessages.Items.Add(myMsg);
            txtMessageInput.Clear();

            // "Искусственный интеллект" отвечает :)
            await Task.Delay(1000); // имитация задержки ответа
            string aiReply = GenerateAIResponse(text);
            if (!string.IsNullOrEmpty(aiReply))
            {
                string replyMsg = $"{conversation.WithUser.Login} ({DateTime.Now:HH:mm}): {aiReply}";
                conversation.Messages.Add(replyMsg);
                conversation.LastMessageDate = DateTime.Now;
                lstMessages.Items.Add(replyMsg);
            }
        }

        // Логика простого AI
        private string GenerateAIResponse(string message)
        {
            message = message.ToLower();

            if (message.Contains("привет") || message.Contains("здравствуй"))
                return "Привет!";
            if (message.Contains("как дела"))
                return "Хорошо, а у тебя как?";
            if (message.Contains("что делаешь"))
                return "Отвечаю тебе :)";
            if (message.Contains("пока"))
                return "Пока! Было приятно пообщаться.";
            if (message.Contains("спасибо"))
                return "Всегда пожалуйста!";
            if (message.Contains("любишь") && message.Contains("кошек"))
                return "Да, кошки — это прекрасно!";
            if (message.Contains("любишь") && message.Contains("собак"))
                return "Обожаю собак!";

            // Рандомный ответ, если ничего не подходит
            string[] randomReplies = new[]
            {
                "Интересно :)",
                "Расскажи подробнее!",
                "Хмм, не уверен, что понял...",
                "Даже не знаю, что сказать :)"
            };

            Random rnd = new Random();
            return randomReplies[rnd.Next(randomReplies.Length)];
        }

        // Закрыть чат
        private void btnCloseChat_Click(object sender, EventArgs e)
        {
            this.Close();
        }
    }
}