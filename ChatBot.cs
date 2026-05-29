using System;
using System.Collections.Generic;
using System.IO;
using System.Windows;
using System.Windows.Controls;
using System.Windows.Media;

namespace WpfApp1
{
    public class ChatBot
    {
        Response responses = new Response();

        Random random = new Random();

        string previousTopic = "";

        // DELEGATE
        public delegate void ChatDelegate(
            ListView chats,
            string sender,
            string message
        );

        // INPUT VALIDATION
        public bool ValidateInput(string input)
        {
            return !string.IsNullOrWhiteSpace(input);
        }

        // CHATBOT ENGINE
        public string GetResponse(string input)
        {
            input = input.ToLower();

            // SENTIMENT ANALYSIS
            string mood =
                DetectSentiment(input);

            if (mood != "")
            {
                return mood;
            }

            // MEMORY RECALL
            if (input.Contains("interested"))
            {
                SaveInterest(input);

                return
                    "Great! I will remember your interests.";
            }

            // CONVERSATION FLOW
            if (input.Contains("more"))
            {
                input = previousTopic;
            }

            foreach (var item in responses.Answers)
            {
                if (input.Contains(item.Key))
                {
                    previousTopic = item.Key;

                    List<string> reply =
                        item.Value;

                    return reply[
                        random.Next(reply.Count)
                    ];
                }
            }

            return
                "I do not understand that yet. Please ask another cybersecurity question.";
        }

        // SENTIMENT DETECTION
        private string DetectSentiment(
            string input)
        {
            if (input.Contains("sad"))
            {
                return
                    "I'm sorry you are feeling sad.";
            }

            if (input.Contains("happy"))
            {
                return
                    "That's great to hear!";
            }

            if (input.Contains("angry"))
            {
                return
                    "I understand your frustration.";
            }

            if (input.Contains("worried"))
            {
                return
                    "Do not worry, I will help you.";
            }

            if (input.Contains("frustrated"))
            {
                return
                    "I understand your frustration. Let's solve it together.";
            }

            return "";
        }

        // MEMORY RECALL
        private void SaveInterest(string interest)
        {
            File.AppendAllText(
                "interests.txt",
                interest + "\n"
            );
        }

        // DISPLAY CHAT MESSAGES
        public void DisplayMessage(
            ListView chats,
            string sender,
            string message)
        {
            Border border =
                new Border()
                {
                    Margin =
                        new Thickness(5),

                    Padding =
                        new Thickness(10),

                    CornerRadius =
                        new CornerRadius(10),

                    BorderThickness =
                        new Thickness(1)
                };

            if (sender == "ChatBot")
            {
                border.Background =
                    new SolidColorBrush(
                        Color.FromRgb(27, 38, 59));
            }
            else
            {
                border.Background =
                    new SolidColorBrush(
                        Color.FromRgb(65, 90, 119));
            }

            TextBlock text =
                new TextBlock();

            text.Text =
                sender + ": " + message;

            text.Foreground =
                Brushes.White;

            text.TextWrapping =
                TextWrapping.Wrap;

            border.Child = text;

            chats.Items.Add(border);

            chats.ScrollIntoView(
                chats.Items[chats.Items.Count - 1]
            );
        }
    }
}