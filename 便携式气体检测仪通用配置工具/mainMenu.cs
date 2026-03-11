using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;
using System.Runtime.InteropServices;
using System.IO.Ports;
using System.Threading;
using System.Management;
using System.IO;
using System.Text.RegularExpressions;
//添加 .NET System.Management引用
namespace 便携式气体检测仪通用配置工具
{
    
    
    
    public partial class mainMenu : Form
    {
      //  [StructLayoutAttribute(LayoutKind.Sequential, CharSet = CharSet.Ansi, Pack = 1)]
        struct Sensor_Name
        {
            public byte sensorName0;//传感器名称
            public byte sensorName1;
            public byte sensorName2;
            public byte sensorName3;
            public byte sensorName4;
            public byte sensorName5;
            public byte sensorName6;
            public byte sensorName7;
            public byte sensorName8;
            public byte sensorName9;
            public byte sensorName10;
            public byte sensorName11;
            public byte sensorName12;
            public byte sensorName13;
            public byte sensorName14;
            public byte sensorName15;
        }
        struct Sensor_Unit
        {
            public byte sensorName0;//传感器名称
            public byte sensorName1;
            public byte sensorName2;
            public byte sensorName3;
            public byte sensorName4;
            public byte sensorName5;
            public byte sensorName6;
            public byte sensorName7;
        }
        [StructLayout(LayoutKind.Sequential, Pack = 2)] //两字节对齐
        struct Sensor
        {

            
            
             

            public float sensorRange;//传感器量程
            public float sensorCurentConcentration;//当前浓度值 
            public float sensorCurentADVal;//当前AD值
            public float k;//k值
            public float b;//b值  

            public UInt16 zeroADVal;//零点浓度AD值
            public UInt16 onceADVal;//一级浓度AD值
            public float zeroConcentration;//零点浓度 
             
            
            public float onceConcentration;//一级浓度

            
            public float lowAlarmVal;//低报警值
            public float highAlarmVal;//高报警值

            public float displayFixedValMin;//固定显示值最小值
            public float displayFixedValMax;//固定显示值最小值
            public float displayFixedVal;//固定显示值

            float c;//零点微调值*/

            public byte alarmType;//传感器报警方式//
            public byte adch;//AD通道 0xff代表串口类型传感器           
            public Sensor_Name sensor_Name;
            public Sensor_Unit sensor_Unit;
            public byte acc;//传感器精度
        }
        struct Sensor_Addr
        {
            public byte sensorAddr0;//传感器名称
            public byte sensorAddr1;
            public byte sensorAddr2;
            public byte sensorAddr3;

        }
        struct Node
        {
          public  Sensor data;
          public  Sensor_Addr sensor_Addr;
        }
        struct DEVICE_ID {
            public byte deviceID0;//用时间戳表示ID号//设备编号日期
            public byte deviceID1;//用时间戳表示ID号//设备编号日期
            public byte deviceID2;//用时间戳表示ID号//设备编号日期
            public byte deviceID3;//用时间戳表示ID号//设备编号日期
            public byte deviceID4;//用时间戳表示ID号//设备编号日期
            public byte deviceID5;//用时间戳表示ID号//设备编号日期
            public byte deviceID6;//用时间戳表示ID号//设备编号日期
            public byte deviceID7;//用时间戳表示ID号//设备编号日期
        }
        struct DEVICE_NAME {
            public byte deviceName0;//设备型号
            public byte deviceName1;//设备型号
            public byte deviceName2;//设备型号
            public byte deviceName3;//设备型号
            public byte deviceName4;//设备型号
            public byte deviceName5;//设备型号
            public byte deviceName6;//设备型号
            public byte deviceName7;//设备型号

        }
        struct DEVICE_PRO_TIME{
            public byte dateTimeProduce0;//年月日 时//设备出厂日期
            public byte dateTimeProduce1;//年月日 时//设备出厂日期
            public byte dateTimeProduce2;//年月日 时//设备出厂日期
            public byte dateTimeProduce3;//年月日 时//设备出厂日期
            public byte dateTimeProduce4;//年月日 时//设备出厂日期
            public byte dateTimeProduce5;//年月日 时//设备出厂日期

        }
        struct DEVICE_VER{ 
            public byte deviceVersion0;//设备版本号
            public byte deviceVersion1;//设备版本号
            public byte deviceVersion2;//设备版本号
            public byte deviceVersion3;//设备版本号
            public byte deviceVersion4;//设备版本号
            public byte deviceVersion5;//设备版本号
            public byte deviceVersion6;//设备版本号
            public byte deviceVersion7;//设备版本号
        }
        struct DEVICE_RUN_TIME {
            public byte deviceRunTime0;//设备运行时间 
            public byte deviceRunTime1;//设备运行时间 
            public byte deviceRunTime2;//设备运行时间 
            public byte deviceRunTime3;//设备运行时间 
        }

        struct DEVICE_SAVE_ADDR
        {
            public byte deviceSaveAddr0;//设备运行时间 
            public byte deviceSaveAddr1;//设备运行时间 
            public byte deviceSaveAddr2;//设备运行时间 
            public byte deviceSaveAddr3;//设备运行时间 
        }
        struct DEVICE_BAUD
        {
            public byte dEVICE_BAUD0;//设备运行时间 
            public byte dEVICE_BAUD1;//设备运行时间 
            public byte dEVICE_BAUD2;//设备运行时间 
            public byte dEVICE_BAUD3;//设备运行时间 
        }
        struct DEVICE_INFO
        {
            public DEVICE_ID deviceID;
            public DEVICE_NAME deviceName;
            public DEVICE_VER dEVICE_VER;
            public DEVICE_PRO_TIME dEVICE_PRO_TIME;
            public byte openTime;//开机延时 0-255s
            public byte saveType;//存储方式

            public DEVICE_RUN_TIME dEVICE_RUN_TIME;
            
            public UInt16 saveTime;//存储间隔时间 0-255s
            public byte alarmState;//报警状态
            public byte TX_ADDR;//通讯地址
            
            public UInt16 saveNum;//存储条数

            public UInt16 deviceSleepTime;//设备息屏时间
            public DEVICE_SAVE_ADDR save_addr;
            
            public DEVICE_BAUD dEVICE_BAUD;
   
        }
        DEVICE_INFO deviceInfo = new DEVICE_INFO();
        DEVICE_INFO setDeviceInfo = new DEVICE_INFO();


        List<Node> sensor = new List<Node>();//传感器链表
        List<Node> setSensor = new List<Node>();//传感器链表

        Thread threadCom;
        
        public mainMenu()
        {
            InitializeComponent();
            Node nul = new Node();
            setSensor.Add(nul);
            setSensor.Add(nul);
            setSensor.Add(nul);
            setSensor.Add(nul);
            setSensor.Add(nul);
            setSensor.Add(nul);
            setSensor.Add(nul);
            setSensor.Add(nul);
            setSensor.Add(nul);
            setSensor.Add(nul);

            mySerialPort.BaudRate = 9600;
            //检测COM口线程
            threadCom = new Thread(new ThreadStart(checkCom));


          ///  MessageBox.Show(Math.Sqrt(4).ToString());
          //  cmb_btl.SelectedIndex = 3;

            if (!System.IO.Directory.Exists(Application.StartupPath + "/factoryfile"))
            {
                System.IO.Directory.CreateDirectory(Application.StartupPath + "/factoryfile");//不存在就创建文件夹 } 

            }
            if (!System.IO.Directory.Exists(Application.StartupPath + "/gasset"))
            {
                System.IO.Directory.CreateDirectory(Application.StartupPath + "/gasset");//不存在就创建文件夹 }
                                                                                         //
            }
            if (!System.IO.Directory.Exists(Application.StartupPath + "/deviceset"))
            {
                System.IO.Directory.CreateDirectory(Application.StartupPath + "/deviceset");//不存在就创建文件夹 } 

            }

            string[] files = Directory.GetFiles(Application.StartupPath + "/deviceset", "*.ini");//Application.StartupPath 文件路径
            for (int i = 0; i < files.Length; i++)
            {
                cmb_sbxh.Items.Add(System.IO.Path.GetFileNameWithoutExtension(files[i]));
            }
            files = Directory.GetFiles(Application.StartupPath + "/gasset", "*.ini");//Application.StartupPath 文件路径
            for (int i = 0; i < files.Length; i++)
            {
                //cmb_cgq.Items.Add(System.IO.Path.GetFileNameWithoutExtension(files[i]));
            }
           // if(cmb_cgq.Items.Count != 0)
           // cmb_cgq.SelectedIndex = 0;
            if (files.Length != 0)
            {
                string path = files[0];

                FileStream fs = new FileStream(path, FileMode.Open);//创建写入文件 


                long size = fs.Length;
                byte[] array = new byte[size];

                fs.Read(array, 0, array.Length);

                setDeviceInfo = (DEVICE_INFO)BytesToStuct(array,typeof(DEVICE_INFO));
                
                fs.Close();
                if(cmb_sbxh.Items.Count != 0)
                cmb_sbxh.SelectedIndex = 0;
            }
            txb_timefac.Text = DateTime.Now.ToString("yyyy/MM/dd HH:mm:ss");
            

        }
        int lastBufLen = 0;
        public void checkCom()
        {
            
            int bufLen = 1;
            while (true)
            {
                Thread.Sleep(100);
                string[] buf = SerialPort.GetPortNames();
                bufLen = buf.Length;
                if (bufLen > lastBufLen)
                {
                    this.BeginInvoke(new Action(() =>
                    {
                        updateInfoText("端口："+"检测到 "+buf[bufLen - 1]);
                        cmb_COM.Items.Clear();

                        foreach (string dat in buf)
                        { 
                            cmb_COM.Items.Add(dat);
                        }
                        cmb_COM.Text = buf[bufLen-1];
                        lastBufLen = bufLen;
                    }));                   
                }
                if (bufLen < lastBufLen )
                {
                    
                    this.BeginInvoke(new Action(() =>
                    {
                        bool exsit = false;//存在  
                        buf = SerialPort.GetPortNames();
                        mySerialPort.Close();
                        foreach (string dat in buf)
                        {
                            if (dat == cmb_COM.Text)
                            {
                                exsit = true;//
                            }
                        }
                        if (exsit == false)
                        { 
                            btn_com_conect.Enabled = true;
                            btn_com_discon.Enabled = false;
                            updateInfoText("设备：设备已断开连接！");
                            cmb_COM.Enabled = true;
                        }
                        groupBox2.Enabled = false;
                        groupBox5.Enabled = false;
                        lastBufLen = bufLen;
                    }));
                }
                       
            }
            
           
        }

