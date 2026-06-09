using Gazeus.DesafioMatch3.Views;
using Gazeus.DesafioMatch3.Controllers;
using System.Collections.Generic;

namespace Gazeus.DesafioMatch3.Systems
{
    public static class UISystem
    {
        private static Dictionary<string, UIScreenView> _screens = new();
        private static Dictionary<string, UIScreenView> _popups = new();

        private static GameController gameController;

        private static UIScreenView _currentScreen;
        private static UIScreenView _currentPopup;

        public static GameController GameController => gameController;

        public static UIScreenView CurrentScreen => _currentScreen;
        public static UIScreenView CurrentPopup => _currentPopup;

        public static event System.Action<UIScreenView> OnScreenChanged;
        public static event System.Action<UIScreenView> OnPopupShown;
        public static event System.Action<UIScreenView> OnPopupClose;

#region Initialization and Register Methods
        public static void Initialize(GameController controller)
        {
            gameController = controller;
        }

        public static void RegisterScreen(UIScreenView screen)
        {
            if (screen == null || string.IsNullOrEmpty(screen.ScreenId))
                return;

            if (screen.IsPopup)
            {
                if (!_popups.ContainsKey(screen.ScreenId))
                    _popups.Add(screen.ScreenId, screen);

                return;
            }

            if (!_screens.ContainsKey(screen.ScreenId))
                _screens.Add(screen.ScreenId, screen);

            if (screen.StartVisible && _currentScreen == null)
                ShowScreen(screen.ScreenId);
        }

        public static void UnregisterScreen(UIScreenView screen)
        {
            if (screen == null || string.IsNullOrEmpty(screen.ScreenId))
                return;

            if (screen.IsPopup)
            {
                if (_popups.ContainsKey(screen.ScreenId))
                    _popups.Remove(screen.ScreenId);
                
                return;
            }

            if (_screens.ContainsKey(screen.ScreenId))
                _screens.Remove(screen.ScreenId);
        }
#endregion

#region Public Methods
        public static void ShowScreen(string id)
        {
            if (_screens.TryGetValue(id, out var screen))
                ShowScreen(screen);
        }

        public static void ShowScreen(UIScreenView screen)
        {
            if (screen == null)
                return;

            if (screen == _currentScreen)
                return;

            HideCurrentScreen();

            _currentScreen = screen;

            OnScreenChanged?.Invoke(screen);
            screen.Show();
        }

        public static void ShowPopup(string id)
        {
            if (_popups.TryGetValue(id, out var popup))
                ShowPopup(popup);
        }

        public static void ShowPopup(UIScreenView popup)
        {
            if (popup == null)
                return;

            if (popup == _currentPopup)
                return;

            HideCurrentPopup();

            _currentPopup = popup;

            OnPopupShown?.Invoke(popup);
            popup.Show();
        }

        public static void HidePopup(string id)
        {
            if (_popups.TryGetValue(id, out var popup))
                HidePopup(popup);
        }

        public static void HidePopup(UIScreenView popup)
        {
            if (popup == null)
                return;

            if (popup == _currentPopup)
                _currentPopup = null;

            OnPopupClose?.Invoke(popup);
            popup.Hide();
        }

        public static void HideScreen(string id)
        {
            if (_screens.TryGetValue(id, out var screen))
                HideScreen(screen);
        }

        public static void HideScreen(UIScreenView screen)
        {
            if (screen == null)
                return;

            if (_currentScreen == screen)
                _currentScreen = null;

            screen.Hide();
        }

        public static void HideCurrentScreen()
        {
            if (_currentScreen != null)
            {
                _currentScreen.Hide();
                _currentScreen = null;
            }
        }

        public static void HideCurrentPopup()
        {
            if (_currentPopup != null)
            {
                _currentPopup.Hide();
                _currentPopup = null;
            }
        }
#endregion
    }
}
