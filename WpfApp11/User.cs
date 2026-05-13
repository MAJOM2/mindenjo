namespace UserManagementApp
{
    public class User
    {
        public string Name { get; set; } = string.Empty;
        public string Address { get; set; } = string.Empty;
        public string Age { get; set; } = string.Empty;
        public override string ToString() => $"{Name} ({Age}) - {Address}";
    }
}