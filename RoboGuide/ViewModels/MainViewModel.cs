using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Input;

namespace RoboGuide.ViewModels
{
    internal class MainViewModel : ViewModelBase
    {
        public string Greeting { get; set; } = "Hello from Fody!";
        public string UserName { get; set; }
        public ICommand ChangeGreetingCommand { get; }

        public MainViewModel()
        {
            ChangeGreetingCommand = new RelayCommand(ChangeGreeting);
        }

        private void ChangeGreeting()
        {
            UserName = "PropertyChanged injected by Fody ✅";
        }
    }
}
