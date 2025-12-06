using System.Windows.Controls;
using Microsoft.Data.Sqlite;
using System.Data;
using System.Windows;

namespace LoginDemo.Views
{
    /// <summary>
    /// Interaction logic for AdminControl.xaml
    /// </summary>
    public partial class AdminControl : UserControl
    {
        private string dbPath = @"Data Source=C:\SOFT\authdemo.db";
        public AdminControl()
        {
            InitializeComponent();
            LoadUsers();
        }
        private void LoadUsers()
        {
            using var connection = new SqliteConnection(dbPath);
            connection.Open();
            using var command = new SqliteCommand("SELECT * FROM Users", connection);
            using var reader = command.ExecuteReader();
            DataTable dt = new DataTable();
            dt.Load(reader);
            UsersGrid.ItemsSource = dt.DefaultView;
        }
        private void Button_Click(object sender, RoutedEventArgs e)
        {
            (Window.GetWindow(this) as MainWindow)?.SwitchToLogin();
        }
        private void AddUser_Click(object sender, RoutedEventArgs e)
        {
            string login = InputLogin.Text;
            string password = InputPassword.Text;
            string role = (InputRole.SelectedItem as ComboBoxItem)?.Content.ToString();
            if (string.IsNullOrWhiteSpace(login) ||
                string.IsNullOrWhiteSpace(password) ||
                string.IsNullOrWhiteSpace(role)) {
                MessageBox.Show("Заполните все поля");
                return;
            }
            using var connection = new SqliteConnection(dbPath);
            connection.Open();
            using var command = new SqliteCommand("INSERT INTO Users (Login, Password, Role) VALUES ($l, $p, $r)", connection);
            command.Parameters.AddWithValue("$l", login);
            command.Parameters.AddWithValue("$p", password);
            command.Parameters.AddWithValue("$r", role);
            command.ExecuteNonQuery();
            InputLogin.Clear();
            InputPassword.Clear();
            InputRole.SelectedIndex = -1;
            LoadUsers();
        }
        private void DeleteUser_Click(Object sender, RoutedEventArgs e)
        {
            if (sender is Button btn && btn.DataContext is DataRowView row)
            {
                string login = row["Login"].ToString();
                string password = row["Password"].ToString();
                int id = Convert.ToInt32(row["Id"]);

                if (login == "admin" && password == "admin")
                {
                    MessageBox.Show("Главного администратора удалить нельзя!");
                    return;
                }
                if (MessageBox.Show(
                    $"Удалить пользователя ID={id}?",
                    "Удаление",
                    MessageBoxButton.YesNo) != MessageBoxResult.Yes)
                    return;
                using var connection = new SqliteConnection(dbPath);
                connection.Open();

                using var command = new SqliteCommand("DELETE FROM Users WHERE Id = $id", connection);
                command.Parameters.AddWithValue("$id", id);
                command.ExecuteNonQuery();
                LoadUsers();
            }
        }
        private void UsersGrid_CellEditEnding(object sender, DataGridCellEditEndingEventArgs e)
        {
            if (e.EditAction != DataGridEditAction.Commit)
                return;

            // Берём всю строку
            if (e.Row.Item is not DataRowView row)
                return;

            int id = Convert.ToInt32(row["Id"]);
            string login = row["Login"]?.ToString() ?? "";
            string password = row["Password"]?.ToString() ?? "";
            string role = row["Role"]?.ToString() ?? "";

            // Не даём сломать главного админа
            if (login == "admin" && password == "admin" && role == "Admin")
            {
                MessageBox.Show("Главного администратора нельзя изменять.");
                LoadUsers();
                return;
            }

            try
            {
                using var connection = new SqliteConnection(dbPath);
                connection.Open();

                using var command = new SqliteCommand(
                    "UPDATE Users SET Login = $l, Password = $p, Role = $r WHERE Id = $id",
                    connection);
                command.Parameters.AddWithValue("$l", login);
                command.Parameters.AddWithValue("$p", password);
                command.Parameters.AddWithValue("$r", role);
                command.Parameters.AddWithValue("$id", id);

                command.ExecuteNonQuery();
            }
            catch (Exception ex)
            {
                MessageBox.Show($"Ошибка при сохранении изменений: {ex.Message}",
                    "Ошибка", MessageBoxButton.OK, MessageBoxImage.Error);
                LoadUsers();
            }
        }

    }
}
