using MarketHome.Domain.DTOs;

namespace MarketHome.Client.Helper
{
    public class AppStateService
    {
        private bool isLogged;
        private string user;
        private List<LogMarketDTO> logMarketDTOs = new List<LogMarketDTO>();
        private int count;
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

        public List<LogMarketDTO> LogMarketDTOs
        {
            get { return logMarketDTOs; }
            set
            {
                if (logMarketDTOs != value)
                {
                    logMarketDTOs = value;
                    NotifyStateChanged();
                }
            }
        }

        public int Count
        {
            get { return count; }
            set
            {
                if (count != value)
                {
                    count = value;
                    NotifyStateChanged();
                }
            }
        }

        private void NotifyStateChanged() => OnChange?.Invoke();
    }
}
