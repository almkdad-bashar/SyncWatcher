using System;
using System.Collections.Generic;
using System.Collections.ObjectModel;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using LiveChartsCore;
using LiveChartsCore.Defaults;
using LiveChartsCore.SkiaSharpView;
using LiveChartsCore.SkiaSharpView.Painting;
using SkiaSharp;
using CommunityToolkit.Mvvm.ComponentModel;
using System.Windows.Controls;
using System.Windows;
using CommunityToolkit.Mvvm.Input;
using System.Drawing;
using System.Windows.Input;
using WpfApp1.Commands;

namespace WpfApp1

{
    public partial class ViewModel : ObservableObject
    {

        public ObservableCollection<MachineViewModel> MachineList { get; set; }
        public string RecordingPath = string.Empty;

        private MachineViewModel _selectedMachine;
        public MachineViewModel SelectedMachine
        {
            get { return _selectedMachine; }
            set
            {
                if (_selectedMachine != value)
                {
                    _selectedMachine = value;
                    OnPropertyChanged(nameof(SelectedMachine));
                }
            }
        }

        private bool _StartRecordingEnable = true;
        public bool StartRecordingEnable
        {
            get
            {
                return _StartRecordingEnable;
            }
            set
            {
                _StartRecordingEnable = value;
                OnPropertyChanged(nameof(StartRecordingEnable));
            }
        }   

        public ObservableCollection<ISeries> Series { get; set; }
        public object Sync { get; set; } = new object();
        public Axis[] XAxes { get; set; }
        public ICommand StartRecordingCommand { get; set; }
        public ICommand StopRecordingCommand { get; set; }

        public ViewModel()
        {
            StartRecordingCommand = new StartRecordingCommand(this);
            StopRecordingCommand = new StopRecordingCommand(this);
            Series = new ObservableCollection<ISeries>();
            MachineList = new ObservableCollection<MachineViewModel>();
            MachineList.Add(new MachineViewModel(this));
        }



        public int GetHigestEntry()
        {
            int max = 0;
            foreach (MachineViewModel machine in MachineList)
            {
                if (max < machine._values.Count)
                {
                    max = machine._values.Count;
                }
            }
            return max;
        }
    }
}
