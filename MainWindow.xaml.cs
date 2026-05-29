using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows;
using System.Windows.Controls;
using System.Windows.Data;
using System.Windows.Documents;
using System.Windows.Input;
using System.Windows.Media;
using System.Windows.Media.Imaging;
using System.Windows.Navigation;
using System.Windows.Shapes;

namespace WpfApp1
{
    /// <summary>
    /// Interaction logic for MainWindow.xaml
    /// </summary>
    public partial class MainWindow : Window
    {

        ChatBot bot = new ChatBot();


        public MainWindow()
        {
            InitializeComponent();
           /* Greeting greet = new Greeting();
            // greet.PlayGreeting();
          
            bot.DisplayMessage(
                Chats,
                "ChatBot",
                "Welcome to Ntwaizin Cyber Security Assistant!"
            );*/
        }

        private void Send_Click(object sender, RoutedEventArgs e)
        {
            string question = QuestionBox.Text;

            if (!bot.ValidateInput(question))
            {
                bot.DisplayMessage(
                    Chats,
                    "ChatBot",
                    "Please enter a valid message."
                );

                return;
            }

            bot.DisplayMessage(
                Chats,
                "You",
                question
            );

            string response =
                bot.GetResponse(question);

            bot.DisplayMessage(
                Chats,
                "ChatBot",
                response
            );

            QuestionBox.Clear();
        }

        private void Clear_Click(object sender, RoutedEventArgs e)
        {
            Chats.Items.Clear();

            bot.DisplayMessage(
                Chats,
                "ChatBot",
                "Chat cleared successfully."
            );
        }

        private void StartChat_Click(object sender, RoutedEventArgs e)
        {
            home_grid.Visibility = Visibility.Collapsed;    
            chat_grid.Visibility = Visibility.Visible;
    
                bot.DisplayMessage(
                    Chats,
                    "ChatBot",
                    "Welcome to Ntwaizin Cyber Security Assistant!"
                );
        }
    }
}
