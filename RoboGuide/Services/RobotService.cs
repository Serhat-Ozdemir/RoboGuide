using System;
using System.Collections.Generic;
using System.Diagnostics;
using System.Linq;
using System.Net.Sockets;
using System.Text;
using System.Threading.Tasks;
using System.Windows;
using System.Windows.Input;
using Microsoft.VisualBasic;
using RoboGuide.Models;

namespace RoboGuide.Services
{

    internal class RobotService
    {
        public string HostName;

        private const string cnstApp = "frrjiftest";
        private const string cnstSection = "setting";

        private Random rnd = new Random();

        private FRRJIf.Core mobjCore;
        private FRRJIf.DataTable mobjDataTable;
        private FRRJIf.DataTable mobjDataTable2;
        private FRRJIf.DataCurPos mobjCurPos;
        private FRRJIf.DataCurPos mobjCurPosUF;
        private FRRJIf.DataCurPos mobjCurPos2;
        private FRRJIf.DataTask mobjTask;
        private FRRJIf.DataTask mobjTaskIgnoreMacro;
        private FRRJIf.DataTask mobjTaskIgnoreKarel;
        private FRRJIf.DataTask mobjTaskIgnoreMacroKarel;
        private FRRJIf.DataPosReg mobjPosReg;
        private FRRJIf.DataPosReg mobjPosReg2;
        private FRRJIf.DataPosRegXyzwpr mobjPosRegXyzwpr;
        private FRRJIf.DataPosRegMG mobjPosRegMG;
        private FRRJIf.DataSysVar mobjSysVarInt;
        private FRRJIf.DataSysVar mobjSysVarInt2;
        private FRRJIf.DataSysVar mobjSysVarReal;
        private FRRJIf.DataSysVar mobjSysVarReal2;
        private FRRJIf.DataSysVar mobjSysVarString;
        private FRRJIf.DataSysVarPos mobjSysVarPos;
        private FRRJIf.DataSysVar[] mobjSysVarIntArray;
        private FRRJIf.DataNumReg mobjNumReg;
        private FRRJIf.DataNumReg mobjNumReg2;
        private FRRJIf.DataNumReg mobjNumReg3;
        private FRRJIf.DataAlarm mobjAlarm;
        private FRRJIf.DataAlarm mobjAlarmCurrent;
        private FRRJIf.DataSysVar mobjVarString;
        private FRRJIf.DataString mobjStrReg;
        private FRRJIf.DataString mobjStrRegComment;


        private readonly Robot _robot;

        private bool _keepRunning;

        public RobotService(Robot robot)
        {
            _robot = robot;
        }

