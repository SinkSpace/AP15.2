using System;
using System.Collections.Generic;
using System.Windows;
using System.Windows.Controls;
using System.Windows.Media;
using System.Windows.Threading;

namespace AP15._2
{
    public partial class MainWindow : Window
    {
        private readonly Random _rnd = new Random();
        private readonly List<Color> _palette = new List<Color>
        {
            Colors.Red, Colors.Green, Colors.Blue, Colors.Orange, Colors.Purple, Colors.Cyan
        };

        private readonly List<Button> _buttons = new List<Button>();
        private readonly DispatcherTimer _timer;

        public MainWindow()
        {
            InitializeComponent();

            CreateGarland();

            _timer = new DispatcherTimer();
            _timer.Interval = TimeSpan.FromSeconds(0.01);
            _timer.Tick += (s, e) => RecolorGarland();
            _timer.Start();
        }

        private void CreateGarland()
        {
            int count = 8; 
            double spacing = 90;

            for (int i = 0; i < count; i++)
            {
                var btn = new Button
                {
                    Width = 80,
                    Height = 40,
                    Content = "😭"
                };

                Canvas.SetLeft(btn, 20 + i * spacing);
                Canvas.SetTop(btn, 60);
                MainCanvas.Children.Add(btn);
                _buttons.Add(btn);
            }

            RecolorGarland(); 
        }

        private void RecolorGarland()
        {
            Color? prevColor = null;

            foreach (var btn in _buttons)
            {
                Color newColor;
                do
                {
                    newColor = _palette[_rnd.Next(_palette.Count)];
                } while (prevColor.HasValue && newColor == prevColor.Value);

                btn.Background = new SolidColorBrush(newColor);
                prevColor = newColor;
            }
        }
    }
}