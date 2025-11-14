using System.ComponentModel;
using System.Text.Json;
using Microsoft.JSInterop;
using MudBlazor;

namespace TabDemo.Services
{
    public class UserPrefService : INotifyPropertyChanged
    {
        // This pattern let's you assign a value to the private _ field to avoid 
        // triggering PropertyChanged event and the public property setter logic
        // when you want to trigger the property change event.

        private bool _isDarkMode;
        private bool _isRTL;
        private IJSObjectReference? _module;
        public const string StorageKey = "TabDemo.UserPrefData";

        public UserPrefService() { }

        public UserPrefService(string userPrefString)
        {
            if (!string.IsNullOrEmpty(userPrefString) &&
                JsonSerializer.Deserialize<UserPrefData>(userPrefString) is UserPrefData pref)
            {
                _isDarkMode = pref.IsDarkMode;
                _isRTL = pref.IsRTL;
            }
        }

        public async Task Init(IJSRuntime jsRuntime)
        {
            _module = await jsRuntime.InvokeAsync<IJSObjectReference>("import", "./myCookies.js");
            // refresh/set initial cookie
            await SetPrefs();
        }

        public bool IsDarkMode
        {
            get => _isDarkMode;
            set
            {
                if (_isDarkMode != value)
                {
                    _isDarkMode = value;
                    OnPropertyChanged(nameof(IsDarkMode));
                }
            }
        }

        public bool IsRTL
        {
            get => _isRTL;
            set
            {
                if (_isRTL != value)
                {
                    _isRTL = value;
                    OnPropertyChanged(nameof(IsRTL));
                }
            }
        }

        public event PropertyChangedEventHandler? PropertyChanged;
        protected virtual void OnPropertyChanged(string propertyName)
        {
            PropertyChanged?.Invoke(this, new PropertyChangedEventArgs(propertyName));
            SetPrefs().CatchAndLog();
        }

        internal async ValueTask SetPrefs()
        {
            // triggers a save to local cookie
            if (_module != null)
                await _module.InvokeVoidAsync("setCookie", StorageKey, JsonSerializer.Serialize(new UserPrefData(_isDarkMode, _isRTL)), 365);
        }
    }
}