        public bool ConnectAsync(string ip)
        {
            bool blnRes = false;
            string strHost = null;
            int lngTmp = 0;

            try
            {
                _robot.Status = "Connecting...";

                mobjCore = new FRRJIf.Core();

                // You need to set data table before connecting.
                mobjDataTable = mobjCore.DataTable;

                {
                    mobjAlarm = mobjDataTable.AddAlarm(FRRJIf.FRIF_DATA_TYPE.ALARM_LIST, 5, 0);
                    mobjAlarmCurrent = mobjDataTable.AddAlarm(FRRJIf.FRIF_DATA_TYPE.ALARM_CURRENT, 1, 0);
                    mobjCurPos = mobjDataTable.AddCurPos(FRRJIf.FRIF_DATA_TYPE.CURPOS, 1);
                    mobjCurPosUF = mobjDataTable.AddCurPosUF(FRRJIf.FRIF_DATA_TYPE.CURPOS, 1, 15);
                    mobjCurPos2 = mobjDataTable.AddCurPos(FRRJIf.FRIF_DATA_TYPE.CURPOS, 2);
                    mobjTask = mobjDataTable.AddTask(FRRJIf.FRIF_DATA_TYPE.TASK, 1);
                    mobjTaskIgnoreMacro = mobjDataTable.AddTask(FRRJIf.FRIF_DATA_TYPE.TASK_IGNORE_MACRO, 1);
                    mobjTaskIgnoreKarel = mobjDataTable.AddTask(FRRJIf.FRIF_DATA_TYPE.TASK_IGNORE_KAREL, 1);
                    mobjTaskIgnoreMacroKarel = mobjDataTable.AddTask(FRRJIf.FRIF_DATA_TYPE.TASK_IGNORE_MACRO_KAREL, 1);
                    mobjPosReg = mobjDataTable.AddPosReg(FRRJIf.FRIF_DATA_TYPE.POSREG, 1, 1, 10);
                    mobjPosReg2 = mobjDataTable.AddPosReg(FRRJIf.FRIF_DATA_TYPE.POSREG, 2, 1, 4);
                    mobjSysVarInt = mobjDataTable.AddSysVar(FRRJIf.FRIF_DATA_TYPE.SYSVAR_INT, "$FAST_CLOCK");
                    mobjSysVarInt2 = mobjDataTable.AddSysVar(FRRJIf.FRIF_DATA_TYPE.SYSVAR_INT, "$TIMER[10].$TIMER_VAL");
                    mobjSysVarReal = mobjDataTable.AddSysVar(FRRJIf.FRIF_DATA_TYPE.SYSVAR_REAL, "$MOR_GRP[1].$CURRENT_ANG[1]");
                    mobjSysVarReal2 = mobjDataTable.AddSysVar(FRRJIf.FRIF_DATA_TYPE.SYSVAR_REAL, "$DUTY_TEMP");
                    mobjSysVarString = mobjDataTable.AddSysVar(FRRJIf.FRIF_DATA_TYPE.SYSVAR_STRING, "$TIMER[10].$COMMENT");
                    mobjSysVarPos = mobjDataTable.AddSysVarPos(FRRJIf.FRIF_DATA_TYPE.SYSVAR_POS, "$MNUTOOL[1,1]");
                    mobjVarString = mobjDataTable.AddSysVar(FRRJIf.FRIF_DATA_TYPE.SYSVAR_STRING, "$[HTTPKCL]CMDS[1]");
                    mobjNumReg = mobjDataTable.AddNumReg(FRRJIf.FRIF_DATA_TYPE.NUMREG_INT, 1, 10);
                    mobjNumReg2 = mobjDataTable.AddNumReg(FRRJIf.FRIF_DATA_TYPE.NUMREG_REAL, 11, 20);
                    mobjPosRegXyzwpr = mobjDataTable.AddPosRegXyzwpr(FRRJIf.FRIF_DATA_TYPE.POSREG_XYZWPR, 1, 1, 10);
                    mobjPosRegMG = mobjDataTable.AddPosRegMG(FRRJIf.FRIF_DATA_TYPE.POSREGMG, "C,J6", 1, 10);
                    mobjStrReg = mobjDataTable.AddString(FRRJIf.FRIF_DATA_TYPE.STRREG, 1, 3);
                    mobjStrRegComment = mobjDataTable.AddString(FRRJIf.FRIF_DATA_TYPE.STRREG_COMMENT, 1, 3);
                    Debug.Assert(mobjStrRegComment != null);
                }

                // 2nd data table.
                // You must not set the first data table.
                mobjDataTable2 = mobjCore.DataTable2;
                mobjNumReg3 = mobjDataTable2.AddNumReg(FRRJIf.FRIF_DATA_TYPE.NUMREG_INT, 1, 5);
                mobjSysVarIntArray = new FRRJIf.DataSysVar[10];
                mobjSysVarIntArray[0] = mobjDataTable2.AddSysVar(FRRJIf.FRIF_DATA_TYPE.SYSVAR_INT, "$TIMER[1].$TIMER_VAL");
                mobjSysVarIntArray[1] = mobjDataTable2.AddSysVar(FRRJIf.FRIF_DATA_TYPE.SYSVAR_INT, "$TIMER[2].$TIMER_VAL");
                mobjSysVarIntArray[2] = mobjDataTable2.AddSysVar(FRRJIf.FRIF_DATA_TYPE.SYSVAR_INT, "$TIMER[3].$TIMER_VAL");
                mobjSysVarIntArray[3] = mobjDataTable2.AddSysVar(FRRJIf.FRIF_DATA_TYPE.SYSVAR_INT, "$TIMER[4].$TIMER_VAL");
                mobjSysVarIntArray[4] = mobjDataTable2.AddSysVar(FRRJIf.FRIF_DATA_TYPE.SYSVAR_INT, "$TIMER[5].$TIMER_VAL");
                mobjSysVarIntArray[5] = mobjDataTable2.AddSysVar(FRRJIf.FRIF_DATA_TYPE.SYSVAR_INT, "$TIMER[6].$TIMER_VAL");
                mobjSysVarIntArray[6] = mobjDataTable2.AddSysVar(FRRJIf.FRIF_DATA_TYPE.SYSVAR_INT, "$TIMER[7].$TIMER_VAL");
                mobjSysVarIntArray[7] = mobjDataTable2.AddSysVar(FRRJIf.FRIF_DATA_TYPE.SYSVAR_INT, "$TIMER[8].$TIMER_VAL");
                mobjSysVarIntArray[8] = mobjDataTable2.AddSysVar(FRRJIf.FRIF_DATA_TYPE.SYSVAR_INT, "$TIMER[9].$TIMER_VAL");
                mobjSysVarIntArray[9] = mobjDataTable2.AddSysVar(FRRJIf.FRIF_DATA_TYPE.SYSVAR_INT, "$TIMER[10].$TIMER_VAL");

                //get host name
                if (string.IsNullOrEmpty(HostName))
                {
                    strHost = Interaction.GetSetting(cnstApp, cnstSection, "HostName", "");
                    strHost = Interaction.InputBox("Please input robot host name", "frrjiftest", strHost, 0, 0);
                    if (string.IsNullOrEmpty(strHost))
                    {
                        System.Environment.Exit(0);
                    }
                    Interaction.SaveSetting(cnstApp, cnstSection, "HostName", strHost);
                    HostName = strHost;
                }
                else
                {
                    strHost = HostName;
                }

                //get time out value
                lngTmp = Convert.ToInt32(Interaction.GetSetting(cnstApp, cnstSection, "TimeOut", "-1"));

                //connect
                if (lngTmp > 0)
                    mobjCore.TimeOutValue = lngTmp;
                blnRes = mobjCore.Connect(strHost);
                if (blnRes == false)
                {
                    msubDisconnected();
                }
                else
                {
                    msubConnected();
                }
                //_ = MonitorRobotAsync();
                return true;
            }
            catch (Exception ex)
            {
                _keepRunning = false;
                _robot.Status = $"Connection failed: {ex.Message}";
                return false;
            }

        }

