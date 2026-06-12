using Cysharp.Threading.Tasks;
using Gazeus.DesafioMatch3.Views;
using Gazeus.DesafioMatch3.Controllers;
using System;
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
        private static bool _isTransitioning;

        public static GameController GameController => gameController;

        public static UIScreenView CurrentScreen => _currentScreen;
        public static UIScreenView CurrentPopup => _currentPopup;

        public static event Action<UIScreenView> OnScreenChanged;
        public static event Action<UIScreenView> OnPopupShown;
        public static event Action<UIScreenView> OnPopupClose;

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
                _ = ShowScreen(screen.ScreenId);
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
        public static async UniTask ShowScreen(string id)
        {
            if (_screens.TryGetValue(id, out var screen))
                await ShowScreen(screen);
        }

        public static async UniTask ShowScreen(UIScreenView screen)
        {
            if (screen == null)
                return;

            await RunTransition(async () =>
            {
                if (screen == _currentScreen)
                    return;

                await HideCurrentPopup();
                await HideCurrentScreen();

                _currentScreen = screen;

                OnScreenChanged?.Invoke(screen);
                await screen.ShowAsync();
            });
        }

        public static async UniTask ShowPopup(string id)
        {
            if (_popups.TryGetValue(id, out var popup))
                await ShowPopup(popup);
        }

        public static async UniTask ShowPopup(UIScreenView popup)
        {
            if (popup == null)
                return;

            await RunTransition(async () =>
            {
                if (popup == _currentPopup)
                    return;

                await HideCurrentPopup();

                _currentPopup = popup;

                OnPopupShown?.Invoke(popup);
                await popup.ShowAsync();
            });
        }

        public static async UniTask HidePopup(string id)
        {
            if (_popups.TryGetValue(id, out var popup))
                await HidePopup(popup);
        }

        public static async UniTask HidePopup(UIScreenView popup)
        {
            if (popup == null)
                return;

            await RunTransition(async () =>
            {
                if (popup == _currentPopup)
                    _currentPopup = null;

                OnPopupClose?.Invoke(popup);
                await popup.HideAsync();
            });
        }

        public static async UniTask HideScreen(string id)
        {
            if (_screens.TryGetValue(id, out var screen))
                await HideScreen(screen);
        }

        public static async UniTask HideScreen(UIScreenView screen)
        {
            if (screen == null)
                return;

            await RunTransition(async () =>
            {
                if (_currentScreen == screen)
                _currentScreen = null;

                await screen.HideAsync();
            });
        }

        public static async UniTask HideCurrentScreen()
        {
            if (_currentScreen == null)
                return;

            UIScreenView screen = _currentScreen;
            _currentScreen = null;

            await screen.HideAsync();
        }

        public static async UniTask HideCurrentPopup()
        {
            if (_currentPopup == null)
                return;

            UIScreenView popup = _currentPopup;
            _currentPopup = null;

            OnPopupClose?.Invoke(popup);
            await popup.HideAsync();
        }

        private static async UniTask RunTransition(Func<UniTask> transition)
        {
            await UniTask.WaitUntil(() => !_isTransitioning);

            _isTransitioning = true;

            try
            {
                await transition.Invoke();
            }
            finally
            {
                _isTransitioning = false;
            }
        }
        #endregion
    }
}
