using Microsoft.Win32;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows;

namespace WpfApp1
{
    internal class StartRecordingCommand : CommandBase
    {
        ViewModel ViewModel { get; set; }
        
        public StartRecordingCommand(ViewModel viewModel)
        {
            ViewModel = viewModel;
        }


        public override void Execute(object parameter)
        {
            var openFileDialog = new OpenFileDialog
            {
                Title = "Select a folder",
                Filter = "Folders|*.none",
                CheckFileExists = false,
                CheckPathExists = true,
                FileName = "SelectFolder",
            };

            bool? result = openFileDialog.ShowDialog();

            if (result == true)
            {
                string selectedFolder = System.IO.Path.GetDirectoryName(openFileDialog.FileName);
                ViewModel.RecordingPath = selectedFolder;
                ViewModel.StartRecordingEnable = false;      
            }
        }
    }
}
