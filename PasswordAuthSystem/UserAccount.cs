namespace PasswordAuthSystem
{
    public struct UserAccount
    {
        public string name;
        public string password;
        public bool blocked;
        public bool restrictionsEnabled;
        public int minLength;
    }
}