        private void msubConnected()
        {

            _keepRunning = true;
            _robot.Status = "Connected to " + HostName;
            _ = MonitorRobotAsync();
            //msubSetTestControls(true);
        }


        public void msubDisconnected()
        {
            _keepRunning = false;
            _robot.Status = "Connect Failed to " + HostName;
            if (mobjCore == null)
            {
                return;
            }
            msubClearVars();

            //msubSetTestControls(false);

        }

        public void setNumRegister(int index, float[] value)
        {

            mobjNumReg2.SetValues(index, value, 1);

        }

        public void setNumRegister(int index, int[] value)
        {
            mobjNumReg.SetValues(index, value, 1);

        }

        public void setSDOs(int index, int value)
        {
            Array intVal = new short[1];
            intVal.SetValue((short)value, 0);
            mobjCore.WriteSDO(index, ref intVal, 1);
        }
        private void msubClearVars()
        {

            mobjCore.Disconnect();

            mobjCore = null;
            mobjDataTable = null;
            mobjDataTable2 = null;
            mobjAlarm = null;
            mobjAlarmCurrent = null;
            mobjCurPos = null;
            mobjCurPos2 = null;
            mobjTask = null;
            mobjTaskIgnoreMacro = null;
            mobjTaskIgnoreKarel = null;
            mobjTaskIgnoreMacroKarel = null;
            mobjPosReg = null;
            mobjPosReg2 = null;
            mobjSysVarInt = null;
            mobjSysVarReal = null;
            mobjSysVarReal2 = null;
            mobjSysVarString = null;
            mobjSysVarPos = null;
            mobjNumReg = null;
            mobjNumReg2 = null;
            mobjNumReg3 = null;
            mobjVarString = null;
            mobjStrReg = null;
            mobjStrRegComment = null;
            for (int ii = mobjSysVarIntArray.GetLowerBound(0); ii <= mobjSysVarIntArray.GetUpperBound(0); ii++)
            {
                mobjSysVarIntArray[ii] = null;
            }

        }

