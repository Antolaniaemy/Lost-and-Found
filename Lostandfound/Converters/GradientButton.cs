using Microsoft.Maui.Controls;
using Microsoft.Maui.Graphics;

namespace Lostandfound.Converters
{
    public class GradientButton : Button
    {
        public static readonly BindableProperty StartColorProperty =
            BindableProperty.Create(nameof(StartColor), typeof(Color), typeof(GradientButton), Colors.Transparent);

        public static readonly BindableProperty EndColorProperty =
            BindableProperty.Create(nameof(EndColor), typeof(Color), typeof(GradientButton), Colors.Transparent);

        public Color StartColor
        {
            get => (Color)GetValue(StartColorProperty);
            set => SetValue(StartColorProperty, value);
        }

        public Color EndColor
        {
            get => (Color)GetValue(EndColorProperty);
            set => SetValue(EndColorProperty, value);
        }

        protected override void OnParentSet()
        {
            base.OnParentSet();
            this.Background = new LinearGradientBrush
            {
                StartPoint = new Point(0, 0),
                EndPoint = new Point(1, 0),
                GradientStops = new GradientStopCollection
                {
                    new GradientStop { Color = StartColor, Offset = 0 },
                    new GradientStop { Color = EndColor, Offset = 1 }
                }
            };
        }
    }
}