using System.Collections.ObjectModel;
using System.Linq;
using System.Windows;
using System.Windows.Threading;

using LiveChartsCore;
using LiveChartsCore.SkiaSharpView;
using LiveChartsCore.SkiaSharpView.Painting;

using SkiaSharp;


namespace TelemetrySimple
{
    public partial class MainWindow : Window
    {
        // Sensor simulation
        private readonly Random _random = new();
        private readonly DispatcherTimer _timer;


        private double _temperature = 65;

        private double _minTemperature = double.MaxValue;
        private double _maxTemperature = double.MinValue;

        private int _count;


        // Table data
        private readonly ObservableCollection<TelemetryReading> _readings = new();


        // Chart data
        private readonly ObservableCollection<double> _temperatureValues = new();


        public MainWindow()
        {
            InitializeComponent();


            // Connect table
            ReadingsGrid.ItemsSource = _readings;


            // Configure chart
            TemperatureChart.Series = new ISeries[]
            {
                new LineSeries<double>
                {
                    Values = _temperatureValues,

                    Stroke = new SolidColorPaint
                    {
                        Color = SKColors.DeepSkyBlue,
                        StrokeThickness = 3
                    },

                    Fill = null,

                    GeometryStroke = new SolidColorPaint
                    {
                        Color = SKColors.White,
                        StrokeThickness = 2
                    },

                    GeometrySize = 8
                }
            };


            TemperatureChart.XAxes = new[]
            {
                new Axis
                {
                    Labels = null
                }
            };


            TemperatureChart.YAxes = new[]
            {
                new Axis
                {
                    Name = "Temperature °F"
                }
            };


            // Timer
            _timer = new DispatcherTimer
            {
                Interval = TimeSpan.FromMilliseconds(500)
            };

            _timer.Tick += Timer_Tick;
        }



        private void Timer_Tick(object? sender, EventArgs e)
        {

            double previousTemperature = _temperature;


            // Simulate sensor
            _temperature += (_random.NextDouble() * 2 - 1) * 3;


            _count++;



            // ======================
            // Update Chart
            // ======================

            _temperatureValues.Add(
                Math.Round(_temperature, 1)
            );


            // keep last 60 points
            if (_temperatureValues.Count > 60)
            {
                _temperatureValues.RemoveAt(0);
            }



            // ======================
            // Trend
            // ======================

            string trend = "→";


            if (_temperature > previousTemperature)
                trend = "↑";

            else if (_temperature < previousTemperature)
                trend = "↓";




            // ======================
            // Status
            // ======================

            string status = "Normal";


            if (_temperature >= 100)
                status = "Critical";

            else if (_temperature >= 90)
                status = "Warning";




            // ======================
            // Min / Max
            // ======================

            if (_temperature < _minTemperature)
                _minTemperature = _temperature;


            if (_temperature > _maxTemperature)
                _maxTemperature = _temperature;




            // ======================
            // Add table reading
            // ======================

            _readings.Insert(0,
                new TelemetryReading
                {
                    Time = DateTime.Now.ToString("HH:mm:ss"),

                    Temperature = Math.Round(
                        _temperature, 1),

                    Status = status,

                    Trend = trend
                });



            // Keep last 60 readings
            if (_readings.Count > 60)
            {
                _readings.RemoveAt(
                    _readings.Count - 1);
            }




            // ======================
            // Statistics
            // ======================

            double average =
                _readings.Average(
                    r => r.Temperature);



            CurrentTempText.Text =
                $"{_temperature:F1} °F";


            MaxTempText.Text =
                $"{_maxTemperature:F1} °F";


            MinTempText.Text =
                $"{_minTemperature:F1} °F";


            AverageTempText.Text =
                $"{average:F1} °F";


            ReadingCountText.Text =
                _count.ToString();

        }




        private void StartButton_Click(object sender, RoutedEventArgs e)
        {
            _timer.Start();

            StartButton.IsEnabled = false;
            StopButton.IsEnabled = true;
        }




        private void StopButton_Click(object sender, RoutedEventArgs e)
        {
            _timer.Stop();

            StartButton.IsEnabled = true;
            StopButton.IsEnabled = false;
        }

    }
}