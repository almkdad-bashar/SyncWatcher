using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace WpfApp1
{
    internal class AddMachineCommand : CommandBase
    {
        private ViewModel viewModel;
        public AddMachineCommand(ViewModel viewModel)
        {
            this.viewModel = viewModel;
        }

        public override void Execute(object parameter)
        {
            viewModel.MachineList.Add(new MachineViewModel(viewModel));
        }
    }
}
