using System;
using System.Collections.Generic;
using System.Linq;
using System.Reflection;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Input;
using Microsoft.VisualBasic;
using RoboGuide.Models;
using RoboGuide.Services;
using static RoboGuide.Models.Robot;

namespace RoboGuide.ViewModels
{
    internal class RobotViewModel
    {
        public Robot Robot { get; }
        public ICommand SendCommandCommand { get; }
        public ICommand ConnectCommand { get; }
        public ICommand DisconnectCommand { get; }
        public ICommand ChangeNumberRegisterCommand { get; }
        public ICommand UpdateSDOCommand { get; }


        private readonly RobotService _service;




        public RobotViewModel()
        {
            Robot = new Robot();
            _service = new RobotService(Robot);
            SendCommandCommand = new RelayCommand(SendCommand);
            //ConnectCommand = new RelayCommand(async () => await ConnectAsync());
            ConnectCommand = new RelayCommand(ConnectAsync);
            DisconnectCommand = new RelayCommand(Disconnect);
            ChangeNumberRegisterCommand = new RelayCommand(ChangeNumberRegister);
            UpdateSDOCommand = new RelayCommand(OnSDOChanged);


        }

        private void SendCommand()
        {
            _service.SendCommandAsync("MOVE HOME");
        }

        private void ConnectAsync()
        {
            _service.ConnectAsync("12"); // start background updates
        }

        private void Disconnect()
        {
            _service.msubDisconnected(); // start background updates
        }

        private void ChangeNumberRegister(object parameter)
        {
            if (parameter is int reg)
            {
                string input = Interaction.InputBox(
                    $"Enter new value for Register #{reg}:",
                    "Edit Number Register",
                    Robot.NumberRegisters[reg - 1].Value.ToString());


                if (reg <= 5)
                {
                    if (int.TryParse(input, out int newVal))
                    {
                        int[] vals = new int[1];
                        vals[0] = newVal;
                        _service.setNumRegister(reg, vals);
                    }

                }
                else
                {
                    if (float.TryParse(input, out float newVal))
                    {
                        float[] vals = new float[1];
                        vals[0] = newVal;
                        _service.setNumRegister(reg, vals);
                    }
                }


            }
        }

        private void OnSDOChanged(object index)
        {
            if (!Robot.SDOSignals[(int)index - 1].Value)
                _service.setSDOs((int)index, 0);
                
            else
                _service.setSDOs((int)index, 1);

        }
    }
}