        public void updateSetDeviceInfo()
        {
            txb_sbxh.Text = Encoding.Default.GetString(StructToBytes(setDeviceInfo.deviceName)); ;
            txb_ver.Text = Encoding.Default.GetString(StructToBytes(setDeviceInfo.dEVICE_VER));
            txb_txid.Text = setDeviceInfo.TX_ADDR.ToString();
            switch (BitConverter.ToInt32(StructToBytes(setDeviceInfo.dEVICE_BAUD), 0))
            {
                case 1200:
                    cmb_btl.SelectedIndex = 0;
                    break;
                case 2400:
                    cmb_btl.SelectedIndex = 1;
                    break;
                case 4800:
                    cmb_btl.SelectedIndex = 2;
                    break;
                case 9600:
                    cmb_btl.SelectedIndex = 3;
                    break;
                case 19200:
                    cmb_btl.SelectedIndex = 4;
                    break;
                case 38400:
                    cmb_btl.SelectedIndex = 5;
                    break;
                case 57600:
                    cmb_btl.SelectedIndex = 6;
                    break;
                case 115200:
                    cmb_btl.SelectedIndex = 7;
                    break;
            }
            txb_ccsj.Text = setDeviceInfo.saveTime.ToString();
            txb_kjys.Text = setDeviceInfo.openTime.ToString();
            
            switch (setDeviceInfo.deviceSleepTime)
            {
                case 30:
                    cmb_xpsj.SelectedIndex = 0;
                    break;
                case 60:
                    cmb_xpsj.SelectedIndex = 1;
                    break;
                case 300:
                    cmb_xpsj.SelectedIndex = 2;
                    break;
                case 600:
                    cmb_xpsj.SelectedIndex = 3;
                    break;
                case 900:
                    cmb_xpsj.SelectedIndex = 4;
                    break;
                default:
                    cmb_xpsj.SelectedIndex = 5;
                    break;
            }
           
            txb_ccts.Text = setDeviceInfo.saveNum.ToString();

            if (setDeviceInfo.saveType < 3)
            {
                cmb_ccfs.SelectedIndex = setDeviceInfo.saveType;
            }
            else
            {
                cmb_ccfs.SelectedIndex = 0;
            }
            
      
        }

        /// <summary>
        /// CRC高位校验码checkCRCHigh
        /// </summary>
        static byte[] ArrayCRCHigh =
        {
            0x00, 0xC1, 0x81, 0x40, 0x01, 0xC0, 0x80, 0x41, 0x01, 0xC0,
            0x80, 0x41, 0x00, 0xC1, 0x81, 0x40, 0x01, 0xC0, 0x80, 0x41,
            0x00, 0xC1, 0x81, 0x40, 0x00, 0xC1, 0x81, 0x40, 0x01, 0xC0,
            0x80, 0x41, 0x01, 0xC0, 0x80, 0x41, 0x00, 0xC1, 0x81, 0x40,
            0x00, 0xC1, 0x81, 0x40, 0x01, 0xC0, 0x80, 0x41, 0x00, 0xC1,
            0x81, 0x40, 0x01, 0xC0, 0x80, 0x41, 0x01, 0xC0, 0x80, 0x41,
            0x00, 0xC1, 0x81, 0x40, 0x01, 0xC0, 0x80, 0x41, 0x00, 0xC1,
            0x81, 0x40, 0x00, 0xC1, 0x81, 0x40, 0x01, 0xC0, 0x80, 0x41,
            0x00, 0xC1, 0x81, 0x40, 0x01, 0xC0, 0x80, 0x41, 0x01, 0xC0,
            0x80, 0x41, 0x00, 0xC1, 0x81, 0x40, 0x00, 0xC1, 0x81, 0x40,
            0x01, 0xC0, 0x80, 0x41, 0x01, 0xC0, 0x80, 0x41, 0x00, 0xC1,
            0x81, 0x40, 0x01, 0xC0, 0x80, 0x41, 0x00, 0xC1, 0x81, 0x40,
            0x00, 0xC1, 0x81, 0x40, 0x01, 0xC0, 0x80, 0x41, 0x01, 0xC0,
            0x80, 0x41, 0x00, 0xC1, 0x81, 0x40, 0x00, 0xC1, 0x81, 0x40,
            0x01, 0xC0, 0x80, 0x41, 0x00, 0xC1, 0x81, 0x40, 0x01, 0xC0,
            0x80, 0x41, 0x01, 0xC0, 0x80, 0x41, 0x00, 0xC1, 0x81, 0x40,
            0x00, 0xC1, 0x81, 0x40, 0x01, 0xC0, 0x80, 0x41, 0x01, 0xC0,
            0x80, 0x41, 0x00, 0xC1, 0x81, 0x40, 0x01, 0xC0, 0x80, 0x41,
            0x00, 0xC1, 0x81, 0x40, 0x00, 0xC1, 0x81, 0x40, 0x01, 0xC0,
            0x80, 0x41, 0x00, 0xC1, 0x81, 0x40, 0x01, 0xC0, 0x80, 0x41,
            0x01, 0xC0, 0x80, 0x41, 0x00, 0xC1, 0x81, 0x40, 0x01, 0xC0,
            0x80, 0x41, 0x00, 0xC1, 0x81, 0x40, 0x00, 0xC1, 0x81, 0x40,
            0x01, 0xC0, 0x80, 0x41, 0x01, 0xC0, 0x80, 0x41, 0x00, 0xC1,
            0x81, 0x40, 0x00, 0xC1, 0x81, 0x40, 0x01, 0xC0, 0x80, 0x41,
            0x00, 0xC1, 0x81, 0x40, 0x01, 0xC0, 0x80, 0x41, 0x01, 0xC0,
            0x80, 0x41, 0x00, 0xC1, 0x81, 0x40
        };
        /// <summary>
        /// CRC地位校验码checkCRCLow
        /// </summary>
        static byte[] checkCRCLow =
        {
        0x00, 0xC0, 0xC1, 0x01, 0xC3, 0x03, 0x02, 0xC2, 0xC6, 0x06,
        0x07, 0xC7, 0x05, 0xC5, 0xC4, 0x04, 0xCC, 0x0C, 0x0D, 0xCD,
        0x0F, 0xCF, 0xCE, 0x0E, 0x0A, 0xCA, 0xCB, 0x0B, 0xC9, 0x09,
        0x08, 0xC8, 0xD8, 0x18, 0x19, 0xD9, 0x1B, 0xDB, 0xDA, 0x1A,
        0x1E, 0xDE, 0xDF, 0x1F, 0xDD, 0x1D, 0x1C, 0xDC, 0x14, 0xD4,
        0xD5, 0x15, 0xD7, 0x17, 0x16, 0xD6, 0xD2, 0x12, 0x13, 0xD3,
        0x11, 0xD1, 0xD0, 0x10, 0xF0, 0x30, 0x31, 0xF1, 0x33, 0xF3,
        0xF2, 0x32, 0x36, 0xF6, 0xF7, 0x37, 0xF5, 0x35, 0x34, 0xF4,
        0x3C, 0xFC, 0xFD, 0x3D, 0xFF, 0x3F, 0x3E, 0xFE, 0xFA, 0x3A,
        0x3B, 0xFB, 0x39, 0xF9, 0xF8, 0x38, 0x28, 0xE8, 0xE9, 0x29,
        0xEB, 0x2B, 0x2A, 0xEA, 0xEE, 0x2E, 0x2F, 0xEF, 0x2D, 0xED,
        0xEC, 0x2C, 0xE4, 0x24, 0x25, 0xE5, 0x27, 0xE7, 0xE6, 0x26,
        0x22, 0xE2, 0xE3, 0x23, 0xE1, 0x21, 0x20, 0xE0, 0xA0, 0x60,
        0x61, 0xA1, 0x63, 0xA3, 0xA2, 0x62, 0x66, 0xA6, 0xA7, 0x67,
        0xA5, 0x65, 0x64, 0xA4, 0x6C, 0xAC, 0xAD, 0x6D, 0xAF, 0x6F,
        0x6E, 0xAE, 0xAA, 0x6A, 0x6B, 0xAB, 0x69, 0xA9, 0xA8, 0x68,
        0x78, 0xB8, 0xB9, 0x79, 0xBB, 0x7B, 0x7A, 0xBA, 0xBE, 0x7E,
        0x7F, 0xBF, 0x7D, 0xBD, 0xBC, 0x7C, 0xB4, 0x74, 0x75, 0xB5,
        0x77, 0xB7, 0xB6, 0x76, 0x72, 0xB2, 0xB3, 0x73, 0xB1, 0x71,
        0x70, 0xB0, 0x50, 0x90, 0x91, 0x51, 0x93, 0x53, 0x52, 0x92,
        0x96, 0x56, 0x57, 0x97, 0x55, 0x95, 0x94, 0x54, 0x9C, 0x5C,
        0x5D, 0x9D, 0x5F, 0x9F, 0x9E, 0x5E, 0x5A, 0x9A, 0x9B, 0x5B,
        0x99, 0x59, 0x58, 0x98, 0x88, 0x48, 0x49, 0x89, 0x4B, 0x8B,
        0x8A, 0x4A, 0x4E, 0x8E, 0x8F, 0x4F, 0x8D, 0x4D, 0x4C, 0x8C,
        0x44, 0x84, 0x85, 0x45, 0x87, 0x47, 0x46, 0x86, 0x82, 0x42,
        0x43, 0x83, 0x41, 0x81, 0x80, 0x40
        };
        /// <summary>
        /// CRC校验
        /// </summary>
        /// <param name="data">校验的字节数组</param>
        /// <param name="length">校验的数组长度</param>
        /// <returns>该字节数组的奇偶校验字节</returns>
        public static Int16 CRC16(byte[] data, int arrayLength)
        {
            byte CRCHigh = 0xFF;
            byte CRCLow = 0xFF;
            byte index;
            int i = 0;
            while (arrayLength-- > 0)
            {
                index = (System.Byte)(CRCHigh ^ data[i++]);
                CRCHigh = (System.Byte)(CRCLow ^ ArrayCRCHigh[index]);
                CRCLow = checkCRCLow[index];
            }
            return (Int16)(CRCLow << 8 | CRCHigh);
        }

        //设置设备时间
        public void setDeviceTime()
        {
            byte[] date = new byte[7];
            
            string buf = DateTime.Now.ToString("yyyyMMddHHmmss");
           
            int temp = int.Parse(buf.Substring(0,2));
            date[1] = (byte)((temp /   10)<<4);
            date[1] |= (byte)(temp % 10);
            temp = int.Parse(buf.Substring(2, 2));
            date[0] = (byte)((temp / 10) << 4);
            date[0] |= (byte)(temp % 10);//年
            temp = int.Parse(buf.Substring(4, 2));
            date[2] = (byte)((temp / 10) << 4);
            date[2] |= (byte)(temp % 10);//月
            temp = int.Parse(buf.Substring(6, 2));
            date[3] = (byte)((temp / 10) << 4);
            date[3] |= (byte)(temp % 10);//日
            temp = int.Parse(buf.Substring(8, 2));
            date[4] = (byte)((temp / 10) << 4);
            date[4] |= (byte)(temp % 10);//时
            temp = int.Parse(buf.Substring(10, 2));
            date[5] = (byte)((temp / 10) << 4);
            date[5] |= (byte)(temp % 10);//日
            temp = int.Parse(buf.Substring(12, 2));
            date[6] = (byte)((temp / 10) << 4);
            date[6] |= (byte)(temp % 10);//日                                         
            writeMutiReg(date,0x1000);
        }