        private async Task MonitorRobotAsync()
        {

            int ii = 0;
            string strTmp = null;
            double dblTime = 0;
            object vntValue = null;
            Array xyzwpr = new float[9];
            Array config = new short[7];
            Array joint = new float[9];
            short intUF = 0;
            short intUT = 0;
            short intValidC = 0;
            short intValidJ = 0;
            string strProg = "";
            short intLine = 0;
            short intState = 0;
            string strParentProg = "";
            Array intSDO = new short[100];
            Array intSDO2 = new short[100];
            Array intSDO3 = new short[100];
            Array intSDI = new short[10];
            Array intRDO = new short[10];
            Array intRDI = new short[10];
            Array intSO = new short[10];
            Array intSI = new short[10];
            Array intUO = new short[10];
            Array intUI = new short[10];
            Array lngAO = new int[3];
            Array lngAI = new int[3];
            Array lngGO = new int[3];
            Array lngGO2 = new int[3];
            Array lngGI = new int[3];
            Array intWO = new short[5];
            Array intWI = new short[5];
            Array intWSI = new short[5];
            bool blnDT = false;
            bool blnSDO = false;
            bool blnSDO2 = false;
            bool blnSDO3 = false;
            bool blnSDI = false;
            bool blnRDO = false;
            bool blnRDI = false;
            bool blnSO = false;
            bool blnSI = false;
            bool blnUO = false;
            bool blnUI = false;
            bool blnGO = false;
            bool blnGO2 = false;
            bool blnGI = false;
            string strValue = "";


            while (_keepRunning)
            {
                try
                {
                    //check
                    if (mobjCore == null)
                    {
                        return;
                    }

                    //Refresh data table
                    blnDT = mobjDataTable.Refresh();
                    if (blnDT == false)
                    {
                        msubDisconnected();
                        return;
                    }

                    //read SDO
                    blnSDO = mobjCore.ReadSDO(1, ref intSDO, 100);
                    if (blnSDO == false)
                    {
                        msubDisconnected();
                        return;
                    }
                    blnSDO2 = mobjCore.ReadSDO(10001, ref intSDO2, 100);
                    if (blnSDO2 == false)
                    {
                        msubDisconnected();
                        return;
                    }
                    blnSDO3 = mobjCore.ReadSDO(11001, ref intSDO3, 100);
                    if (blnSDO3 == false)
                    {
                        msubDisconnected();
                        return;
                    }

                    //read SDI
                    blnSDI = mobjCore.ReadSDI(1, ref intSDI, 10);
                    if (blnSDI == false)
                    {
                        msubDisconnected();
                        return;
                    }

                    //read RDO
                    blnRDO = mobjCore.ReadRDO(1, ref intRDO, 8);
                    if (blnRDO == false)
                    {
                        msubDisconnected();
                        return;
                    }

                    //read RDI
                    blnRDI = mobjCore.ReadRDI(1, ref intRDI, 8);
                    if (blnRDI == false)
                    {
                        msubDisconnected();
                        return;
                    }

                    //read SO
                    blnSO = mobjCore.ReadSO(0, ref intSO, 9);
                    if (blnSO == false)
                    {
                        msubDisconnected();
                        return;
                    }

                    //read SI
                    blnSI = mobjCore.ReadSI(0, ref intSI, 9);
                    if (blnSI == false)
                    {
                        msubDisconnected();
                        return;
                    }

                    //read UO
                    blnUO = mobjCore.ReadUO(1, ref intUO, 10);
                    if (blnUO == false)
                    {
                        msubDisconnected();
                        return;
                    }

                    //read UI
                    blnUI = mobjCore.ReadUI(1, ref intUI, 10);
                    if (blnUI == false)
                    {
                        msubDisconnected();
                        return;
                    }

                    //read GO
                    blnGO = mobjCore.ReadGO(1, ref lngGO, 3);
                    if (blnGO == false)
                    {
                        msubDisconnected();
                        return;
                    }
                    blnGO2 = mobjCore.ReadGO(10001, ref lngGO2, 3);
                    if (blnGO2 == false)
                    {
                        msubDisconnected();
                        return;
                    }

                    //read GI
                    blnGI = mobjCore.ReadGI(1, ref lngGI, 3);
                    if (blnGI == false)
                    {
                        msubDisconnected();
                        return;
                    }

                    //read AO. Offset 1000 for AO
                    if (mobjCore.ReadGO(1000 + 1, ref lngAO, 3) == false)
                    {
                        msubDisconnected();
                        return;
                    }

                    //read AI. Offset 1000 for AO
                    if (mobjCore.ReadGI(1000 + 1, ref lngAI, 2) == false)
                    {
                        msubDisconnected();
                        return;
                    }

                    //read WO. Offset 8000 for WO
                    if (mobjCore.ReadSDO(8001, ref intWO, 5) == false)
                    {
                        msubDisconnected();
                        return;
                    }

                    //read WI. Offset 8000 for WI
                    if (mobjCore.ReadSDI(8001, ref intWI, 5) == false)
                    {
                        msubDisconnected();
                        return;
                    }

                    //read WSI. Offset 8400 for WI
                    if (mobjCore.ReadSDI(8401, ref intWSI, 1) == false)
                    {
                        msubDisconnected();
                        return;
                    }


                    //Curren Position Group 1 World
                    {
                        if (mobjCurPos.GetValue(ref xyzwpr, ref config, ref joint, ref intUF, ref intUT, ref intValidC, ref intValidJ))
                        {
                            mstrPosWorld(ref xyzwpr, ref config, ref joint, intValidC, intValidJ, intUF, intUT);
                        }
                        else
                        {

                        }
                    }
                    //Curren Position Group 1 User Tool
                    {
                        if (mobjCurPosUF.GetValue(ref xyzwpr, ref config, ref joint, ref intUF, ref intUT, ref intValidC, ref intValidJ))
                        {
                            mstrPosCurUT(ref xyzwpr, ref config, ref joint, intValidC, intValidJ, intUF, intUT);
                        }
                        else
                        {

                        }
                    }
                    //Curren Position Group 2 World
                    {
                        if (mobjCurPos2.GetValue(ref xyzwpr, ref config, ref joint, ref intUF, ref intUT, ref intValidC, ref intValidJ))
                        {
                            mstrPosWorld2(ref xyzwpr, ref config, ref joint, intValidC, intValidJ, intUF, intUT);
                        }
                        else
                        {

                        }
                    }
                    //System Variables
                    {
                        if (mobjSysVarInt.GetValue(ref vntValue) == true)
                        {
                            _robot.systemVariables.SysVarInt = mobjSysVarInt.SysVarName;
                            _robot.systemVariables.SysVarIntVal = (int)vntValue;
                        }
                        else
                        {

                        }
                    }
                    {
                        if (mobjSysVarInt2.GetValue(ref vntValue) == true)
                        {
                            _robot.systemVariables.SysVarInt2 = mobjSysVarInt2.SysVarName;
                            _robot.systemVariables.SysVarIntVal2 = (int)vntValue;
                        }
                        else
                        {

                        }
                    }
                    {
                        if (mobjSysVarReal.GetValue(ref vntValue) == true)
                        {
                            _robot.systemVariables.SysVarReal = mobjSysVarReal.SysVarName;
                            _robot.systemVariables.SysVarRealVal = (float)vntValue;
                        }
                        else
                        {

                        }
                    }
                    {
                        if (mobjSysVarReal2.GetValue(ref vntValue) == true)
                        {
                            _robot.systemVariables.SysVarReal2 = mobjSysVarReal2.SysVarName;
                            _robot.systemVariables.SysVarRealVal2 = (float)vntValue;
                        }
                        else
                        {

                        }
                    }
                    {
                        if (mobjSysVarString.GetValue(ref vntValue) == true)
                        {
                            _robot.systemVariables.SysVarString = mobjSysVarString.SysVarName;
                            _robot.systemVariables.SysVarStringVal = (string)vntValue;
                        }
                        else
                        {

                        }
                    }
                    {
                        if (mobjSysVarPos.GetValue(ref xyzwpr, ref config, ref joint, ref intUF, ref intUT, ref intValidC, ref intValidJ))
                        {
                            mstrPosWorldSysVar(ref xyzwpr, ref config, ref joint, intValidC, intValidJ, intUF, intUT);
                            _robot.systemVariables.SysVarPos = mobjSysVarPos.SysVarName;

                        }
                        else
                        {

                        }
                    }
                    {
                        if (mobjVarString.GetValue(ref vntValue))
                        {
                            _robot.systemVariables.VarString = mobjVarString.SysVarName;
                            _robot.systemVariables.VarStringVal = (string)vntValue;
                        }
                        else
                        {

                        }
                    }
                    //Task
                    {
                        if (mobjTask.GetValue(ref strProg, ref intLine, ref intState, ref strParentProg))
                        {
                            mstrTask(mobjTask.Index, strProg, intLine, intState, strParentProg);
                        }
                        else
                        {

                        }
                    }
                    //Number Registers
                    {
                        for (ii = mobjNumReg.StartIndex; ii <= mobjNumReg.EndIndex; ii++)
                        {
                            if (mobjNumReg.GetValue(ii, ref vntValue) == true)
                            {
                                if (_robot.NumberRegisters.Any(r => r.Index == ii))
                                    _robot.NumberRegisters[ii - 1].Value = Convert.ToSingle(vntValue);
                                else
                                    _robot.NumberRegisters.Add(new Robot.NumberRegister(ii, Convert.ToSingle(vntValue)));
                            }
                            else
                            {

                            }
                        }
                    }
                    {
                        for (ii = mobjNumReg2.StartIndex; ii <= mobjNumReg2.EndIndex; ii++)
                        {
                            if (mobjNumReg2.GetValue(ii, ref vntValue) == true)
                            {
                                if (_robot.NumberRegisters.Any(r => r.Index == ii))
                                    _robot.NumberRegisters[ii - 1].Value = Convert.ToSingle(vntValue);
                                else
                                    _robot.NumberRegisters.Add(new Robot.NumberRegister(ii, Convert.ToSingle(vntValue)));
                            }
                            else
                            {

                            }
                        }
                    }

                    //Position Registers
                    {
                        for (ii = mobjPosReg.StartIndex; ii <= mobjPosReg.EndIndex; ii++)
                        {
                            if (mobjPosReg.GetValue(ii, ref xyzwpr, ref config, ref joint, ref intUF, ref intUT, ref intValidC, ref intValidJ))
                            {
                                if (_robot.PositionRegisters.Any(r => r.Index == ii))
                                    mstrPosRegister(ref xyzwpr, ref config, ref joint, intValidC, intValidJ, intUF, intUT, ii);
                                else
                                {
                                    _robot.PositionRegisters.Add(new Robot.PositionRegister(ii));
                                    mstrPosRegister(ref xyzwpr, ref config, ref joint, intValidC, intValidJ, intUF, intUT, ii);
                                }

                            }
                            else
                            {
                                strTmp = strTmp + "PR[" + ii + "] : Error!!! \r\n";
                            }
                        }
                    }

                    //SDO Sıgnals
                    {
                        mstrIO("SDO", 1, 100, ref intSDO);
                    }

                    //Alarms
                    {
                        for (ii = 1; ii <= 5; ii++)
                        {
                            mstrAlarm(ref mobjAlarm, ii);
                        }

                        for (ii = 1; ii <= 1; ii++)
                        {
                            mstrCurAlarm(ref mobjAlarmCurrent, ii);
                        }
                    }
                }

                catch (Exception ex)
                {
                    _robot.Status = $"Error: {ex.Message}";
                    msubDisconnected();
                }
                await Task.Delay(100); // 🟢 yield back to UI thread every 200ms

            }
        }
        private void mstrPosWorld(ref Array xyzwpr, ref Array config, ref Array joint, short intValidC, short intValidJ, int UF, int UT)
        {
            int ii = 0;
            _robot.world.UF = UF;
            _robot.world.UT = UT;
            if (intValidC != 0)
            {
                //5
                for (ii = 0; ii <= 8; ii++)
                {
                    _robot.world.Coordinates[ii] = (float)xyzwpr.GetValue(ii);
                }

                string tmp = "";
                if ((short)config.GetValue(0) != 0)
                {
                    tmp = tmp + "F ";
                }
                else
                {
                    tmp = tmp + "N ";
                }
                if ((short)config.GetValue(1) != 0)
                {
                    tmp = tmp + "L ";
                }
                else
                {
                    tmp = tmp + "R ";
                }
                if ((short)config.GetValue(2) != 0)
                {
                    tmp = tmp + "U ";
                }
                else
                {
                    tmp = tmp + "D ";
                }
                if ((short)config.GetValue(3) != 0)
                {
                    tmp = tmp + "T ";
                }
                else
                {
                    tmp = tmp + "B ";
                }
                tmp = tmp + String.Format("{0}, {1}, {2}\r\n", config.GetValue(4), config.GetValue(5), config.GetValue(6));
                _robot.world.Config = tmp;
            }

            if (intValidJ != 0)
            {
                //5
                for (ii = 0; ii <= 8; ii++)
                {
                    _robot.world.Joints[ii] = (float)xyzwpr.GetValue(ii);
                }
            }

        }

