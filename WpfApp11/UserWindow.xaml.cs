using System.Windows;
namespace UserManagementApp
{
    public partial class UserWindow : Window
    {
        public User CreatedUser { get; private set; }
        public UserWindow() { InitializeComponent(); }
        private void Add_Click(object sender, RoutedEventArgs e)
        {
            if (string.IsNullOrWhiteSpace(txtName.Text)) { MessageBox.Show("A név kötelező!"); return; }
            CreatedUser = new User { Name = txtName.Text, Address = txtAddress.Text, Age = txtAge.Text };
            this.DialogResult = true;
        }
    }
}