        public void writeMutiReg(byte[] dat,UInt16 addr)
        {
            byte[] sendeDat = new byte[dat.Length+8];
            sendeDat[0] = 0x01;//地址
            sendeDat[1] = 0x10;//功能码
            sendeDat[2] = (byte)(addr>>8);//地址高位
            sendeDat[3] = (byte)(addr & 0x00ff);//地址低位
            sendeDat[4] =(byte)(dat.Length/2&0x000000FF);
            sendeDat[5] = (byte)(dat.Length & 0x000000FF);
            for(int i = 6; i<dat.Length+6;i++)
            {
                sendeDat[i] = dat[i-6];
            }
            Int16 crc = CRC16(sendeDat, sendeDat.Length-2);
            sendeDat[dat.Length+8 - 2] = (byte)((crc & 0xff00)>>8);
            sendeDat[dat.Length+8 - 1] = (byte)(crc & 0x00ff);
            com_write(sendeDat);
        }
        public void readMutiReg(UInt16 addr, int len)
        {
            byte[] sendeDat = new byte[8];
            sendeDat[0] = 0x01;//地址
            sendeDat[1] = 0x03;//功能码
            sendeDat[2] = (byte)(addr >> 8);//地址高位
            sendeDat[3] = (byte)(addr & 0x00ff);//地址低位
            sendeDat[4] = (byte)(len >> 8);//长度高位
            sendeDat[5] = (byte)(len & 0x00ff);//长度低位
           
            Int16 crc = CRC16(sendeDat, sendeDat.Length - 2);
            sendeDat[6] = (byte)((crc & 0xff00) >> 8);
            sendeDat[7] = (byte)(crc & 0x00ff);
            com_write(sendeDat);
        }
        public delegate void mySerialPortWrite(byte[] buffer, int offset, int count);//委托
        
        public void com_write(byte[] dat)
        {
            mySerialPortWrite SerialPortWrite = mySerialPort.Write;
            try
            {
                
                   SerialPortWrite(dat, 0, dat.Length); 
                 
                    

                
                if (timer_com.Enabled == false)
                {
                    timer_com.Enabled = true;
                }
                timer_com.Start();                
            }
            catch (Exception xx)
            {
                btn_com_conect.Enabled = true;
                btn_com_discon.Enabled = false;
                updateInfoText("主机："+xx.Message);
            }
         
        }
        /// 结构体转byte数组
        /// </summary>
        /// <param name="structObj">要转换的结构体</param>
        /// <returns>转换后的byte数组</returns>
        public static byte[] StructToBytes(object structObj)
        {
            //得到结构体的大小
            int size = Marshal.SizeOf(structObj);
           // MessageBox.Show(size.ToString());
            //创建byte数组
            byte[] bytes = new byte[size];
            //分配结构体大小的内存空间
            IntPtr structPtr = Marshal.AllocHGlobal(size);
            //将结构体拷到分配好的内存空间
            Marshal.StructureToPtr(structObj, structPtr, false);
            //从内存空间拷到byte数组
            Marshal.Copy(structPtr, bytes, 0, size);
            //释放内存空间
            Marshal.FreeHGlobal(structPtr);
            //返回byte数组
            return bytes;
        }

        public static object BytesToStuct(byte[] bytes, Type type)
        {
            //得到结构体的大小
            int size = Marshal.SizeOf(type);
            //byte数组长度小于结构体的大小
            if (size > bytes.Length)
            {
                //返回空
                return null;
            }
            //分配结构体大小的内存空间
            IntPtr structPtr = Marshal.AllocHGlobal(size);
            //将byte数组拷到分配好的内存空间
            Marshal.Copy(bytes, 0, structPtr, size);
            //将内存空间转换为目标结构体
            object obj = Marshal.PtrToStructure(structPtr, type);
            //释放内存空间
            Marshal.FreeHGlobal(structPtr);
            //返回结构体
            return obj;
        }
        private void mainMenu_Load(object sender, EventArgs e)
        {
            threadCom.Start();
        }
        static int count = 0;
        public void updateInfoText(string dat)
        {
            count++;
            lsb_opinfo.Items.Add(DateTime.Now.ToString("yyyy-MM-dd HH:mm:ss:fff"));
            lsb_opinfo.Items.Add( dat + " (" + count.ToString() + ")");
            lsb_opinfo.TopIndex = lsb_opinfo.Items.Count - 1;
        }
        private void button1_Click(object sender, EventArgs e)
        {
            txb_sbid.Text = "设备ID：";
            if (SerialPort.GetPortNames().Length == 0)
            {
                updateInfoText("主机：没有查找到COM端口！");
                return;
            }
            //试图打开指定串口
            try
            {
                if (mySerialPort.IsOpen == false)
                {
                    timer_ref.Stop();
                    mySerialPort.Open();        //打开串口
                    lsb_opinfo.Items.Clear();
                    count = 0;
                    Thread.Sleep(200);
                    byte[] array_buf = new byte[mySerialPort.BytesToRead];//定义byte数组,serialPort读取数据

                    mySerialPort.Read(array_buf, 0, array_buf.Length);
                    Array.Clear(read_buf, 0, read_buflen);
                    read_buflen = 0;
                    updateInfoText("主机：设备已连接！");

                    updateInfoText("主机：开始设置时间！");


                    readMutiReg(0x1000, StructToBytes(deviceInfo).Length);

                   // setDeviceTime();
                    // Thread.Sleep(300);
                    checkedListBox2.Items.Clear();
                    btn_com_conect.Enabled = false;
                    btn_com_discon.Enabled = true;
                    btn_pzcgq.Enabled = true;
                    btn_sbcc.Enabled = true;
                    cmb_COM.Enabled = false;
                    groupBox2.Enabled = true;
                    groupBox5.Enabled = true;
                 //   timer_ref.Start();                          //
                }
            }

            
            //打开异常，输出提示信息
            catch(Exception xx)
            {
                updateInfoText(xx.Message);   
            }
        }

        void updateSensorUI(Node sen)
        {
            string buf = "";
          //  lbl_dcdl.Text = "电池电量："+ sensor[0].data.sensorCurentConcentration.ToString("F0") + " %";
         //   lbl_dcad.Text = "实时AD值：" + sensor[0].data.sensorCurentADVal.ToString("F0");
            string ssz = "";
            switch (sen.data.acc)
            {
                case 0:
                    ssz =  sen.data.sensorCurentConcentration.ToString("f0");
                    break;
                case 1:
                    ssz = sen.data.sensorCurentConcentration.ToString("f1");
                    break;
                case 2:
                    ssz = sen.data.sensorCurentConcentration.ToString("f2");
                    break;
            }    
            lbl_cgqssz.Text = Encoding.Default.GetString(StructToBytes(sen.data.sensor_Name)).TrimEnd('\0') + "： "+
              ssz  +" " +
                Encoding.Default.GetString(StructToBytes(sen.data.sensor_Unit)).TrimEnd('\0') + "  AD值： " + sen.data.sensorCurentADVal.ToString("f0");
            lbl_cgqxx.Text = "传感器量程：" + sen.data.sensorRange.ToString("f0") +" "+ Encoding.Default.GetString(StructToBytes(sen.data.sensor_Unit)).TrimEnd('\0') + "  显示精度： "+ 
               (sen.data.acc).ToString() + "位小数";
            lbl_ldnd.Text = "零点浓度：" + sen.data.zeroConcentration.ToString() +" " + Encoding.Default.GetString(StructToBytes(sen.data.sensor_Unit)).TrimEnd('\0') + "  零点AD：" + sen.data.zeroADVal.ToString();
            lbl_jznd.Text = "校准浓度：" + sen.data.onceConcentration.ToString() + " " + Encoding.Default.GetString(StructToBytes(sen.data.sensor_Unit)).TrimEnd('\0') + "  校准AD：" + sen.data.onceADVal.ToString();

            lbl_bjz.Text = "低报警值：" + sen.data.lowAlarmVal.ToString() + " " + Encoding.Default.GetString(StructToBytes(sen.data.sensor_Unit)).TrimEnd('\0') + "  高报警值：" + sen.data.highAlarmVal.ToString() +" "+
                Encoding.Default.GetString(StructToBytes(sen.data.sensor_Unit)).TrimEnd('\0');
            lbl_pbz.Text = "屏蔽值："+ sen.data.displayFixedValMin.ToString() + " 到 " + sen.data.displayFixedValMax.ToString() + " 显示 " + sen.data.displayFixedVal.ToString()+" " + Encoding.Default.GetString(StructToBytes(sen.data.sensor_Unit)).TrimEnd('\0');
                   
        }

        public UInt32 bigtosmallint(UInt32 data)
        {
            
            return data;
        }
        public void updateDeviceText()
        {
            if (BitConverter.ToInt64(StructToBytes(deviceInfo.deviceID), 0) == -1)
            {
                
                if(txb_sbid.Text != "设备ID：" + "未配置")
                updateInfoText("出厂日期：未出厂");
                txb_sbid.Text = "设备ID：" + "未配置"; //
                txb_sbid.ForeColor = Color.Red;
              //  updateSensorUI
            }
            else
            {
                byte[] tmp_id = new byte[8]; // 反序数组

                tmp_id[0] = deviceInfo.deviceID.deviceID7;
                tmp_id[1] = deviceInfo.deviceID.deviceID6;
                tmp_id[2] = deviceInfo.deviceID.deviceID5;
                tmp_id[3] = deviceInfo.deviceID.deviceID4;
                tmp_id[4] = deviceInfo.deviceID.deviceID3;
                tmp_id[5] = deviceInfo.deviceID.deviceID2;
                tmp_id[6] = deviceInfo.deviceID.deviceID1;
                tmp_id[7] = deviceInfo.deviceID.deviceID0;
                if (txb_sbid.Text != "设备ID：" + Regex.Replace(BitConverter.ToString(tmp_id), @"[-]", "").TrimStart('0'))
                    updateInfoText("出厂日期：" + GetDateTime(BitConverter.ToInt64(StructToBytes(deviceInfo.deviceID), 0)));
                txb_sbid.Text = "设备ID：" + Regex.Replace(BitConverter.ToString(tmp_id), @"[-]", "").TrimStart('0'); //去掉'-'
                txb_sbid.ForeColor = Color.Black;
               
            }

            lbl_sbxh.Text = "设备型号："+ Encoding.Default.GetString(StructToBytes(deviceInfo.deviceName));
            lbl_bbh.Text = "版本号：" + Encoding.Default.GetString(StructToBytes(deviceInfo.dEVICE_VER));
            lbl_kjys.Text = "开机延时：" + deviceInfo.openTime.ToString() + "s";
            lbl_xpsj.Text = "息屏时间：" + deviceInfo.deviceSleepTime + "s";
            lbl_ccsj.Text = "存储时间：" + deviceInfo.saveTime.ToString() + "s";




            byte[] temp = StructToBytes(deviceInfo.dEVICE_PRO_TIME);
            string hexOutput = "";
            for (int i = 0; i < temp.Length; i++)
            {
                hexOutput += (temp[i] >> 4).ToString();
                hexOutput += (temp[i] & 0x0F).ToString();
            }
            DateTime dt = DateTime.ParseExact(hexOutput, "yyyyMMddHHmm", System.Globalization.CultureInfo.CurrentCulture);
            lbl_chsj.Text = "出货时间："+dt.ToString();




            UInt32 temp1 = BitConverter.ToUInt32(StructToBytes(deviceInfo.dEVICE_RUN_TIME),0);

            float htime = (float)(temp1 / 60.0);
            htime = htime / 60;

            lbl_yxsj.Text = "运行时间(h)：" + htime.ToString("f4");
    

            switch (deviceInfo.saveType)
            {
                case 0:
                    lbl_ccfs.Text = "存储方式：" + "关闭";
                    break;
                case 1:
                    lbl_ccfs.Text = "存储方式：" + "报警存储";
                    break;
                case 2:
                    lbl_ccfs.Text = "存储方式：" + "循环存储";
                    break;
            }
            
            lbl_ccts.Text = "存储条数：" + deviceInfo.saveNum.ToString();
            byte[] tmp_addr = new byte[4]; // 反序数组

            tmp_addr[0] = deviceInfo.save_addr.deviceSaveAddr3;
            tmp_addr[1] = deviceInfo.save_addr.deviceSaveAddr2;
            tmp_addr[2] = deviceInfo.save_addr.deviceSaveAddr1;
            tmp_addr[3] = deviceInfo.save_addr.deviceSaveAddr0;

            lbl_ccdz.Text = "存储地址：0X" + Regex.Replace(BitConverter.ToString(tmp_addr), @"[-]", ""); //去掉'-' ; //去掉'-' ; ; //去掉'-'
            lbl_txid.Text = "通讯ID：" + deviceInfo.TX_ADDR.ToString();
            switch (deviceInfo.alarmState)
            {
                case 0:
                    lbl_bjzt.Text = "报警状态：" +"未报警";
                    lbl_bjzt.ForeColor = Color.Black;
                    break;
                case 1:
                    lbl_bjzt.Text = "报警状态：" + "低电量报警";
                    lbl_bjzt.ForeColor = Color.Red;
                    break;
                case 2:
                    lbl_bjzt.Text = "报警状态：" + "低浓度报警";
                    lbl_bjzt.ForeColor = Color.Red;
                    break;
                case 3:
                    lbl_bjzt.Text = "报警状态：" + "高浓度报警";
                    lbl_bjzt.ForeColor = Color.Red;
                    break;
            }
            lbl_btl.Text = "波特率：" + BitConverter.ToInt32(StructToBytes(deviceInfo.dEVICE_BAUD),0).ToString();
            
                // deviceInfo.deviceID = (DEVICE_ID)BytesToStuct(buf, typeof(DEVICE_ID));
        }
        byte[] read_buf = new byte[1024];//传感器数据缓冲区
        int read_buflen = 0;//接收长度

