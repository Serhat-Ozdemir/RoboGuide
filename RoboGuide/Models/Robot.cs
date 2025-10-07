using System;
using System.Collections.Generic;
using System.Collections.ObjectModel;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using PropertyChanged;
using static RoboGuide.Models.Robot;

namespace RoboGuide.Models
{
    [AddINotifyPropertyChangedInterface]
    internal class Robot
    {
        public string Status { get; set; }
        public World world { get; set; }
        public CurrentUT currentUT { get; set; }
        public World2 world2 { get; set; }
        public SystemVariables systemVariables { get; set; }
        public RobotTask task { get; set; }
        public ObservableCollection<NumberRegister> NumberRegisters { get; set; }
        public ObservableCollection<PositionRegister> PositionRegisters { get; set; }
        public ObservableCollection<SDOSignal> SDOSignals { get; set; }
        public ObservableCollection<RobotAlarm> alarms { get; set; }
        public Robot()
        {
            this.world = new World();
            this.currentUT = new CurrentUT();
            this.world2 = new World2();
            this.systemVariables = new SystemVariables();
            this.task = new RobotTask();
            this.NumberRegisters = new ObservableCollection<NumberRegister>();
            this.PositionRegisters = new ObservableCollection<PositionRegister>();
            this.SDOSignals = new ObservableCollection<SDOSignal>();
            this.alarms = new ObservableCollection<RobotAlarm>();
        }

        [AddINotifyPropertyChangedInterface]
        public class World
        {
            public int UF { get; set; }
            public int UT { get; set; }

            public ObservableCollection<float> Coordinates { get; set; }

            public string Config { get; set; }

            public ObservableCollection<float> Joints { get; set; }

            public World()
            {
                Coordinates = new ObservableCollection<float>(Enumerable.Repeat(0f, 9));
                Joints = new ObservableCollection<float>(Enumerable.Repeat(0f, 9));
            }
        }

        [AddINotifyPropertyChangedInterface]
        public class CurrentUT
        {
            public int UF { get; set; }
            public int UT { get; set; }

            public ObservableCollection<float> Coordinates { get; set; }

            public string Config { get; set; }

            public ObservableCollection<float> Joints { get; set; }

            public CurrentUT()
            {
                Coordinates = new ObservableCollection<float>(Enumerable.Repeat(0f, 9));
                Joints = new ObservableCollection<float>(Enumerable.Repeat(0f, 9));
            }
        }

        [AddINotifyPropertyChangedInterface]
        public class World2
        {
            public int UF { get; set; }
            public int UT { get; set; }

            public ObservableCollection<float> Coordinates { get; set; }

            public string Config { get; set; }

            public ObservableCollection<float> Joints { get; set; }

            public World2()
            {
                Coordinates = new ObservableCollection<float>(Enumerable.Repeat(0f, 9));
                Joints = new ObservableCollection<float>(Enumerable.Repeat(0f, 9));
            }
        }

        [AddINotifyPropertyChangedInterface]
        public class SystemVariables
        {
            public string SysVarInt { get; set; }
            public int SysVarIntVal { get; set; }
            public string SysVarInt2 { get; set; }
            public int SysVarIntVal2 { get; set; }
            public string SysVarReal { get; set; }
            public float SysVarRealVal { get; set; }
            public string SysVarReal2 { get; set; }
            public float SysVarRealVal2 { get; set; }
            public string SysVarString { get; set; }
            public string SysVarStringVal { get; set; }
            public string VarString { get; set; }
            public string VarStringVal { get; set; }
            public string SysVarPos { get; set; }
            public SysVarProp sysVarProp { get; set; }

            [AddINotifyPropertyChangedInterface]
            public class SysVarProp
            {
                public int UF { get; set; }
                public int UT { get; set; }

                public ObservableCollection<float> Coordinates { get; set; }

                public string Config { get; set; }

                public ObservableCollection<float> Joints { get; set; }

                public SysVarProp()
                {
                    Coordinates = new ObservableCollection<float>(Enumerable.Repeat(0f, 9));
                    Joints = new ObservableCollection<float>(Enumerable.Repeat(0f, 9));
                }
            }

            public SystemVariables()
            {
                this.sysVarProp = new SysVarProp();
            }
        }

        [AddINotifyPropertyChangedInterface]
        public class RobotTask
        {
            public int Index { get; set; }
            public string Program { get; set; }
            public int Line { get; set; }
            public int State { get; set; }
            public string ParentProgram { get; set; }
        }

        [AddINotifyPropertyChangedInterface]
        public class NumberRegister
        {
            public int Index { get; set; }
            public float Value { get; set; }

            public NumberRegister(int index, float value)
            {
                this.Index = index;
                this.Value = value;
            }
        }

        [AddINotifyPropertyChangedInterface]
        public class PositionRegister
        {
            public int Index { get; set; }
            public int UF { get; set; }
            public int UT { get; set; }

            public ObservableCollection<float> Coordinates { get; set; }

            public string Config { get; set; }

            public ObservableCollection<float> Joints { get; set; }

            public PositionRegister(int index)
            {
                this.Index = index;
                Coordinates = new ObservableCollection<float>(Enumerable.Repeat(0f, 9));
                Joints = new ObservableCollection<float>(Enumerable.Repeat(0f, 9));
            }
        }

        [AddINotifyPropertyChangedInterface]
        public class SDOSignal
        {
            public int Index { get; set; }
            public bool Value { get; set; }

            public SDOSignal(int index, bool value)
            {
                this.Index = index;
                this.Value = value;
            }
        }

        [AddINotifyPropertyChangedInterface]
        public class RobotAlarm
        {
            public short intID { get; set; }
            public short intNumber { get; set; }
            public short intCauseID { get; set; }
            public short intCauseNumber { get; set; }
            public short intSeverity { get; set; }
            public string strAlarmMsg { get; set; }
            public string strCauseAlarmMsg { get; set; }
            public string strSeverityMsg { get; set; }
            public DateTime? date { get; set; }

            public RobotAlarm(short intID, short intNumber, short intCauseID, short intCauseNumber, short intSeverity, short intY, short intM, short intD, short intH, short intMn, short intS, string strAlarmMsg, string strCauseAlarmMsg, string strSeverityMsg)
            {
                this.intID = intID;
                this.intNumber = intNumber;
                this.intCauseID = intCauseID;
                this.intCauseNumber = intCauseNumber;
                this.intSeverity = intSeverity;
                this.strAlarmMsg = strAlarmMsg;
                this.strCauseAlarmMsg = strCauseAlarmMsg;
                this.strSeverityMsg = strSeverityMsg;
                try
                {
                    this.date = new DateTime(intY, intM, intD, intH, intMn, intS);
                }
                catch { }

            }
        }
    }
}