        private void mstrPosCurUT(ref Array xyzwpr, ref Array config, ref Array joint, short intValidC, short intValidJ, int UF, int UT)
        {
            int ii = 0;

            _robot.currentUT.UF = UF;
            _robot.currentUT.UT = UT;
            if (intValidC != 0)
            {
                //5
                for (ii = 0; ii <= 8; ii++)
                {
                    _robot.currentUT.Coordinates[ii] = (float)xyzwpr.GetValue(ii);
                }

                string tmp = "";
                if ((short)config.GetValue(0) != 0)
                {
                    tmp = tmp + "F ";
                }
                else
                {
                    tmp = tmp + "N ";
                }
                if ((short)config.GetValue(1) != 0)
                {
                    tmp = tmp + "L ";
                }
                else
                {
                    tmp = tmp + "R ";
                }
                if ((short)config.GetValue(2) != 0)
                {
                    tmp = tmp + "U ";
                }
                else
                {
                    tmp = tmp + "D ";
                }
                if ((short)config.GetValue(3) != 0)
                {
                    tmp = tmp + "T ";
                }
                else
                {
                    tmp = tmp + "B ";
                }
                tmp = tmp + String.Format("{0}, {1}, {2}\r\n", config.GetValue(4), config.GetValue(5), config.GetValue(6));
                _robot.currentUT.Config = tmp;
            }

            if (intValidJ != 0)
            {
                //5
                for (ii = 0; ii <= 8; ii++)
                {
                    _robot.currentUT.Joints[ii] = (float)xyzwpr.GetValue(ii);
                }
            }


        }