        private void mySerialPort_DataReceived_1(object sender, SerialDataReceivedEventArgs e)
        {
            try
            {
               Thread.Sleep(1);
                
                byte[] buf = new byte[mySerialPort.BytesToRead];//定义byte数组,serialPort读取数据
                mySerialPort.Read(buf, 0, buf.Length);
                for (int i = 0; i < buf.Length; i++)
                {
                    read_buf[read_buflen] = buf[i];
                    read_buflen++;
                }
                this.BeginInvoke(new Action(() =>

                {
                    timer_com.Stop();
                    timer_sensorrec.Stop();
                    timer_sensorrec.Start();
                }));
            }
            catch (Exception xx)

            {
                MessageBox.Show(xx.Message);
            }
            
        }

        private void button2_Click_1(object sender, EventArgs e)
        {
            timer_com.Stop();
            timer_ref.Stop();
            timer_sensorrec.Stop();
        //    Thread.Sleep(200);
            try
            {
                byte[] array_buf = new byte[mySerialPort.BytesToRead];//定义byte数组,serialPort读取数据
                mySerialPort.Read(array_buf, 0, array_buf.Length);
                Array.Clear(read_buf, 0, read_buflen);
                if (mySerialPort.IsOpen == true)
                {
                    mySerialPort.Close();       //关闭串口                
                    btn_com_conect.Enabled = true;
                    btn_com_discon.Enabled = false;
                    cmb_COM.Enabled = true;
                    updateInfoText("主机：已断开设备连接！");
                    groupBox2.Enabled = false;
                    groupBox5.Enabled = false;
                }
            }
            catch
            {
                mySerialPort.Close();       //关闭串口                
                btn_com_conect.Enabled = true;
                btn_com_discon.Enabled = false;
                cmb_COM.Enabled = true;
                updateInfoText("主机：已断开设备连接！");

                groupBox2.Enabled = false;
                groupBox5.Enabled = false;
            }
            
        }

        private void mainMenu_FormClosing(object sender, FormClosingEventArgs e)
        {
            threadCom.Abort() ;
        }

        private void comboBox2_SelectedIndexChanged(object sender, EventArgs e)
        {
            if(mySerialPort.IsOpen == false)
            mySerialPort.PortName = cmb_COM.Text;
        }

        private void label16_Click(object sender, EventArgs e)
        {

        }

        private void timer_com_Tick(object sender, EventArgs e)
        {
            timer_com.Stop();
            updateInfoText("主机：设备无应答！");
        }

        private void btn_freshcon_Click(object sender, EventArgs e)
        {
            readMutiReg(0x3000,StructToBytes(deviceInfo).Length);
        }

        private void lsb_opinfo_DrawItem(object sender, DrawItemEventArgs e)
        {
            if (e.Index >= 0)
            {
                e.DrawBackground();
                Brush mybsh = Brushes.Black;
                // 判断是什么类型的标签
                if (lsb_opinfo.Items[e.Index].ToString().IndexOf("没有") != -1)
                {
                    mybsh = Brushes.Red;
                }
                else if (lsb_opinfo.Items[e.Index].ToString().IndexOf("设备无应答") != -1)
                {
                    mybsh = Brushes.Red;
                }
                else if (lsb_opinfo.Items[e.Index].ToString().IndexOf("密码") != -1)
                {
                    mybsh = Brushes.Red;
                }
                else if (lsb_opinfo.Items[e.Index].ToString().IndexOf("出厂") != -1)
                {
                    mybsh = Brushes.Red;
                }
                else if (lsb_opinfo.Items[e.Index].ToString().IndexOf("关闭") != -1)
                {
                    mybsh = Brushes.Red;
                }
                else if (lsb_opinfo.Items[e.Index].ToString().IndexOf("不存在") != -1)
                {
                    mybsh = Brushes.Red;
                }
                else if (lsb_opinfo.Items[e.Index].ToString().IndexOf("出错") != -1)
                {
                    mybsh = Brushes.Red;
                }
                else if (lsb_opinfo.Items[e.Index].ToString().IndexOf("端口") != -1)
                {
                    mybsh = Brushes.Blue;
                }
                else if (lsb_opinfo.Items[e.Index].ToString().IndexOf("断开") != -1)
                {
                    mybsh = Brushes.Red;
                }
                
                
                else if (lsb_opinfo.Items[e.Index].ToString().IndexOf("主机") != -1)
                {
                    mybsh = Brushes.Blue;
                }
                else if (lsb_opinfo.Items[e.Index].ToString().IndexOf("设备") != -1)
                {
                    mybsh = Brushes.Green;
                }
                // 焦点框
                e.DrawFocusRectangle();
                //文本 
                e.Graphics.DrawString(lsb_opinfo.Items[e.Index].ToString(), e.Font, mybsh, e.Bounds, StringFormat.GenericDefault);
            }
        }
        /// <summary>  
        /// 获取时间戳Timestamp    
        /// </summary>  
        /// <param name="dt"></param>  
        /// <returns></returns>  
        private long GetTimeStamp(DateTime dt)
        {
            DateTime dateStart = new DateTime(1970, 1, 1, 8, 0, 0);
            long timeStamp = Convert.ToInt64((dt - dateStart).TotalSeconds);
            return timeStamp;
        }

 
        /// <summary>  
        /// 时间戳Timestamp转换成日期  
        /// </summary>  
        /// <param name="timeStamp"></param>  
        /// <returns></returns>  
        private DateTime GetDateTime(long timeStamp)
        {
            DateTime dtStart = TimeZone.CurrentTimeZone.ToLocalTime(new DateTime(1970, 1, 1));
            TimeSpan toNow = new TimeSpan(long.Parse( timeStamp.ToString()+"0000000"));
            DateTime targetDt = dtStart.Add(toNow);
            return dtStart.Add(toNow);
        } 

        

        private void label17_Click(object sender, EventArgs e)
        {
            
        }
   
        private void timer1_Tick(object sender, EventArgs e)
        {
            if (mySerialPort.IsOpen == true)
            {
                //readMutiReg(0x3000, StructToBytes(deviceInfo).Length);
            }
            if (btn_ref.Enabled == true && setSensor[1].data.adch != 0)
            {
            //   btn_pzcgq.PerformClick();
              //   btn_ref.PerformClick();
              //  btn_ref.Enabled = false;
              //  checkedListBox2.Items.Clear();
               // readMutiReg(0x3000, StructToBytes(deviceInfo).Length);
            }
          //  MessageBox.Show(timer1.Interval.ToString());
        }

        private void groupBox4_Enter(object sender, EventArgs e)
        {

        }

        private void button1_Click_1(object sender, EventArgs e)
        {
           
            txb_timefac.Text = DateTime.Now.ToString();
        }

