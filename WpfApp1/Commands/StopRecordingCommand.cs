using Microsoft.Win32;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows;

namespace WpfApp1.Commands
{
    internal class StopRecordingCommand : CommandBase
    {
        ViewModel ViewModel { get; set; }
        public StopRecordingCommand(ViewModel viewModel)
        {
            this.ViewModel = viewModel;
        }

        public override void Execute(object parameter)
        {
          
        }
    }
}
