using GalaSoft.MvvmLight.Messaging;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Runtime.Serialization;
using System.Text;
using System.Threading.Tasks;
using System.Windows;
using Xceed.Wpf.Toolkit.Primitives;

namespace WpfApp1
{
    public class DeleteMachineCommand : CommandBase
    {
        private ViewModel viewModel;
        public int objectId;
        public DeleteMachineCommand(ViewModel viewModel, int Id)
        {
            this.viewModel = viewModel;
            this.objectId = Id;
        }

        public override void Execute(object parameter)
        {
            MachineViewModel deletedMachine = null;

            foreach (MachineViewModel mvm in viewModel.MachineList)
            {
                if (mvm.objectId.Equals(objectId))
                {
                    deletedMachine = mvm;
                }
            }

            if (deletedMachine != null && viewModel.MachineList.Count != 1)
            {
                viewModel.Series.Remove(deletedMachine.lineSeries);
                viewModel.MachineList.Remove(deletedMachine);
            }


        }
    }
}