        private void btn_dcsj_Click(object sender, EventArgs e)
        {
            SaveFileDialog dlg = new SaveFileDialog();
            string str = "";
            dlg.Filter = "配置文件(*.ini)|*.ini";
            dlg.Title = "传感器配置";
            dlg.InitialDirectory = Application.StartupPath + "\\deviceset";
            if (setSensor.Count != 0)
            {
                if (setSensor.Count >= 7)
                    str = "AK400&JD4";
                else if (setSensor.Count >= 3)
                    str = "EM-4";
                else
                    str = "EM-20";
                str += "(";
                for (int i = 0; i < setSensor.Count; i++)
                {
                   
                    if (checkedListBox1.GetItemChecked(i))
                    {

                        Node sen_buf = setSensor[i];
                        sen_buf.data.zeroConcentration = 0;
                        setSensor[i] = sen_buf;
                    }
                    else
                    {
                        Node sen_buf = setSensor[i];
                        sen_buf.data.zeroConcentration = 80000;
                        setSensor[i] = sen_buf;
                    }
                     
                    if (setSensor[i].data.zeroConcentration < 70000 && !Encoding.Default.GetString(StructToBytes(setSensor[i].data.sensor_Name)).Trim('\0').Contains("电池") && !Encoding.Default.GetString(StructToBytes(setSensor[i].data.sensor_Name)).Trim('\0').Contains("温度"))
                    {
                        str += Encoding.Default.GetString(StructToBytes(setSensor[i].data.sensor_Name)).Trim('\0');
                        str += setSensor[i].data.sensorRange.ToString();
                        str += Encoding.Default.GetString(StructToBytes(setSensor[i].data.sensor_Unit)).Trim('\0');
                        str += "   ";
                    }


                }
                str += txb_sbxh.Text;
                str += ")";
                dlg.FileName = str;
            }
            else
            {
                return;
            }
           
            if (dlg.ShowDialog() != DialogResult.OK)
            {
                updateInfoText("您选择了取消保存！");
                return;
            }
           // string path = Application.StartupPath + "/deviceset" + "/"+cmb_sbxh.Text+".ini";
            FileStream fs = new FileStream(dlg.FileName, FileMode.Create, FileAccess.Write);//创建写入文件 
            byte[] array = StructToBytes(setDeviceInfo);
            fs.Write(array, 0, array.Length);
            array[0] = (byte)setSensor.Count;//写入传感个数
            fs.Write(array, 0, 1);

            for (int i = 0; i < setSensor.Count;i++)
            {
               array = StructToBytes(setSensor[i]);
               fs.Write(array, 0, array.Length);
             //   MessageBox.Show(array.Length.ToString());
            }
            array = System.Text.Encoding.Default.GetBytes(txb_bzxx.Text);
            fs.Write(array, 0, array.Length);
            fs.Close();
            string[] files = Directory.GetFiles(Application.StartupPath + "/deviceset", "*.ini");//Application.StartupPath 文件路径
            cmb_sbxh.Items.Clear();
            for (int i = 0; i < files.Length; i++)
            {
                cmb_sbxh.Items.Add(System.IO.Path.GetFileNameWithoutExtension(files[i]));
            }
            cmb_sbxh.SelectedIndex = 0;
        }

        
        private void btn_pzsb_Click(object sender, EventArgs e)
        {
            btn_sbcc.Enabled = false;
            timer_ref.Stop();
            timer_sensorrec.Stop();
            Thread.Sleep(300);
            //if(mySerialPort.IsOpen)
            byte[] array_buf = new byte[mySerialPort.BytesToRead];//定义byte数组,serialPort读取数据
            mySerialPort.Read(array_buf, 0, array_buf.Length);
            Array.Clear(read_buf, 0, read_buflen);
            read_buflen = 0;         
            string buf = "";
            if (BitConverter.ToInt64(StructToBytes(deviceInfo.deviceID), 0) == -1 || BitConverter.ToInt64(StructToBytes(deviceInfo.deviceID), 0) == 0)//没有配置 配置ID
            {

                byte[] temp_id = BitConverter.GetBytes(GetTimeStamp(DateTime.Now));
                setDeviceInfo.deviceID = (DEVICE_ID)BytesToStuct(temp_id, typeof(DEVICE_ID));//设置ID
                setDeviceInfo.dEVICE_RUN_TIME.deviceRunTime0 = 0;
                setDeviceInfo.dEVICE_RUN_TIME.deviceRunTime1 = 0;
                setDeviceInfo.dEVICE_RUN_TIME.deviceRunTime2 = 0;
                setDeviceInfo.dEVICE_RUN_TIME.deviceRunTime3 = 0;

            }
            else
            {
                setDeviceInfo.deviceID = deviceInfo.deviceID;
            }
            if (ckb_bh.Checked == true)
            {
                string buf1 = DateTime.Now.ToString("197001010800");
                int temp;
                temp = int.Parse(buf1.Substring(0, 2));
                setDeviceInfo.dEVICE_PRO_TIME.dateTimeProduce0 = (byte)((temp / 10) << 4);
                setDeviceInfo.dEVICE_PRO_TIME.dateTimeProduce0 |= (byte)(temp % 10);
                temp = int.Parse(buf1.Substring(2, 2));
                setDeviceInfo.dEVICE_PRO_TIME.dateTimeProduce1 = (byte)((temp / 10) << 4);
                setDeviceInfo.dEVICE_PRO_TIME.dateTimeProduce1 |= (byte)(temp % 10);//年
                temp = int.Parse(buf1.Substring(4, 2));
                setDeviceInfo.dEVICE_PRO_TIME.dateTimeProduce2 = (byte)((temp / 10) << 4);
                setDeviceInfo.dEVICE_PRO_TIME.dateTimeProduce2 |= (byte)(temp % 10);//月
                temp = int.Parse(buf1.Substring(6, 2));
                setDeviceInfo.dEVICE_PRO_TIME.dateTimeProduce3 = (byte)((temp / 10) << 4);
                setDeviceInfo.dEVICE_PRO_TIME.dateTimeProduce3 |= (byte)(temp % 10);//日
                temp = int.Parse(buf1.Substring(8, 2));
                setDeviceInfo.dEVICE_PRO_TIME.dateTimeProduce4 = (byte)((temp / 10) << 4);
                setDeviceInfo.dEVICE_PRO_TIME.dateTimeProduce4 |= (byte)(temp % 10);//时
                temp = int.Parse(buf1.Substring(10, 2));
                setDeviceInfo.dEVICE_PRO_TIME.dateTimeProduce5 = (byte)((temp / 10) << 4);
                setDeviceInfo.dEVICE_PRO_TIME.dateTimeProduce5 |= (byte)(temp % 10);//分
            }
            else
            {

                string buf1 = DateTime.Now.ToString("yyyyMMddHHmmss");
                int temp;
                temp = int.Parse(buf1.Substring(0, 2));
                setDeviceInfo.dEVICE_PRO_TIME.dateTimeProduce1 = (byte)((temp / 10) << 4);
                setDeviceInfo.dEVICE_PRO_TIME.dateTimeProduce1 |= (byte)(temp % 10);
                temp = int.Parse(buf1.Substring(2, 2));
                setDeviceInfo.dEVICE_PRO_TIME.dateTimeProduce0 = (byte)((temp / 10) << 4);
                setDeviceInfo.dEVICE_PRO_TIME.dateTimeProduce0 |= (byte)(temp % 10);//年
                temp = int.Parse(buf1.Substring(4, 2));
                setDeviceInfo.dEVICE_PRO_TIME.dateTimeProduce2 = (byte)((temp / 10) << 4);
                setDeviceInfo.dEVICE_PRO_TIME.dateTimeProduce2 |= (byte)(temp % 10);//月
                temp = int.Parse(buf1.Substring(6, 2));
                setDeviceInfo.dEVICE_PRO_TIME.dateTimeProduce3 = (byte)((temp / 10) << 4);
                setDeviceInfo.dEVICE_PRO_TIME.dateTimeProduce3 |= (byte)(temp % 10);//日
                temp = int.Parse(buf1.Substring(8, 2));
                setDeviceInfo.dEVICE_PRO_TIME.dateTimeProduce4 = (byte)((temp / 10) << 4);
                setDeviceInfo.dEVICE_PRO_TIME.dateTimeProduce4 |= (byte)(temp % 10);//时
                temp = int.Parse(buf1.Substring(10, 2));
                setDeviceInfo.dEVICE_PRO_TIME.dateTimeProduce5 = (byte)((temp / 10) << 4);
                setDeviceInfo.dEVICE_PRO_TIME.dateTimeProduce5 |= (byte)(temp % 10);//分  
            }
            // deviceInfo.saveTime = byte.Parse(txb_xpsj.Text);
            deviceInfo.openTime = byte.Parse(txb_kjys.Text);

            byte[] deviceinfo = StructToBytes(setDeviceInfo);
            updateInfoText("主机：开始设置设备信息！");
            writeMutiReg(deviceinfo, 0x3000);



            byte[] tmp_id = new byte[8]; // 反序数组
            tmp_id[0] = setDeviceInfo.deviceID.deviceID7;
            tmp_id[1] = setDeviceInfo.deviceID.deviceID6;
            tmp_id[2] = setDeviceInfo.deviceID.deviceID5;
            tmp_id[3] = setDeviceInfo.deviceID.deviceID4;
            tmp_id[4] = setDeviceInfo.deviceID.deviceID3;
            tmp_id[5] = setDeviceInfo.deviceID.deviceID2;
            tmp_id[6] = setDeviceInfo.deviceID.deviceID1;
            tmp_id[7] = setDeviceInfo.deviceID.deviceID0;
            string path = Application.StartupPath + "/factoryfile" + "/" + Regex.Replace(lbl_sbxh.Text, @"[设备型号：]", "")+ " "+ Regex.Replace(BitConverter.ToString(tmp_id), @"[-]", "").TrimStart('0') + ".txt";
            buf += lbl_sbxh.Text + "\r\n";
            buf += "设备ID：" +  Regex.Replace(BitConverter.ToString(tmp_id), @"[-]", "") + "\r\n";
            buf += "出厂时间：" + GetDateTime(BitConverter.ToInt64(StructToBytes(setDeviceInfo.deviceID), 0)) + "\r\n";
            byte[] temp1 = StructToBytes(deviceInfo.dEVICE_PRO_TIME);
            string hexOutput = "";
            for (int i = 0; i < temp1.Length; i++)
            {
                hexOutput += (temp1[i] >> 4).ToString();
                hexOutput += (temp1[i] & 0x0F).ToString();
            }
            DateTime dt = DateTime.ParseExact(hexOutput, "yyyyMMddHHmm", System.Globalization.CultureInfo.CurrentCulture);
    
            buf += "出货时间：" + dt.ToString() + "\r\n";
            buf += "传感器名称：";
            for (int i = 0; i < sensor.Count; i++)
            {
                if (!Encoding.Default.GetString(StructToBytes(sensor[i].data.sensor_Name)).TrimEnd('\0').Contains("电池"))
                {
                    if (sensor[i].data.zeroConcentration <= 70000)
                    {
                        buf += Encoding.Default.GetString(StructToBytes(sensor[i].data.sensor_Name)).TrimEnd('\0')  +  " ";
                    }
                }
              
                
            }

            FileStream fs = new FileStream(path, FileMode.Create, FileAccess.Write);//创建写入文件 
            byte[] array = StructToBytes(deviceInfo);
            StreamWriter streamWriter = new StreamWriter(fs, Encoding.Default);
            streamWriter.Write(buf + "\r\n");
            streamWriter.Flush();
            streamWriter.Close();
            fs.Close();
            
            btn_sbcc.Enabled = true;
            timer_ref.Start();
        }

        private void cmb_sbxh_SelectedIndexChanged(object sender, EventArgs e)
        {
           
            string path = Application.StartupPath + "/deviceset" + "/" + cmb_sbxh.Text + ".ini";

            FileStream fs = new FileStream(path, FileMode.Open);//创建写入文件 


            long size = fs.Length;
            byte[] array = new byte[size];

            fs.Read(array, 0, array.Length);

            setDeviceInfo = (DEVICE_INFO)BytesToStuct(array, typeof(DEVICE_INFO));

            fs.Close();
       //  setDeviceInfo.deviceName = (DEVICE_NAME)BytesToStuct(byteArray, typeof(DEVICE_NAME));

            updateSetDeviceInfo();
           
            
            
        }

        private void ckb_bh_CheckedChanged(object sender, EventArgs e)
        {
            if (ckb_bh.Checked == true)
            {
                txb_timefac.Text = "1970/1/1 8:00:00";
            }
            else
            {
                txb_timefac.Text = DateTime.Now.ToString("yyyy/MM/dd HH:mm:ss");
            }
        }

        private void txb_ver_TextChanged(object sender, EventArgs e)
        { 
            byte[] byteArray = new byte[Marshal.SizeOf(typeof(DEVICE_VER))];
            byte[] tempByte =    System.Text.Encoding.Default.GetBytes(txb_ver.Text);
            for (int i = 0; i < tempByte.Length; i++)
            {
                byteArray[i] = tempByte[i];
            }
            setDeviceInfo.dEVICE_VER = (DEVICE_VER)BytesToStuct(byteArray,typeof(DEVICE_VER));
        }

        private void txb_txid_TextChanged(object sender, EventArgs e)
        {
            if(txb_txid.Text != "")
            setDeviceInfo.TX_ADDR = byte.Parse(txb_txid.Text);
        }


        private void cmb_btl_SelectedIndexChanged(object sender, EventArgs e)
        {
            Int32 temp = 0;
            switch (cmb_btl.SelectedIndex)
            {
                case 0:
                    temp = 1200 ;
                    break;
                case 1:
                    temp = 2400 ;
                    break;
                case 2:
                    temp = 4800;
                    break;
                case 3:
                    temp = 9600 ;
                    break;
                case 4:
                    temp = 19200;
                    break;
                case 5:
                    temp = 38400;
                    break;
                case 6:
                    temp = 57600;
                    break;
                case 7:
                    temp = 115200;
                    break;
            }
            setDeviceInfo.dEVICE_BAUD = (DEVICE_BAUD)BytesToStuct(BitConverter.GetBytes(temp), typeof(DEVICE_BAUD));
        }