        private void mstrPosWorld2(ref Array xyzwpr, ref Array config, ref Array joint, short intValidC, short intValidJ, int UF, int UT)
        {
            int ii = 0;

            _robot.world2.UF = UF;
            _robot.world2.UT = UT;
            if (intValidC != 0)
            {
                //5
                for (ii = 0; ii <= 8; ii++)
                {
                    _robot.world2.Coordinates[ii] = (float)xyzwpr.GetValue(ii);
                }

                string tmp = "";
                if ((short)config.GetValue(0) != 0)
                {
                    tmp = tmp + "F ";
                }
                else
                {
                    tmp = tmp + "N ";
                }
                if ((short)config.GetValue(1) != 0)
                {
                    tmp = tmp + "L ";
                }
                else
                {
                    tmp = tmp + "R ";
                }
                if ((short)config.GetValue(2) != 0)
                {
                    tmp = tmp + "U ";
                }
                else
                {
                    tmp = tmp + "D ";
                }
                if ((short)config.GetValue(3) != 0)
                {
                    tmp = tmp + "T ";
                }
                else
                {
                    tmp = tmp + "B ";
                }
                tmp = tmp + String.Format("{0}, {1}, {2}\r\n", config.GetValue(4), config.GetValue(5), config.GetValue(6));
                _robot.world2.Config = tmp;
            }

            if (intValidJ != 0)
            {
                //5
                for (ii = 0; ii <= 8; ii++)
                {
                    _robot.world2.Joints[ii] = (float)xyzwpr.GetValue(ii);
                }
            }

        }

