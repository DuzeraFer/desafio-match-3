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
            ShowScreenAsync(id).Forget();
        }

        public static async UniTask ShowScreenAsync(string id)
        {
            if (_screens.TryGetValue(id, out var screen))
                await ShowScreenAsync(screen);
        }

        public static void ShowScreen(UIScreenView screen)
        {
            ShowScreenAsync(screen).Forget();
        }

        public static async UniTask ShowScreenAsync(UIScreenView screen)
        {
            if (screen == null)
                return;

            await RunTransition(async () =>
            {
                if (screen == _currentScreen)
                    return;

                await HideCurrentPopupInternalAsync();
                await HideCurrentScreenInternalAsync();

                _currentScreen = screen;

                OnScreenChanged?.Invoke(screen);
                await screen.ShowAsync();
            });
        }

        public static void ShowPopup(string id)
        {
            ShowPopupAsync(id).Forget();
        }

        public static async UniTask ShowPopupAsync(string id)
        {
            if (_popups.TryGetValue(id, out var popup))
                await ShowPopupAsync(popup);
        }

        public static void ShowPopup(UIScreenView popup)
        {
            ShowPopupAsync(popup).Forget();
        }

        public static async UniTask ShowPopupAsync(UIScreenView popup)
        {
            if (popup == null)
                return;

            await RunTransition(async () =>
            {
                if (popup == _currentPopup)
                    return;

                await HideCurrentPopupInternalAsync();

                _currentPopup = popup;

                OnPopupShown?.Invoke(popup);
                await popup.ShowAsync();
            });
        }

        public static void HidePopup(string id)
        {
            HidePopupAsync(id).Forget();
        }

        public static async UniTask HidePopupAsync(string id)
        {
            if (_popups.TryGetValue(id, out var popup))
                await HidePopupAsync(popup);
        }

        public static void HidePopup(UIScreenView popup)
        {
            HidePopupAsync(popup).Forget();
        }

        public static async UniTask HidePopupAsync(UIScreenView popup)
        {
            if (popup == null)
                return;

            await RunTransition(async () =>
            {
                await HidePopupInternalAsync(popup);
            });
        }

        public static void HideScreen(string id)
        {
            HideScreenAsync(id).Forget();
        }

        public static async UniTask HideScreenAsync(string id)
        {
            if (_screens.TryGetValue(id, out var screen))
                await HideScreenAsync(screen);
        }

        public static void HideScreen(UIScreenView screen)
        {
            HideScreenAsync(screen).Forget();
        }

        public static async UniTask HideScreenAsync(UIScreenView screen)
        {
            if (screen == null)
                return;

            await RunTransition(async () =>
            {
                await HideScreenInternalAsync(screen);
            });
        }

        public static void HideCurrentScreen()
        {
            HideCurrentScreenAsync().Forget();
        }

        public static async UniTask HideCurrentScreenAsync()
        {
            await RunTransition(HideCurrentScreenInternalAsync);
        }

        public static void HideCurrentPopup()
        {
            HideCurrentPopupAsync().Forget();
        }

        public static async UniTask HideCurrentPopupAsync()
        {
            await RunTransition(HideCurrentPopupInternalAsync);
        }

        private static async UniTask HideCurrentScreenInternalAsync()
        {
            if (_currentScreen == null)
                return;

            UIScreenView screen = _currentScreen;
            _currentScreen = null;

            await screen.HideAsync();
        }

        private static async UniTask HideCurrentPopupInternalAsync()
        {
            if (_currentPopup == null)
                return;

            await HidePopupInternalAsync(_currentPopup);
        }

        private static async UniTask HideScreenInternalAsync(UIScreenView screen)
        {
            if (_currentScreen == screen)
                _currentScreen = null;

            await screen.HideAsync();
        }

        private static async UniTask HidePopupInternalAsync(UIScreenView popup)
        {
            if (popup == _currentPopup)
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
