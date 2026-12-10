using System.Collections.Generic;
using System.Text;
using System.Windows;
using System.Windows.Controls;
using System.Windows.Data;
using System.Windows.Documents;
using System.Windows.Input;
using System.Windows.Media;
using System.Windows.Media.Imaging;
using System.Windows.Navigation;
using System.Windows.Shapes;

namespace WpfApp14
{
    /// <summary>
    /// Interaction logic for MainWindow.xaml
    /// </summary>
    public partial class MainWindow : Window
    {
        List<string> accountLogins = new List<string> { "user1", "user18", "Balakin", "admin", "papoy" };
        List<string> accountPasswords = new List<string> { "user1", "user3", "777", "12345678", "papin" };
        List<int> accountAges = new List<int> { 7, 18, 20, 30, 75 };
        string[] libraryBooks = { "Война и мир", "Ромео и джульета", "Отцы и дети", "Маргарита",
            "Собачье сердце", "Гамлет" };

        public MainWindow()
        {
            InitializeComponent();
        }

        private void LoginBtn_Click(object sender, RoutedEventArgs e)
        {
            int matchedIndex = 0;
            string enteredLogin = loginInput.Text;
            string enteredPassword = passwordInput.Text;

            for (int i = 0; i < accountLogins.Count; i++)
            {
                if (accountLogins[i] == enteredLogin && accountPasswords[i] == enteredPassword)
                {
                    matchedIndex = i;
                    break;
                }
                else
                {
                    matchedIndex = 5;
                }
            }

            if (matchedIndex == 5) { loginStatus.Text = "вы чтото ввели на так"; }
            else
            {
                loginPanel.Visibility = Visibility.Collapsed;
                userPanel.Visibility = Visibility.Visible;

                if (matchedIndex < 3 || matchedIndex > 4)
                {
                    int startIndex = 0;
                    if (accountAges[matchedIndex] >= 18)
                    {
                        startIndex = 3;
                    }

                    pinnedTitle.Text = accountLogins[matchedIndex] + "\n Закрепленые книги";
                    pinnedBooks.Text = libraryBooks[startIndex] + "\n" + libraryBooks[startIndex + 1] + "\n" + libraryBooks[startIndex + 2];
                }
                else
                {
                    pinnedTitle.Text = accountLogins[matchedIndex];
                    adminBooks.Text = "";
                    foreach (string bookTitle in libraryBooks)
                    {
                        if (bookTitle != "")
                        {
                            adminBooks.Text += bookTitle + " \n";
                        }
                    }
                }
            }
        }

        private void create_Btn(object sender, RoutedEventArgs e)
        {
            loginPanel.Visibility = Visibility.Collapsed;
            registerPanel.Visibility = Visibility.Visible;
        }

        private void Exit(object sender, RoutedEventArgs e)
        {
            loginPanel.Visibility = Visibility.Visible;
            userPanel.Visibility = Visibility.Collapsed;
            registerPanel.Visibility = Visibility.Collapsed;
        }

        private void create(object sender, RoutedEventArgs e)
        {
            string newLogin = registerLoginInput.Text;
            string newPassword = registerPasswordInput.Text;
            string newAge = registerAgeInput.Text;

            Convert.ToInt32(newAge);
        }
    }
}