        private void mstrPosWorldSysVar(ref Array xyzwpr, ref Array config, ref Array joint, short intValidC, short intValidJ, int UF, int UT)
        {
            int ii = 0;

            _robot.systemVariables.sysVarProp.UF = UF;
            _robot.systemVariables.sysVarProp.UT = UT;
            if (intValidC != 0)
            {
                //5
                for (ii = 0; ii <= 8; ii++)
                {
                    _robot.systemVariables.sysVarProp.Coordinates[ii] = (float)xyzwpr.GetValue(ii);
                }

                string tmp = "";
                if ((short)config.GetValue(0) != 0)
                {
                    tmp = tmp + "F ";
                }
                else
                {
                    tmp = tmp + "N ";
                }
                if ((short)config.GetValue(1) != 0)
                {
                    tmp = tmp + "L ";
                }
                else
                {
                    tmp = tmp + "R ";
                }
                if ((short)config.GetValue(2) != 0)
                {
                    tmp = tmp + "U ";
                }
                else
                {
                    tmp = tmp + "D ";
                }
                if ((short)config.GetValue(3) != 0)
                {
                    tmp = tmp + "T ";
                }
                else
                {
                    tmp = tmp + "B ";
                }
                tmp = tmp + String.Format("{0}, {1}, {2}\r\n", config.GetValue(4), config.GetValue(5), config.GetValue(6));
                _robot.systemVariables.sysVarProp.Config = tmp;
            }

            if (intValidJ != 0)
            {
                //5
                for (ii = 0; ii <= 8; ii++)
                {
                    _robot.systemVariables.sysVarProp.Joints[ii] = (float)xyzwpr.GetValue(ii);
                }
            }


        }

        private void mstrPosRegister(ref Array xyzwpr, ref Array config, ref Array joint, short intValidC, short intValidJ, int UF, int UT, int index)
        {
            int ii = 0;
            _robot.PositionRegisters[index - 1].UF = UF;
            _robot.PositionRegisters[index - 1].UT = UT;
            if (intValidC != 0)
            {
                //5
                for (ii = 0; ii <= 8; ii++)
                {
                    _robot.PositionRegisters[index - 1].Coordinates[ii] = (float)xyzwpr.GetValue(ii);
                }

                string tmp = "";
                if ((short)config.GetValue(0) != 0)
                {
                    tmp = tmp + "F ";
                }
                else
                {
                    tmp = tmp + "N ";
                }
                if ((short)config.GetValue(1) != 0)
                {
                    tmp = tmp + "L ";
                }
                else
                {
                    tmp = tmp + "R ";
                }
                if ((short)config.GetValue(2) != 0)
                {
                    tmp = tmp + "U ";
                }
                else
                {
                    tmp = tmp + "D ";
                }
                if ((short)config.GetValue(3) != 0)
                {
                    tmp = tmp + "T ";
                }
                else
                {
                    tmp = tmp + "B ";
                }
                tmp = tmp + String.Format("{0}, {1}, {2}\r\n", config.GetValue(4), config.GetValue(5), config.GetValue(6));
                _robot.PositionRegisters[index - 1].Config = tmp;
            }

            if (intValidJ != 0)
            {
                //5
                for (ii = 0; ii <= 8; ii++)
                {
                    _robot.PositionRegisters[index - 1].Joints[ii] = (float)xyzwpr.GetValue(ii);
                }
            }

        }

