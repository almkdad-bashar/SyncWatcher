using CommunityToolkit.Mvvm.ComponentModel;
using LiveChartsCore.SkiaSharpView.Painting;
using LiveChartsCore.SkiaSharpView;
using SkiaSharp;
using System;
using LiveChartsCore;
using System.Collections.Generic;
using System.Collections.ObjectModel;
using System.Threading.Tasks;
using System.Runtime.Serialization;
using System.Windows.Input;
using System.Linq;
using System.Runtime.InteropServices;

namespace WpfApp1
{
    public partial class MachineViewModel : ObservableObject
    {
        private string selectedColor = "#0000FF";
        public string SelectedColor
        {
            get { return selectedColor; }
            set
            {
                if (selectedColor != value)
                {
                    selectedColor = value;
                    OnPropertyChanged(nameof(SelectedColor));
                    lineSeries.Stroke = new SolidColorPaint(SKColor.Parse(selectedColor));
                }
            }
        }

        private string _InputIPAddress;
        public string InputIPAddress
        {
            get
            {
                return _InputIPAddress;
            }
            set
            {
                _InputIPAddress = value;
                OnPropertyChanging(nameof(InputIPAddress));
                _ = ReadData();
            }
        }
        private bool _VisibleLine = true;
        public bool VisibleLine
        {
            get
            {
                return _VisibleLine;
            }
            set
            {
                _VisibleLine = value;
                if (_VisibleLine == false)
                {
                    lineSeries.IsVisible = false;
                }
                else
                {
                    lineSeries.IsVisible = true;
                }
                OnPropertyChanged(nameof(VisibleLine));

            }
        }





        public bool IsReading { get; set; } = true;
        public int index { get; set; } = 0;

        private async Task ReadData()
        {
            // to keep this sample simple, we run the next infinite loop 
            // in a real application you should stop the loop/task when the view is disposed 

            while (IsReading)
            {
                await Task.Delay(2000);

                // Because we are updating the chart from a different thread 
                // we need to use a lock to access the chart data. 
                // this is not necessary if your changes are made in the UI thread. 
                lock (vm.Sync)
                {
                    CommandRunner runner = new CommandRunner(InputIPAddress);
                    if (runner.dataPoint == null)
                    {
                        continue;
                    }

                    if (index == 0)
                    {

                        highestEntry = vm.GetHigestEntry();
                        _values = new List<double>(Enumerable.Repeat(0.0, highestEntry));
                        lineSeries.Values = _values;
                        vm.Series.Add(lineSeries);
                        index++;
                    }

                    _values.Add(runner.dataPoint.offset);
                    if (_values.Count > 250) _values.RemoveAt(0);

                    // we need to update the separators every time we add a new point 
                    _customAxis.CustomSeparators = GetSeparators();

                }
            }
        }
        private double[] GetSeparators()
        {
            var now = DateTime.Now;

            return new double[]
            {
            now.AddSeconds(-25).Ticks,
            now.AddSeconds(-20).Ticks,
            now.AddSeconds(-15).Ticks,
            now.AddSeconds(-10).Ticks,
            now.AddSeconds(-5).Ticks,
            now.Ticks
            };
        }

        private static string Formatter(DateTime date)
        {
            var secsAgo = (DateTime.Now - date).TotalSeconds;

            return secsAgo < 1
                ? "now"
                : $"{secsAgo:N0}s ago";
        }

        public LineSeries<Double> lineSeries;
        public List<Double> _values = new List<Double>();
        private DateTimeAxis _customAxis;
        public ViewModel vm;
        public ICommand AddMachineCommand { get; }
        public ICommand DeleteMachineCommand { get; }
        public int highestEntry;
        Random random = new Random();

        // Generate a random number between 1 and 1000
        public int objectId { get; }
        public MachineViewModel(ViewModel vm)
        {
            objectId = random.Next(1, 1001);
            AddMachineCommand = new AddMachineCommand(vm);
            DeleteMachineCommand = new DeleteMachineCommand(vm, objectId);

            this.vm = vm;
            CommandRunner cr = new CommandRunner(InputIPAddress);
            lineSeries = new LineSeries<Double>();
            lineSeries.Stroke = new SolidColorPaint(SKColor.Parse(selectedColor));
            lineSeries.LineSmoothness = 1;

            lineSeries.Values = _values;
            lineSeries.Fill = null;
            lineSeries.GeometryFill = null;
            lineSeries.GeometryStroke = null;

            _customAxis = new DateTimeAxis(TimeSpan.FromSeconds(1), Formatter)
            {
                CustomSeparators = GetSeparators(),
                AnimationsSpeed = TimeSpan.FromMilliseconds(0),
                SeparatorsPaint = new SolidColorPaint(SKColors.Black.WithAlpha(100))
            };

            vm.XAxes = new Axis[] { _customAxis };
        }

    }
}