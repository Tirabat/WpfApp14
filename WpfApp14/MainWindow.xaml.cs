using System.Linq;
using System.Windows;
using System.Windows.Controls;

namespace WpfApp14
{
    public partial class MainWindow : Window
    {
        private Account? _currentAccount;

        public MainWindow()
        {
            InitializeComponent();
        }

        private bool IsEmployee() => _currentAccount?.IsEmployee == true;

        private void LoginBtn_Click(object sender, RoutedEventArgs e)
        {
            var account = AccountStore.Find(loginInput.Text, passwordInput.Text);

            if (account is null)
            {
                loginStatus.Text = "Вы что-то ввели не так";
                return;
            }

            _currentAccount = account;
            loginPanel.Visibility = Visibility.Collapsed;
            userPanel.Visibility = Visibility.Visible;

            if (account.IsEmployee)
            {
                pinnedTitle.Text = account.Login + " (Сотрудник)";
                pinnedBooks.Text = "Управление ассортиментом";
                employeePanel.Visibility = Visibility.Visible;
            }
            else
            {
                int startIndex = account.Age >= 18 ? 3 : 0;
                var all = BookStore.GetAll();
                pinnedTitle.Text = account.Login + "\nЗакреплённые книги";
                pinnedBooks.Text = string.Join("\n",
                    all.Skip(startIndex).Take(3).Select(b => b.Title));
                employeePanel.Visibility = Visibility.Collapsed;
            }

            RefreshBooks();
        }

        private void RefreshBooks_Click(object sender, RoutedEventArgs e) => RefreshBooks();

        private void RefreshBooks()
        {
            booksListBox.ItemsSource = null;
            booksListBox.ItemsSource = BookStore.GetAll();
        }

        private void AddBook_Click(object sender, RoutedEventArgs e)
        {
            if (!IsEmployee()) return;
            if (!TryReadForm(out var title, out var author, out var price)) return;

            BookStore.Add(new Book { Title = title, Author = author, Price = price });
            ClearForm();
            RefreshBooks();
        }

        private void UpdateBook_Click(object sender, RoutedEventArgs e)
        {
            if (!IsEmployee()) return;

            if (booksListBox.SelectedItem is not Book selected)
            {
                MessageBox.Show("Выберите книгу для редактирования");
                return;
            }
            if (!TryReadForm(out var title, out var author, out var price)) return;

            BookStore.Update(new Book
            {
                Id = selected.Id,
                Title = title,
                Author = author,
                Price = price
            });
            ClearForm();
            RefreshBooks();
        }

        private void BooksList_SelectionChanged(object sender, SelectionChangedEventArgs e)
        {
            if (booksListBox.SelectedItem is Book selected)
            {
                bookTitleInput.Text = selected.Title;
                bookAuthorInput.Text = selected.Author;
                bookPriceInput.Text = selected.Price.ToString();
            }
        }

        private void ClearForm_Click(object sender, RoutedEventArgs e) => ClearForm();

        private void ClearForm()
        {
            bookTitleInput.Text = "";
            bookAuthorInput.Text = "";
            bookPriceInput.Text = "";
            booksListBox.SelectedItem = null;
        }

        private bool TryReadForm(out string title, out string author, out decimal price)
        {
            title = bookTitleInput.Text?.Trim() ?? "";
            author = bookAuthorInput.Text?.Trim() ?? "";
            price = 0;

            if (string.IsNullOrEmpty(title))
            {
                MessageBox.Show("Введите название книги");
                return false;
            }
            if (!decimal.TryParse(bookPriceInput.Text, out price) || price <= 0)
            {
                MessageBox.Show("Введите корректную цену");
                return false;
            }
            return true;
        }

        private void create_Btn(object sender, RoutedEventArgs e)
        {
            loginPanel.Visibility = Visibility.Collapsed;
            registerPanel.Visibility = Visibility.Visible;
        }

        private void Exit(object sender, RoutedEventArgs e)
        {
            _currentAccount = null;
            loginPanel.Visibility = Visibility.Visible;
            userPanel.Visibility = Visibility.Collapsed;
            registerPanel.Visibility = Visibility.Collapsed;
        }

        private void create(object sender, RoutedEventArgs e)
        {
            string newLogin = registerLoginInput.Text?.Trim() ?? "";
            string newPassword = registerPasswordInput.Text ?? "";
            string newAge = registerAgeInput.Text ?? "";

            if (string.IsNullOrEmpty(newLogin) || string.IsNullOrEmpty(newPassword))
            {
                registerStatus.Text = "Заполните все поля";
                return;
            }
            if (!int.TryParse(newAge, out int age) || age < 0)
            {
                registerStatus.Text = "Неверный возраст";
                return;
            }
            if (AccountStore.Exists(newLogin))
            {
                registerStatus.Text = "Такой логин уже существует";
                return;
            }

            AccountStore.Add(new Account
            {
                Login = newLogin,
                Password = newPassword,
                Age = age,
                Role = UserRole.User
            });

            registerStatus.Text = "Аккаунт создан!";
            registerLoginInput.Text = "";
            registerPasswordInput.Text = "";
            registerAgeInput.Text = "";
        }
    }
}