        private void mstrTask(int Index, string strProg, short intLine, short intState, string strParentProg)
        {

            _robot.task.Index = Index;
            _robot.task.Program = strProg;
            _robot.task.Line = intLine;
            _robot.task.State = intState;
            _robot.task.ParentProgram = strParentProg;

        }

        private void mstrIO(string strIOType, short StartIndex, short EndIndex, ref Array values)
        {
            int ii = 0;
            for (ii = 0; ii <= EndIndex - StartIndex; ii++)
            {
                if ((short)values.GetValue(ii) == 0)
                {
                    if (ii < _robot.SDOSignals.Count)
                        _robot.SDOSignals[ii].Value = false;
                    else
                        _robot.SDOSignals.Add(new Robot.SDOSignal(ii + 1, false));
                }
                else
                {
                    if (ii < _robot.SDOSignals.Count)
                        _robot.SDOSignals[ii].Value = true;
                    else
                        _robot.SDOSignals.Add(new Robot.SDOSignal(ii + 1, true));
                }
            }
        }

        private void mstrAlarm(ref FRRJIf.DataAlarm objAlarm, int Count)
        {
            short intID = 0;
            short intNumber = 0;
            short intCID = 0;
            short intCNumber = 0;
            short intSeverity = 0;
            short intY = 0;
            short intM = 0;
            short intD = 0;
            short intH = 0;
            short intMn = 0;
            short intS = 0;
            string strM1 = "";
            string strM2 = "";
            string strM3 = "";
            bool blnRes = false;

            blnRes = objAlarm.GetValue(Count, ref intID, ref intNumber, ref intCID, ref intCNumber, ref intSeverity, ref intY, ref intM, ref intD, ref intH,
            ref intMn, ref intS, ref strM1, ref strM2, ref strM3);
            if (blnRes == false)
            {
                return;
            }
            Robot.RobotAlarm newAlarm = new Robot.RobotAlarm(intID, intNumber, intCID, intCNumber, intSeverity, intY, intM, intD, intH, intMn, intS, strM1, strM2, strM3);
            if (Count - 1 < _robot.alarms.Count)
                _robot.alarms[Count - 1] = newAlarm;
            else
                _robot.alarms.Add(newAlarm);
        }

        private void mstrCurAlarm(ref FRRJIf.DataAlarm objAlarm, int Count)
        {
            short intID = 0;
            short intNumber = 0;
            short intCID = 0;
            short intCNumber = 0;
            short intSeverity = 0;
            short intY = 0;
            short intM = 0;
            short intD = 0;
            short intH = 0;
            short intMn = 0;
            short intS = 0;
            string strM1 = "";
            string strM2 = "";
            string strM3 = "";
            bool blnRes = false;

            blnRes = objAlarm.GetValue(Count, ref intID, ref intNumber, ref intCID, ref intCNumber, ref intSeverity, ref intY, ref intM, ref intD, ref intH,
            ref intMn, ref intS, ref strM1, ref strM2, ref strM3);
            if (blnRes == false)
            {
                return;
            }
            Robot.RobotAlarm newAlarm = new Robot.RobotAlarm(intID, intNumber, intCID, intCNumber, intSeverity, intY, intM, intD, intH, intMn, intS, strM1, strM2, strM3);
            if (_robot.alarms.Count == 6)
                _robot.alarms[5] = newAlarm;
            else if (_robot.alarms.Count == 5)
                _robot.alarms.Add(newAlarm);
        }
        public async Task SendCommandAsync(string command)
        {
            //if (!_keepRunning) return;

            //// Example: send a message
            //var bytes = System.Text.Encoding.ASCII.GetBytes(command + "\n");
            ////await _client.GetStream().WriteAsync(bytes, 0, bytes.Length);
        }
    }
}
