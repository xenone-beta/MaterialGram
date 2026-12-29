//
// Copyright (c) Fela Ameghino 2015-2026
//
// Distributed under the GNU General Public License v3.0. (See accompanying
// file LICENSE or copy at https://www.gnu.org/licenses/gpl-3.0.txt)
//

using System;
using Telegram.Common;
using Telegram.Controls;
using Telegram.Navigation.Services;
using Telegram.Navigation;
using Telegram.Streams;
using Telegram.ViewModels.Authorization;
using Telegram.ViewModels.Delegates;
using Windows.UI.Composition;
using Windows.UI.Xaml;
using Windows.UI.Xaml.Hosting;
using Windows.UI.Xaml.Input;
using Windows.UI.Xaml.Navigation;

namespace Telegram.Views.Authorization
{
    public sealed partial class AuthorizationPage : CorePage, ISignInDelegate
    {
        public AuthorizationViewModel ViewModel => DataContext as AuthorizationViewModel;

        public AuthorizationPage()
        {
            InitializeComponent();
        }

        private bool _waiting = true;

        private INavigationService _navigationService;

        protected override void OnNavigatedTo(NavigatedEventArgs e)
        {
            ViewModel.Window.SetTitleBar(TitleBar);
            ViewModel.PropertyChanged += OnPropertyChanged;

            // The callers add the entry to go back to only after the navigation has returned.
            _navigationService = Frame?.NavigationService;

            if (_navigationService != null)
            {
                _navigationService.BackStackChanged += OnBackStackChanged;
            }

            UpdateBack();
        }

        protected override void OnNavigatedFrom(NavigatedEventArgs e)
        {
            ViewModel.Window.SetTitleBar(null);
            ViewModel.PropertyChanged -= OnPropertyChanged;

            if (_navigationService != null)
            {
                _navigationService.BackStackChanged -= OnBackStackChanged;
                _navigationService = null;
            }
        }

        private void OnBackStackChanged(object sender, EventArgs e)
        {
            UpdateBack();
        }

        private void UpdateBack()
        {
            Back.Visibility = _navigationService?.CanGoBack is true
                ? Visibility.Visible
                : Visibility.Collapsed;
        }

        protected override void OnLayoutMetricsChanged(SystemOverlayMetrics metrics)
        {
            Back.HorizontalAlignment = metrics.LeftInset > 0
                ? HorizontalAlignment.Right
                : HorizontalAlignment.Left;
        }

        private void OnPropertyChanged(object sender, System.ComponentModel.PropertyChangedEventArgs e)
        {
            switch (e.PropertyName)
            {
                case "PHONE_NUMBER_INVALID":
                    VisualUtilities.ShakeView(PrimaryInput);
                    break;
            }
        }

        private void OnLoaded(object sender, RoutedEventArgs e)
        {
            MaterialMotion.Enter(Logo1Panel, -8, 12, 400);
            MaterialMotion.Enter(Logo2Panel, -8, 12, 400);
            MaterialMotion.Enter(TokenInnerPanel, 0, 16, 320, 55);
            MaterialMotion.Enter(PhoneInnerPanel, 0, 16, 320, 55);
            PrimaryInput.Focus(FocusState.Keyboard);
        }

        private void Countries_SelectionChanged(object sender, EventArgs e)
        {
            PrimaryInput.Focus(FocusState.Keyboard);
        }

        private void PhoneNumber_KeyDown(object sender, KeyRoutedEventArgs e)
        {
            if (e.Key == Windows.System.VirtualKey.Enter)
            {
                ViewModel.SendCommand.Execute(null);
                e.Handled = true;
            }
        }

        private void Switch1_Click(object sender, RoutedEventArgs e)
        {
            _waiting = false;
            TokenPanel.Visibility = Visibility.Collapsed;
            PhonePanel.Visibility = Visibility.Visible;
            MaterialMotion.Enter(PhonePanel, 28, 0, 320);
            MaterialMotion.Enter(Logo2Panel, -16, 12, 400);
            PrimaryInput.Focus(FocusState.Keyboard);
        }

        private void Switch2_Click(object sender, RoutedEventArgs e)
        {
            _waiting = true;
            PhonePanel.Visibility = Visibility.Collapsed;
            TokenPanel.Visibility = Visibility.Visible;
            ViewModel.Switch();
            MaterialMotion.Enter(TokenPanel, -28, 0, 320);
            MaterialMotion.Enter(Logo1Panel, -12, 8, 380);
        }

        public void UpdateQrCodeMode(QrCodeMode mode)
        {
            Logger.Info($"{mode}, waiting: {_waiting}");

            if (mode is QrCodeMode.Loading or QrCodeMode.Primary)
            {
                if (_waiting)
                {
                    TokenPanel.Visibility = Visibility.Visible;
                    PhonePanel.Visibility = Visibility.Collapsed;
                }

                Switch2.Visibility = Visibility.Visible;

                if (mode == QrCodeMode.Loading)
                {
                    TokenPlaceholder.Source = new LocalFileSource("ms-appx:///Assets/Animations/Qr.tgs");
                }
            }
            else if (mode is QrCodeMode.Disabled or QrCodeMode.Secondary)
            {
                TokenPanel.Visibility = Visibility.Collapsed;
                PhonePanel.Visibility = Visibility.Visible;
                Switch2.Visibility = mode == QrCodeMode.Secondary
                    ? Visibility.Visible
                    : Visibility.Collapsed;

                TokenPlaceholder.Source = null;
            }
        }

        public void UpdateQrCode(string code, bool firstTime)
        {
            if (firstTime is false)
            {
                return;
            }

            if (!PowerSavingPolicy.AreSmoothTransitionsEnabled)
            {
                TokenPlaceholder.Source = null;
                return;
            }

            var batch = BootStrapper.Current.Compositor.CreateScopedBatch(CompositionBatchTypes.Animation);
            batch.Completed += (s, args) =>
            {
                TokenPlaceholder.Source = null;
            };

            var opacity = BootStrapper.Current.Compositor.CreateScalarKeyFrameAnimation();
            //opacity.InsertKeyFrame(0.0f, 0);
            //opacity.InsertKeyFrame(1.0f, 1);
            //token.StartAnimation("Opacity", opacity);

            var placeholder = ElementComposition.GetElementVisual(TokenPlaceholder);

            opacity.InsertKeyFrame(0.0f, 1);
            opacity.InsertKeyFrame(1.0f, 0);
            placeholder.StartAnimation("Opacity", opacity);

            batch.End();
        }
    }
}