namespace MarketHome.Client.Helper
{
    public class AppStateService
    {
        private bool isLogged;
        private string user;
        public event Action OnChange;
        public bool IsLogged
        {
            get { return isLogged; }
            set
            {
                if (isLogged != value)
                {
                    isLogged = value;
                    NotifyStateChanged();
                }
            }
        }
        public string User
        {
            get { return user; }
            set
            {
                if (user != value)
                {
                    user = value;
                    NotifyStateChanged();
                }
            }
        }

        private void NotifyStateChanged() => OnChange?.Invoke();
    }
}
