using System.Collections.ObjectModel;
using System.Linq;
using System.Windows;

namespace UserManagementApp
{
    public partial class MainWindow : Window
    {
        public ObservableCollection<User> Users { get; set; } = new ObservableCollection<User>();
        public MainWindow() { InitializeComponent(); UserListBox.ItemsSource = Users; }
        private void NewUser_Click(object sender, RoutedEventArgs e)
        {
            var win = new UserWindow();
            if (win.ShowDialog() == true) { Users.Add(win.CreatedUser); }
        }
        private void Stats_Click(object sender, RoutedEventArgs e)
        {
            if (Users.Count == 0)
            {
                MessageBox.Show("Még nincs senki a rendszerben!", "Statisztika");
                return;
            }

            // Életkor alapján rendezés (csak azokat nézzük, ahol az életkor szám)
            var validUsers = Users.Where(u => int.TryParse(u.Age, out _)).ToList();

            if (!validUsers.Any())
            {
                MessageBox.Show($"Összesen {Users.Count} felhasználó van, de nincs érvényes életkor megadva.", "Statisztika");
                return;
            }

            var youngest = validUsers.OrderBy(u => int.Parse(u.Age)).First();
            var oldest = validUsers.OrderByDescending(u => int.Parse(u.Age)).First();

            string message = $"Összesen: {Users.Count} fő\n\n" +
                             $"Legfiatalabb: {youngest.Name} ({youngest.Age} éves)\n" +
                             $"Legidősebb: {oldest.Name} ({oldest.Age} éves)";

            MessageBox.Show(message, "Statisztika");
        }
        private void Exit_Click(object sender, RoutedEventArgs e) { Application.Current.Shutdown(); }
    }
}