        private void txb_kjys_TextChanged(object sender, EventArgs e)
        {
            try
            {
                if (txb_txid.Text != "")
                    setDeviceInfo.openTime = byte.Parse(txb_kjys.Text);

            }
            catch
            { }
        }

        private void cmb_xpsj_SelectedIndexChanged(object sender, EventArgs e)
        {

            switch (cmb_xpsj.SelectedIndex)
            {
                case 0:
                    setDeviceInfo.deviceSleepTime = 30;
                    break;
                case 1:
                    setDeviceInfo.deviceSleepTime = 60;
                    break;
                case 2:
                    setDeviceInfo.deviceSleepTime = 300;
                    break;
                case 3:
                    setDeviceInfo.deviceSleepTime = 600;
                    break;
                case 4:
                    setDeviceInfo.deviceSleepTime = 900;
                    break;
                default:
                    setDeviceInfo.deviceSleepTime = 0xFFFF;
                    break;
            }
        }

        private void txb_ccsj_TextChanged(object sender, EventArgs e)
        {
            if(txb_ccsj.Text != "")
            setDeviceInfo.saveTime = UInt16.Parse( txb_ccsj.Text );
        }

        private void cmb_ccfs_SelectedIndexChanged(object sender, EventArgs e)
        {
            switch (cmb_ccfs.SelectedIndex)
            {
                case 1:
                    setDeviceInfo.saveType = 1;
                    break;
               case 2:
                    setDeviceInfo.saveType = 2;
                    break;
                default:
                    setDeviceInfo.saveType = 0;
                    break;
            }
        }

        private void btn_scsz_Click(object sender, EventArgs e)
        {
            OpenFileDialog dlg = new OpenFileDialog();

            dlg.Filter = "配置文件(*.ini)|*.ini";
            dlg.Title = "传感器配置";
            dlg.InitialDirectory = Application.StartupPath + "\\deviceset";


            if (dlg.ShowDialog() == DialogResult.OK)
            {
                FileStream fs = new FileStream(dlg.FileName, FileMode.Open);//创建写入文件 
                long alllen = fs.Length;
                long crlen = 0;
                long size = Marshal.SizeOf(deviceInfo);
                byte[] array = new byte[size];

                fs.Read(array, 0, array.Length);
                crlen += size;
                setDeviceInfo = (DEVICE_INFO)BytesToStuct(array, typeof(DEVICE_INFO));
                fs.Read(array, 0, 1);
                crlen += 1;
                int len = array[0];
                setSensor.Clear();
                checkedListBox1.Items.Clear();
                for (int i = 0; i < len; i++)
                {
                    size = Marshal.SizeOf(sensor[0]);
                    array = new byte[size];
                    fs.Read(array, 0, array.Length);
                    setSensor.Add( (Node)BytesToStuct(array, typeof(Node)));
                    if (setSensor[i].data.zeroConcentration <= 70000)
                    {
                        checkedListBox1.Items.Add(Encoding.Default.GetString(StructToBytes(setSensor[i].data.sensor_Name)).TrimEnd('\0'), true);


                    }
                    else
                    {
                        checkedListBox1.Items.Add(Encoding.Default.GetString(StructToBytes(setSensor[i].data.sensor_Name)).TrimEnd('\0'));

                    }
                    crlen += size;
                }
                size = alllen - crlen;
                array = new byte[size];
                fs.Read(array, 0, array.Length);
                txb_bzxx.Text = Encoding.Default.GetString(array);
                fs.Close();
                //  setDeviceInfo.deviceName = (DEVICE_NAME)BytesToStuct(byteArray, typeof(DEVICE_NAME));

              

                updateInfoText("导入成功！");
            }
            else
            {
                updateInfoText("您选择了取消导入！");
                return;
            }
        }

        private void txb_ccts_TextChanged(object sender, EventArgs e)
        {
            if(txb_ccts.Text!="")
            setDeviceInfo.saveNum = UInt16.Parse(txb_ccts.Text);
        }

        Int16 end_addr = 0;
        private void timer_sensorrec_Tick(object sender, EventArgs e)
        {
            timer_ref.Stop();
            timer_sensorrec.Stop();

            Int16 crc = 0, crc1 = 0;
            if (read_buflen < 2)
            {
                read_buflen = 0;
                return;
            }
            if (read_buflen > 64)
            {
                crc = read_buf[62];
                crc = (Int16)(crc << 8);
                crc |= read_buf[63];
                crc1 = CRC16(read_buf, 62);
            }
            else
            { 
                crc = read_buf[read_buflen - 2];
                crc = (Int16)(crc << 8);
                crc |= read_buf[read_buflen - 1];
                crc1 = CRC16(read_buf, read_buflen - 2);
            }
            
            
            if (crc != crc1)
            {
                Array.Clear(read_buf, 0, read_buflen);
                read_buflen = 0;
                timer_ref.Start();
                this.BeginInvoke(new Action(() =>
                {
                    updateInfoText("主机：校验出错！");
                }));
                return;
            }



            if (read_buf[0] == 0x01 || read_buf[0] == 0x00 || read_buf[0] == 0xf1)
             {
                 if (read_buf[1] == 0x10)
                 {
                    if (read_buf[2] == 0x10 && read_buf[3] == 0x00)
                    {
                        this.BeginInvoke(new Action(() =>//连接成功
                        {
                            updateInfoText("设备：设置时间成功！");

                            Array.Clear(read_buf, 0, read_buflen);
                            read_buflen = 0;
                            timer_ref.Start();
                           // Thread.Sleep(200);
                            readMutiReg(0x3000, StructToBytes(deviceInfo).Length);
                            
                            return;
                        }));
                    }
                    else if (read_buf[2] / 0x10 == 2)
                    {
                          
                        Int16 addr =(Int16) (read_buf[2] << 8);                    
                        addr |= read_buf[3];
                        if (addr != end_addr)
                        {
                            addr += 56;
                            if (addr + 56 - 0x2000 > sensor_array.Length)
                            {
                                end_addr = addr;
                                byte[] sendArray = new byte[sensor_array.Length % 56];
                                for (int j = 0; j < sendArray.Length; j++)
                                {
                                    sendArray[j] = sensor_array[addr - 0x2000 + j];
                                }
                                writeMutiReg(sendArray, (ushort)(addr));
                                updateInfoText("设备：配置传感器成功！");
                                Thread.Sleep(300);
                               // readMutiReg(0x3000, StructToBytes(deviceInfo).Length);
                                btn_pzcgq.Enabled = true;
                            }
                            else
                            {
                                end_addr = 0;
                                byte[] sendArray = new byte[56];

                                for (int j = 0; j < sendArray.Length; j++)
                                {
                                    sendArray[j] = sensor_array[addr - 0x2000 + j];
                                }
                                writeMutiReg(sendArray, (ushort)(addr));

                            }
                        }
                        else
                        {
                          //  updateInfoText("设备：配置传感器失败！");
                            btn_pzcgq.Enabled = true;
                        }
                                   
                    }
                    else if (read_buf[2] == 0x30 && read_buf[3] == 0x00)
                    {
                        this.BeginInvoke(new Action(() =>
                        {
                            updateInfoText("设备：设置设备信息成功！");
                            Array.Clear(read_buf, 0, read_buflen);
                            read_buflen = 0;
                           // readMutiReg(0x3000, StructToBytes(deviceInfo).Length);
                          //  
                            return;
                        }));
                    }
                 }
                  else if (read_buf[1] == 0x03)
                 {
                    if (read_buflen == 61 || read_buflen == 57)//read_buf[2] == 0x30 && read_buf[3] == 0x00)//保持寄存器地址
                    {
                        byte[] temp = new byte[StructToBytes(deviceInfo).Length];
                        for (int i = 0; i < temp.Length; i++)
                        {
                            temp[i] = read_buf[i + 3];
                        }
                        deviceInfo = (DEVICE_INFO)BytesToStuct(temp, typeof(DEVICE_INFO));
                        this.BeginInvoke(new Action(() =>
                        {

                            updateInfoText("设备：读取设备信息完成！");
                            //  Thread.Sleep(200);
                            updateDeviceText();
                            Array.Clear(read_buf, 0, read_buflen);
                            read_buflen = 0;
                            timer_ref.Start();

                            readMutiReg(0x2000, StructToBytes(deviceInfo).Length);
                            //Thread.Sleep(200);
                        }));

                    }

                    else if (read_buflen > 88)
                    {

                        byte[] sensor_buf = new byte[1024];
                        int len = 0;
                        //去除中间携带的校验和地址
                        for (int i = 0; i < read_buflen - 2; i++)//去除最后一帧校验位
                        {
                            if (i % 64 == 0)//去除第一帧地址和数据长度
                            {
                                i += 3;
                            }
                            if (i % 64 == 62)//去除中间帧的中间地址和中间长度
                            {
                                i += 5;

                            }
                            sensor_buf[len] = read_buf[i];
                            len++;
                        }
                        if (len % Marshal.SizeOf(typeof(Node)) == 0)
                        {

                            if (sensor.Count != 0)
                            {
                                sensor.Clear();
                                checkedListBox2.Items.Clear();
                            }
                            for (int i = 0; i < len / Marshal.SizeOf(typeof(Node)); i++)
                            {
                                byte[] temp_buf = new byte[Marshal.SizeOf(typeof(Node))];
                                for (int j = 0; j < Marshal.SizeOf(typeof(Node)); j++)
                                {
                                    temp_buf[j] = sensor_buf[i * Marshal.SizeOf(typeof(Node)) + j];

                                }
                                sensor.Add((Node)BytesToStuct(temp_buf, typeof(Node)));
                                if (sensor[i].data.zeroConcentration <= 70000)
                                {
                                    checkedListBox2.Items.Add(Encoding.Default.GetString(StructToBytes(sensor[i].data.sensor_Name)).TrimEnd('\0'), true);
                                }
                                else
                                {
                                    checkedListBox2.Items.Add(Encoding.Default.GetString(StructToBytes(sensor[i].data.sensor_Name)).TrimEnd('\0'));

                                }
                                checkedListBox2.SetSelected(sensor.Count - 1, true);

                            }
                            if (sensor.Count == 0 || sensor.Count != setSensor.Count)//初始化setsensor数量
                            {
                                setSensor.Clear();
                                for (int i = 0; i < len / Marshal.SizeOf(typeof(Node)); i++)
                                {
                                    byte[] temp_buf = new byte[Marshal.SizeOf(typeof(Node))];
                                    for (int j = 0; j < Marshal.SizeOf(typeof(Node)); j++)
                                    {
                                        temp_buf[j] = sensor_buf[i * Marshal.SizeOf(typeof(Node)) + j];

                                    }
                                    setSensor.Add((Node)BytesToStuct(temp_buf, typeof(Node)));
                                }
                                checkedListBox1.Items.Clear();
                                for (int i = 0; i < setSensor.Count; i++)
                                {
                                    if (setSensor[i].data.zeroConcentration <= 70000)
                                    {
                                        checkedListBox1.Items.Add(Encoding.Default.GetString(StructToBytes(setSensor[i].data.sensor_Name)).TrimEnd('\0'), true);


                                    }
                                    else
                                    {
                                        checkedListBox1.Items.Add(Encoding.Default.GetString(StructToBytes(setSensor[i].data.sensor_Name)).TrimEnd('\0'));

                                    }
                                }
                                checkedListBox1.SetSelected(setSensor.Count - 1, true);
                            }
                            // Thread.Sleep(200);
                            updateInfoText("设备：读取传感器信息完成！");
                            btn_ref.Enabled = true;
                            this.BeginInvoke(new Action(() =>
                            {
                                if (checkedListBox1.SelectedIndex >= 0)
                                {
                                    updateSensorUI(sensor[checkedListBox1.SelectedIndex]);
                                }
                                else
                                {
                                    updateSensorUI(sensor[0]);
                                }
                            }));
                        }
                    }
                    else
                    {
                        //MessageBox.Show(Encoding.Default.GetString(read_buf,3,5));// Encoding.Default.GetString(StructToBytes(sen.data.sensor_Unit));
                        updateInfoText("设备密码："+ Encoding.Default.GetString(read_buf, 3, 5));
                        setDeviceTime();
                    }
                 }
                 else
                 {

                     
                 }
             }
            

            Array.Clear(read_buf,0,read_buflen);
            read_buflen = 0;
            timer_ref.Start();
            timer_sensorrec.Stop();
         //   
            
        }
        void updateSetSensor(Node sen)
        {
            string name = Encoding.Default.GetString(StructToBytes(sen.data.sensor_Name));
            
            string[] sArray = name.Split('(');// 一定是单引 //分割字符串
            if(sArray.Length == 2)
            {
                txb_zwmc.Text = sArray[0];
                sArray = sArray[1].Split(')');// 一定是单引 //分割字符串
                txb_fzs.Text = sArray[0];//一氧化碳(CO)
            }
            txb_cgqdw.Text = Encoding.Default.GetString(StructToBytes(sen.data.sensor_Unit));
          //  MessageBox.Show(sen.data.adch.ToString());
            if (sen.data.adch < cmb_cjlx.Items.Count)
            {
                cmb_cjlx.SelectedIndex = sen.data.adch;
            }
            else
            {
                cmb_cjlx.SelectedIndex = 0;
            }
            txb_cgqlc.Text = sen.data.sensorRange.ToString();
            txb_sldnd.Text = sen.data.zeroConcentration.ToString();
            txb_jznd.Text = sen.data.onceConcentration.ToString();
            txb_gbjz.Text = sen.data.highAlarmVal.ToString();
            txb_dbjz.Text = sen.data.lowAlarmVal.ToString();
          /*  if (sen.data.adch < cmb_bjfs.Items.Count)
            {
                cmb_bjfs.SelectedIndex = sen.data.adch;
            }
            else
            {
                cmb_bjfs.SelectedIndex = 0;
            }*/

            txb_pbzdz.Text = sen.data.displayFixedValMax.ToString();
            txb_pbzxz.Text = sen.data.displayFixedValMin.ToString();
            txb_pbxsz.Text = sen.data.displayFixedVal.ToString();
            switch (sen.data.acc)
            {

                case 0:
                    cmb_sacc.SelectedIndex = 0;
                    break;
                case 1:
                    cmb_sacc.SelectedIndex = 1;
                    break;
                case 2:
                    cmb_sacc.SelectedIndex = 2;
                    break;
                default:
                    cmb_sacc.SelectedIndex = 0;
                    break;
            }
            if (sen.data.alarmType <= 2 && sen.data.alarmType >= 0)
            {
                cmb_bjfs.SelectedIndex = sen.data.alarmType;
            }
            else
            {
                cmb_bjfs.SelectedIndex = 0;
            }
         }

      

