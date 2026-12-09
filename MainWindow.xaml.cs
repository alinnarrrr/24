using System.Collections.Generic;
using System.Linq;
using System.Windows;
namespace _24
{
    public class Book
    {
        public int Id { get; set; }
        public string Title { get; set; }
        public string Author { get; set; }
        public int Year { get; set; }
        public int Count { get; set; }
        public override string ToString()
        {
            return $"«{Title}» — {Author} ({Year} г.) | В наличии: {Count} шт.";
        }
    }
    public class Department
    {
        public int Id { get; set; }
        public string Name { get; set; }
        public Department(int id, string name)
        {
            Id = id;
            Name = name;
        }
    }
    public class Account
    {
        public string Login { get; set; }
        public string Password { get; set; }
        public Account(string login, string password)
        {
            Login = login;
            Password = password;
        }
    }
    public abstract class User
    {
        public string FullName { get; set; }
        public Account Account { get; set; }
        protected User(string fullName, Account account)
        {
            FullName = fullName;
            Account = account;
        }
        public abstract string GetRoleInfo();
    }
    public class Client : User
    {
        public string ReaderTicketNumber { get; set; }
        public Client(string fullName, Account account, string ticketNumber)
            : base(fullName, account)
        {
            ReaderTicketNumber = ticketNumber;
        }
        public override string GetRoleInfo()
        {
            return $"Клиент: {FullName} (Билет №{ReaderTicketNumber})";
        }
    }
    public class Employee : User 
    {
        public string Position { get; set; }
        public Department Department { get; set; }
        public Employee(string fullName, Account account, string position, Department department)
            : base(fullName, account)
        {
            Position = position;
            Department = department;
        }
        public override string GetRoleInfo()
        {
            return $"Сотрудник: {FullName} | {Position} ({Department.Name})";
        }
    }
    public partial class MainWindow : Window
    {
        private List<User> _users;
        private List<Book> _books;
        public MainWindow()
        {
            InitializeComponent();
            InitializeData();
        }
        private void InitializeData()    
        {
            var depAbonement = new Department(1, "Отдел абонемента");
            var depArchive = new Department(2, "Книгохранилище");
            _users = new List<User>
            {
                new Client("Иванов Иван Иванович", new Account("client", "123"), "ЧБ-1045"),
                new Employee("Петрова Анна Сергеевна", new Account("admin", "123"), "Старший библиотекарь", depAbonement),
                new Employee("Сидоров Алексей Петрович", new Account("staff", "123"), "Архивариус", depArchive)
            };
            _books = new List<Book>
            {
                new Book { Id = 1, Title = "Война и мир", Author = "Л. Н. Толстой", Year = 1869, Count = 5 },
                new Book { Id = 2, Title = "Преступление и наказание", Author = "Ф. М. Достоевский", Year = 1866, Count = 3 },
                new Book { Id = 3, Title = "Мастер и Маргарита", Author = "М. А. Булгаков", Year = 1967, Count = 7 },
                new Book { Id = 4, Title = "CLR via C#", Author = "Джеффри Рихтер", Year = 2013, Count = 2 }
            };
        }
        private void LoginButton_Click(object sender, RoutedEventArgs e)  
        {
            string login = LoginTextBox.Text.Trim();
            string password = PasswordBox.Password;
            User currentUser = _users.FirstOrDefault(u =>
                u.Account.Login == login && u.Account.Password == password);    
            if (currentUser == null)
            {
                MessageBox.Show("Неверный логин или пароль!", "Ошибка входа",
                    MessageBoxButton.OK, MessageBoxImage.Warning);
                return;
            }
            LoginPanel.Visibility = Visibility.Collapsed; 
            BooksPanel.Visibility = Visibility.Visible;
            UserInfoTextBlock.Text = currentUser.GetRoleInfo();
            if (currentUser is Client)    
            {
                ClientBooksListBox.Visibility = Visibility.Visible;
                EmployeeBooksDataGrid.Visibility = Visibility.Collapsed;
                ClientBooksListBox.ItemsSource = _books;
            }
            else if (currentUser is Employee)
            {
                EmployeeBooksDataGrid.Visibility = Visibility.Visible;
                ClientBooksListBox.Visibility = Visibility.Collapsed;
                EmployeeBooksDataGrid.ItemsSource = _books;
            }
        }
        private void LogoutButton_Click(object sender, RoutedEventArgs e)  
        {
            LoginTextBox.Clear();
            PasswordBox.Clear();
            BooksPanel.Visibility = Visibility.Collapsed;
            ClientBooksListBox.Visibility = Visibility.Collapsed;
            EmployeeBooksDataGrid.Visibility = Visibility.Collapsed;
            LoginPanel.Visibility = Visibility.Visible;
        }
    }
}
