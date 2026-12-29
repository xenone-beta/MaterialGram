using System;
using System.Numerics;
using Telegram.Navigation;
using Windows.UI.Xaml;
using Windows.UI.Xaml.Hosting;
using Windows.UI.Xaml.Media;
using Windows.UI.Xaml.Media.Animation;

namespace Telegram.Common
{
    internal static class MaterialMotion
    {
        public static void Enter(FrameworkElement element, float x, float y, int duration, int delay = 0)
        {
            if (element == null || !PowerSavingPolicy.AreSmoothTransitionsEnabled)
            {
                return;
            }

            ElementCompositionPreview.SetIsTranslationEnabled(element, true);
            var visual = ElementComposition.GetElementVisual(element);
            var compositor = BootStrapper.Current.Compositor;
            var curve = compositor.CreateCubicBezierEasingFunction(new Vector2(0.05f, 0.7f), new Vector2(0.1f, 1));
            var motion = compositor.CreateVector3KeyFrameAnimation();
            var start = new Vector3(x, y, 0);
            motion.InsertKeyFrame(0, start);
            if (delay > 0)
            {
                motion.InsertKeyFrame((float)delay / (duration + delay), start);
            }
            motion.InsertKeyFrame(1, Vector3.Zero, curve);
            motion.Duration = TimeSpan.FromMilliseconds(duration + delay);
            visual.StartAnimation("Translation", motion);
        }

        public static void Feedback(FrameworkElement element, CompositeTransform transform, double initial, double angle)
        {
            if (!PowerSavingPolicy.AreSmoothTransitionsEnabled)
            {
                return;
            }

            var animation = new Storyboard();
            Add(animation, transform, "ScaleX", initial, 1, 320);
            Add(animation, transform, "ScaleY", initial, 1, 320);
            Add(animation, transform, "Rotation", angle, 0, 360);
            if (element != null)
            {
                Add(animation, element, "Opacity", 0.26, 0, 380);
            }
            animation.Begin();
        }

        private static void Add(Storyboard group, DependencyObject target, string property, double from, double to, int milliseconds)
        {
            var animation = new DoubleAnimation
            {
                From = from,
                To = to,
                Duration = TimeSpan.FromMilliseconds(milliseconds),
                EasingFunction = new CubicEase { EasingMode = EasingMode.EaseOut },
                FillBehavior = FillBehavior.Stop
            };
            Storyboard.SetTarget(animation, target);
            Storyboard.SetTargetProperty(animation, property);
            group.Children.Add(animation);
        }
    }
}