        private void button5_Click(object sender, EventArgs e)
        {
            
            Node sen_buf =new Node();
            try
            {
                         
                byte[] byteArray = new byte[Marshal.SizeOf(typeof(Sensor_Name))];
                string str_buf = txb_zwmc.Text + "(" + txb_fzs.Text + ")";
                byte[] tempByte = System.Text.Encoding.Default.GetBytes(str_buf);
                for (int i = 0; i < tempByte.Length; i++)
                {
                    byteArray[i] = tempByte[i];
                }
                
                sen_buf.data.sensor_Name = (Sensor_Name)BytesToStuct(byteArray, typeof(Sensor_Name));
                byteArray = new byte[Marshal.SizeOf(typeof(Sensor_Unit))];
                str_buf = txb_cgqdw.Text;
                tempByte = System.Text.Encoding.Default.GetBytes(str_buf);
                for (int i = 0; i < tempByte.Length; i++)
                {
                    byteArray[i] = tempByte[i];
                }
                sen_buf.data.sensor_Unit = (Sensor_Unit)BytesToStuct(byteArray, typeof(Sensor_Unit));
                switch (cmb_cjlx.SelectedIndex)
                {
                    case 1:
                        sen_buf.data.adch = 0x82;
                        break;
                    case 2:
                        sen_buf.data.adch = 0x81;
                        break;
                    default:
                        if (sensor.Count != 0)
                            sen_buf.data.adch = sensor[checkedListBox1.SelectedIndex].data.adch;
                        break;

                }
                sen_buf.data.sensorRange = float.Parse(txb_cgqlc.Text);
                switch (cmb_sacc.SelectedIndex)
                {

                    case 0: sen_buf.data.acc = 0; break;
                    case 1: sen_buf.data.acc = 1; break;
                    case 2: sen_buf.data.acc = 2; break;
                }
                sen_buf.data.zeroConcentration = float.Parse(txb_sldnd.Text);
                sen_buf.data.onceConcentration = float.Parse(txb_jznd.Text);
                sen_buf.data.lowAlarmVal = float.Parse(txb_dbjz.Text);
                sen_buf.data.alarmType = (byte)cmb_bjfs.SelectedIndex;
                sen_buf.data.highAlarmVal = float.Parse(txb_gbjz.Text);
                sen_buf.data.displayFixedValMin = float.Parse(txb_pbzxz.Text);
                sen_buf.data.displayFixedVal = float.Parse(txb_pbxsz.Text);
                sen_buf.data.displayFixedValMax = float.Parse(txb_pbzdz.Text);
                setSensor[1] = sen_buf;
            }
            catch (Exception t)
            {
                updateInfoText(t.ToString());
                return;
            }
            SaveFileDialog dlg = new SaveFileDialog();
            dlg.Filter = "配置文件(*.ini)|*.ini";
            dlg.Title = "传感器配置";
            dlg.InitialDirectory = Application.StartupPath + "\\gasset";
            dlg.FileName = txb_zwmc.Text + "(" + txb_fzs.Text + ")" + "(" + sen_buf.data.sensorRange.ToString() + Encoding.Default.GetString(StructToBytes(sen_buf.data.sensor_Unit)).Trim('\0') + ")";
            if (dlg.ShowDialog() != DialogResult.OK)
            {
                updateInfoText("您选择了取消保存！");
                return;
            }
            
           
   
            FileStream fs = new FileStream(dlg.FileName, FileMode.Create, FileAccess.Write);//创建写入文件 
            byte[] array = StructToBytes(sen_buf);
            fs.Write(array, 0, array.Length);
            fs.Close();

            updateInfoText("保存成功！");
           
        }

        private void btn_bcccgq_Click(object sender, EventArgs e)
        {
            OpenFileDialog dlg = new OpenFileDialog();

            dlg.Filter = "配置文件(*.ini)|*.ini";
            dlg.Title = "传感器配置";
            dlg.InitialDirectory = Application.StartupPath + "\\gasset";
           

            if (dlg.ShowDialog() == DialogResult.OK)
            {
                FileStream fs = new FileStream(dlg.FileName, FileMode.Open);//创建写入文件 


                long size = fs.Length;
                byte[] array = new byte[size];

                fs.Read(array, 0, array.Length);

                setSensor[checkedListBox1.SelectedIndex] = (Node)BytesToStuct(array, typeof(Node));

                fs.Close();
                //  setDeviceInfo.deviceName = (DEVICE_NAME)BytesToStuct(byteArray, typeof(DEVICE_NAME));

                updateSetSensor(setSensor[checkedListBox1.SelectedIndex]);

                updateInfoText("导入成功！");
            }
            else
            {
                updateInfoText("您选择了取消导入！");
                return;
            }

           
        }

        byte[] sensor_array;
        private void btn_pzcgq_Click(object sender, EventArgs e)
        {
     
            btn_pzcgq.Enabled = false;
            try
            {
                
                updateInfoText("主机：开始配置传感器信息！");
               
                timer_ref.Stop();
                timer_sensorrec.Stop();
                Thread.Sleep(100);
                byte[] array_buf = new byte[mySerialPort.BytesToRead];//定义byte数组,serialPort读取数据
                mySerialPort.Read(array_buf, 0, array_buf.Length);
                Array.Clear(read_buf, 0, read_buflen);
                read_buflen = 0;
                for (int i = 0; i < checkedListBox1.Items.Count; i++)
                {
                    Node sen = setSensor[i];
                    sen.data.adch = sensor[i].data.adch;
                    sen.data.b = sensor[i].data.b;
                    sen.data.k = sensor[i].data.k;
                    sen.data.zeroADVal = sensor[i].data.zeroADVal;
                    sen.data.onceADVal = sensor[i].data.onceADVal;
                    sen.data.sensorCurentADVal = sensor[i].data.sensorCurentADVal;
                    sen.data.sensorCurentConcentration = sensor[i].data.sensorCurentConcentration;
                  
                    if (checkedListBox1.GetItemChecked(i))
                    {
                        sen.data.zeroConcentration = 0;
                    }
                    else
                    {
                        sen.data.zeroConcentration = 80000;
                    }
                    setSensor[i] = sen;
                }
            }
            catch (Exception t)
            {
                updateInfoText(t.ToString());
            }

                
            
            

             sensor_array = new byte[setSensor.Count * Marshal.SizeOf(typeof(Node))];//将所有该设备传感器数据装入缓存
 
             byte[] temp_array = new byte[Marshal.SizeOf(typeof(Node))];

             for (int i = 0; i < setSensor.Count ; i++)
             {
                 temp_array =StructToBytes(setSensor[i]);
                 for (int j = 0; j < Marshal.SizeOf(typeof(Node));  j++)
                 {

                     sensor_array[j + i * Marshal.SizeOf(typeof(Node))] = temp_array[j];

                 }

             }
             byte[] sendArray = new byte[56];
             for (int j = 0; j < sendArray.Length ; j++)
             {

                  sendArray[j] = sensor_array[j];

             }
            writeMutiReg(sendArray, 0x2000);
            //Thread.Sleep(1000);
           // 
        }

        private void txb_zwmc_TextChanged(object sender, EventArgs e)
        {
            if (checkedListBox1.SelectedIndex >= 0)
            {
                byte[] byteArray = new byte[Marshal.SizeOf(typeof(Sensor_Name))];
                string str_buf = txb_zwmc.Text + "(" + txb_fzs.Text + ")";

                byte[] tempByte = System.Text.Encoding.Default.GetBytes(str_buf);
                for (int i = 0; i < tempByte.Length; i++)
                {
                    byteArray[i] = tempByte[i];
                }
                Node sen_buf = setSensor[checkedListBox1.SelectedIndex];
                sen_buf.data.sensor_Name = (Sensor_Name)BytesToStuct(byteArray, typeof(Sensor_Name));
                setSensor[checkedListBox1.SelectedIndex] = sen_buf;
                checkedListBox1.Items[checkedListBox1.SelectedIndex] = str_buf;

            }
        }

        private void txb_sbxh_TextChanged(object sender, EventArgs e)
        {
            byte[] byteArray = new byte[Marshal.SizeOf(typeof(DEVICE_NAME))];
            byte[] tempByte = System.Text.Encoding.Default.GetBytes(txb_sbxh.Text);
            for (int i = 0; i < tempByte.Length; i++)
            {
                byteArray[i] = tempByte[i];
            }
            setDeviceInfo.deviceName = (DEVICE_NAME)BytesToStuct(byteArray, typeof(DEVICE_NAME));
        }

        private void groupBox4_Enter_1(object sender, EventArgs e)
        {

        }

        private void groupBox5_Enter(object sender, EventArgs e)
        {

        }

        private void groupBox2_Enter(object sender, EventArgs e)
        {

        }

        private void button1_Click_2(object sender, EventArgs e)
        {
            Node tmp = setSensor[0];

            

            tmp.data.zeroConcentration = 0;
        //    tmp.data.zeroADVal = (UInt16)(sensor[0].data.sensorCurentADVal / float.Parse(txb_jzdc.Text) * 3.5);


            tmp.data.onceConcentration = 100;
          //  tmp.data.onceADVal = (UInt16)(sensor[0].data.sensorCurentADVal / float.Parse(txb_jzdc.Text) * 4.2);


            tmp.data.k = (tmp.data.onceConcentration - tmp.data.zeroConcentration) / (int)(tmp.data.onceADVal - tmp.data.zeroADVal);//计算斜率
            tmp.data.b = tmp.data.zeroConcentration - (tmp.data.k * tmp.data.zeroADVal);//计算偏移量
            setSensor[0] = tmp;
        }

        

        private void txb_cgqdw_TextChanged(object sender, EventArgs e)
        {
            if (checkedListBox1.SelectedIndex >= 0)
            {
                byte[] byteArray = new byte[Marshal.SizeOf(typeof(Sensor_Unit))];
                string str_buf = txb_cgqdw.Text;
                byte[] tempByte = System.Text.Encoding.Default.GetBytes(str_buf);
                for (int i = 0; i < tempByte.Length; i++)
                {
                    byteArray[i] = tempByte[i];
                }
                Node sen_buf = setSensor[checkedListBox1.SelectedIndex];
                sen_buf.data.sensor_Unit = (Sensor_Unit)BytesToStuct(byteArray, typeof(Sensor_Unit));
                sen_buf.data.sensor_Unit = (Sensor_Unit)BytesToStuct(byteArray, typeof(Sensor_Unit));

                setSensor[checkedListBox1.SelectedIndex] = sen_buf;
            }

            
        }

        private void txb_cgqlc_TextChanged(object sender, EventArgs e)
        {
            if (checkedListBox1.SelectedIndex >= 0)
            {
                try
                {
                    Node sen_buf = setSensor[checkedListBox1.SelectedIndex];
                    sen_buf.data.sensorRange = float.Parse(txb_cgqlc.Text);
                    setSensor[checkedListBox1.SelectedIndex] = sen_buf;
                }
                catch (Exception t)
                { }
            }
        }

        private void cmb_sacc_SelectedIndexChanged(object sender, EventArgs e)
        {
            if (checkedListBox1.SelectedIndex >= 0)
            {
                Node sen_buf = setSensor[checkedListBox1.SelectedIndex];


                switch (cmb_sacc.SelectedIndex)
                {

                    case 0: sen_buf.data.acc = 0; break;
                    case 1: sen_buf.data.acc = 1; break;
                    case 2: sen_buf.data.acc = 2; break;
                }
                setSensor[checkedListBox1.SelectedIndex] = sen_buf;
            }
        }

        private void txb_sldnd_TextChanged(object sender, EventArgs e)
        {
            if (checkedListBox1.SelectedIndex >= 0)
            {
                try
                {
                    Node sen_buf = setSensor[checkedListBox1.SelectedIndex];
                    sen_buf.data.zeroConcentration = float.Parse(txb_sldnd.Text);
                    setSensor[checkedListBox1.SelectedIndex] = sen_buf;
                }
                catch (Exception t)
                { }
            }
        }


        private void txb_dbjz_TextChanged(object sender, EventArgs e)
        {
            if (checkedListBox1.SelectedIndex >= 0)
            {
                try
                {
                    Node sen_buf = setSensor[checkedListBox1.SelectedIndex];
                    sen_buf.data.lowAlarmVal = float.Parse(txb_dbjz.Text);
                    setSensor[checkedListBox1.SelectedIndex] = sen_buf;
                }
                catch
                { }
            }


           
            
        }

        private void txb_bjfs_TextChanged(object sender, EventArgs e)
        {

        }

        private void txb_gbjz_TextChanged(object sender, EventArgs e)
        {
            if (checkedListBox1.SelectedIndex >= 0)
            {
                try
                {
                    Node sen_buf = setSensor[checkedListBox1.SelectedIndex];
                    sen_buf.data.highAlarmVal = float.Parse(txb_gbjz.Text);
                    setSensor[checkedListBox1.SelectedIndex] = sen_buf;
                }
                catch (Exception t)
                { }
            }

        }

        private void txb_pbzxz_TextChanged(object sender, EventArgs e)
        {
            if (checkedListBox1.SelectedIndex >= 0)
            {
                try
                {
                    Node sen_buf = setSensor[checkedListBox1.SelectedIndex];
                    sen_buf.data.displayFixedValMin = float.Parse(txb_pbzxz.Text);
                    setSensor[checkedListBox1.SelectedIndex] = sen_buf;
                }
                catch (Exception tt)
                {


                }
            }
        }

        private void txb_pbxsz_TextChanged(object sender, EventArgs e)
        {
            if (checkedListBox1.SelectedIndex >= 0)
            {
                Node sen_buf = setSensor[checkedListBox1.SelectedIndex];
                sen_buf.data.displayFixedVal = float.Parse(txb_pbxsz.Text);
                setSensor[checkedListBox1.SelectedIndex] = sen_buf;
            }
        }

        private void txb_pbzdz_TextChanged(object sender, EventArgs e)
        {
            if (checkedListBox1.SelectedIndex >= 0)
            {
                try
                {

                    if (txb_pbzdz.Text != "")
                    {
                        Node sen_buf = setSensor[checkedListBox1.SelectedIndex];
                        sen_buf.data.displayFixedValMax = float.Parse(txb_pbzdz.Text);
                        setSensor[checkedListBox1.SelectedIndex] = sen_buf;
                    }
                }
                catch (Exception t)
                {

                }
            }

        }

        private void cmb_cjlx_SelectedIndexChanged(object sender, EventArgs e)
        {
            if (checkedListBox1.SelectedIndex >= 0)
            {
                Node sen_buf = setSensor[checkedListBox1.SelectedIndex];
                
                sen_buf.data.adch = sensor[checkedListBox1.SelectedIndex].data.adch;
                setSensor[checkedListBox1.SelectedIndex] = sen_buf;
            }
        
        }

        private void cmb_bjfs_SelectedIndexChanged(object sender, EventArgs e)
        {
            if (checkedListBox1.SelectedIndex >= 0)
            {
                Node sen_buf = setSensor[checkedListBox1.SelectedIndex];
                sen_buf.data.alarmType = (byte)cmb_bjfs.SelectedIndex;
                setSensor[checkedListBox1.SelectedIndex] = sen_buf;
            }
        }

        private void txb_jznd_TextChanged(object sender, EventArgs e)
        {
            if (checkedListBox1.SelectedIndex >= 0)
            {
                try
                {
                    Node sen_buf = setSensor[checkedListBox1.SelectedIndex];
                    sen_buf.data.onceConcentration = float.Parse(txb_jznd.Text);
                    setSensor[checkedListBox1.SelectedIndex] = sen_buf;

                }
                catch
                { }
            }
        }


        private void checkedListBox1_SelectedIndexChanged(object sender, EventArgs e)
        {
         //   Thread.Sleep(50);
            if (checkedListBox1.SelectedIndex >= 0 && checkedListBox1.SelectedIndex <= 0xffff)
            {
                if (!Encoding.Default.GetString(StructToBytes(setSensor[checkedListBox1.SelectedIndex].data.sensor_Name)).Trim('\0').Contains("电池") && !Encoding.Default.GetString(StructToBytes(setSensor[checkedListBox1.SelectedIndex].data.sensor_Name)).Trim('\0').Contains("温度"))
                {
                    groupBox7.Enabled = true;
                }
                else
                {
                    groupBox7.Enabled = false;
                }
                updateSetSensor(setSensor[checkedListBox1.SelectedIndex]);
            }
        }

        private void groupBox12_Enter(object sender, EventArgs e)
        {

        }

        private void groupBox9_Enter(object sender, EventArgs e)
        {

        }

        private void txb_fzs_TextChanged(object sender, EventArgs e)
        {
            if (checkedListBox1.SelectedIndex >= 0)
            {
                byte[] byteArray = new byte[Marshal.SizeOf(typeof(Sensor_Name))];
                string str_buf = txb_zwmc.Text + "(" + txb_fzs.Text + ")";

                byte[] tempByte = System.Text.Encoding.Default.GetBytes(str_buf);
                for (int i = 0; i < tempByte.Length; i++)
                {
                    byteArray[i] = tempByte[i];
                }
                Node sen_buf = setSensor[checkedListBox1.SelectedIndex];
                sen_buf.data.sensor_Name = (Sensor_Name)BytesToStuct(byteArray, typeof(Sensor_Name));
                setSensor[checkedListBox1.SelectedIndex] = sen_buf;          
                checkedListBox1.Items[checkedListBox1.SelectedIndex] = str_buf;
                
            }
        }

        private void label7_Click(object sender, EventArgs e)
        {

        }

        private void label15_Click(object sender, EventArgs e)
        {

        }

        private void button2_Click(object sender, EventArgs e)
        {
            //setSensor.Clear();
        }

        private void groupBox13_Enter(object sender, EventArgs e)
        {

        }

        private void btn_ref_Click(object sender, EventArgs e)
        {
            btn_ref.Enabled = false;
            checkedListBox2.Items.Clear();
            readMutiReg(0x3000, StructToBytes(deviceInfo).Length);

        }

        private void checkedListBox2_MouseClick(object sender, MouseEventArgs e)
        {
            
        }

        private void checkedListBox2_SelectedIndexChanged(object sender, EventArgs e)
        {
            if (checkedListBox2.SelectedIndex >= 0)
                updateSensorUI(sensor[checkedListBox2.SelectedIndex]);
        }

        private void btf_cgqref_Click(object sender, EventArgs e)
        {
            setSensor.Clear();
            checkedListBox1.Items.Clear();
            for (int i = 0; i < sensor.Count; i++)
            {
                setSensor.Add(sensor[i]);
                if (setSensor[i].data.zeroConcentration <= 70000)
                {
                    checkedListBox1.Items.Add(Encoding.Default.GetString(StructToBytes(setSensor[i].data.sensor_Name)).TrimEnd('\0'), true);
                }
                else
                {
                    checkedListBox1.Items.Add(Encoding.Default.GetString(StructToBytes(setSensor[i].data.sensor_Name)).TrimEnd('\0'));
                }
            }
            if(setSensor.Count > 0)
            checkedListBox1.SetSelected(setSensor.Count - 1 ,true);
        }

        private void txb_bzxx_TextChanged(object sender, EventArgs e)
        {

        }

        private void checkedListBox1_MouseClick(object sender, MouseEventArgs e)
        {
            
        }
    }
}
