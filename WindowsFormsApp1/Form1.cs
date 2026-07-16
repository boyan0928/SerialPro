using System;
using System.Collections.Generic;
using System.Drawing;
using System.IO.Ports;
using System.Linq;
using System.Text;
using System.Windows.Forms;
using WindowsFormsApp1.Services;

namespace WindowsFormsApp1
{
    /// <summary>
    /// 串口通信学习工具 — 主窗体。
    /// 
    /// 豆包教程的完整实现，逐行对照：
    ///   教程第3.1节 引用命名空间  → 文件顶部 using
    ///   教程第3.2节 声明全局串口  → _portService 字段（用了封装后的 Service 层）
    ///   教程第3.3节 打开串口      → btnOpenClose_Click
    ///   教程第3.4节 接收数据      → OnDataReceived（InvokeRequired 跨线程）
    ///   教程第3.5节 发送数据      → btnSendText_Click / btnSendHex_Click
    ///   教程第3.6节 关闭串口      → btnOpenClose_Click（关闭分支）
    ///
    /// ================================================================
    /// WinForms 事件驱动 vs WPF MVVM 数据绑定
    /// ================================================================
    /// WinForms 直接操作控件：txtLog.AppendText(...)、cmbPort.Items.Add(...)
    /// WPF 通过 Binding 间接操作：在 ViewModel 里改属性，界面自动刷新
    /// 两种方式没有优劣之分，工控上位机用 WinForms 直接操作反而更直观。
    /// ================================================================
    /// </summary>
    public partial class Form1 : Form
    {
        // ================================================================
        // 核心字段（对照豆包教程 3.2：声明全局串口对象）
        // ================================================================
        private readonly SerialPortService _portService;

        public Form1()
        {
            InitializeComponent();

            _portService = new SerialPortService();
            _portService.DataReceived += OnDataReceived;
            _portService.ErrorOccurred += OnErrorOccurred;

            // 初始化下拉列表
            InitializeComboBoxes();

            // 启动时扫描可用串口
            RefreshPorts();

            // 窗口关闭时确保串口关闭
            this.FormClosing += Form1_FormClosing;
        }

        // ================================================================
        // 初始化下拉列表选项
        // 教学：WinForms 直接往 ComboBox.Items 里塞数据，
        // 选中项通过 SelectedItem 获取，比 WPF 的 ItemsSource+SelectedItem 简单粗暴。
        // ================================================================
        private void InitializeComboBoxes()
        {
            // 波特率（常用列表）
            int[] baudRates = { 300, 600, 1200, 2400, 4800, 9600, 14400, 19200, 38400, 57600, 115200, 128000, 256000 };
            cmbBaudRate.Items.AddRange(baudRates.Cast<object>().ToArray());

            // 数据位
            int[] dataBits = { 5, 6, 7, 8 };
            cmbDataBits.Items.AddRange(dataBits.Cast<object>().ToArray());

            // 校验位
            cmbParity.Items.AddRange(new object[] { Parity.None, Parity.Odd, Parity.Even, Parity.Mark, Parity.Space });

            // 停止位
            cmbStopBits.Items.AddRange(new object[] { StopBits.One, StopBits.OnePointFive, StopBits.Two });

            // 默认选中：9600-8-None-One（行业标准 8N1）
            cmbBaudRate.SelectedItem = 9600;
            cmbDataBits.SelectedItem = 8;
            cmbParity.SelectedItem = Parity.None;
            cmbStopBits.SelectedItem = StopBits.One;
        }

        // ================================================================
        // 串口选择变化 → 更新参数速览标签
        // ================================================================
        private void UpdateConfigSummary()
        {
            if (cmbBaudRate.SelectedItem != null && cmbDataBits.SelectedItem != null &&
                cmbParity.SelectedItem != null && cmbStopBits.SelectedItem != null)
            {
                lblConfigSummary.Text = $"{cmbBaudRate.SelectedItem}-{cmbDataBits.SelectedItem}-{cmbParity.SelectedItem}-{cmbStopBits.SelectedItem}";
            }
        }

        // ================================================================
        // 刷新端口按钮（对照豆包教程：设备管理器→端口 查看 COM 号）
        // 教学：SerialPort.GetPortNames() 读的是 Windows 注册表，不是实时扫描硬件。
        // 刚插入 USB 转串口模块不会立刻出现，等几秒再点刷新。
        // ================================================================
        private void btnRefresh_Click(object sender, EventArgs e)
        {
            RefreshPorts();
        }

        private void RefreshPorts()
        {
            try
            {
                string[] ports = SerialPortService.GetAvailablePorts();
                cmbPort.Items.Clear();

                if (ports.Length == 0)
                {
                    SetStatus("未检测到 COM 口。请检查：1)设备管理器是否有端口设备 2)USB转串口模块是否已插入");
                }
                else
                {
                    cmbPort.Items.AddRange(ports.OrderBy(p => p).Cast<object>().ToArray());
                    if (cmbPort.Items.Count > 0)
                        cmbPort.SelectedIndex = 0;
                    SetStatus($"检测到 {ports.Length} 个串口，请选择");
                }
            }
            catch (Exception ex)
            {
                SetStatus($"扫描端口失败：{ex.Message}");
            }
        }

        // ================================================================
        // 打开/关闭串口按钮（对照豆包教程 3.3 + 3.6）
        // 
        // 教学：Open() 调用的是 Windows 底层 CreateFile API，会独占 COM 口资源。
        // 如果另一个程序（如串口调试助手）已经打开了 COM3，你会收到
        // UnauthorizedAccessException — 这就是"端口被占用"。
        // 跟 TCP 的 "Address already in use" 完全一样。
        // ================================================================
        private void btnOpenClose_Click(object sender, EventArgs e)
        {
            if (_portService.IsOpen)
            {
                // ===== 关闭串口 =====
                try
                {
                    _portService.Close();
                    UpdateUIForClosed();
                    SetStatus($"{cmbPort.SelectedItem} 已关闭");
                }
                catch (Exception ex)
                {
                    SetStatus($"关闭失败：{ex.Message}");
                }
            }
            else
            {
                // ===== 打开串口 =====
                if (cmbPort.SelectedItem == null)
                {
                    SetStatus("请先选择一个 COM 口");
                    return;
                }

                try
                {
                    // ★ 五个参数（对照豆包教程 3.3：五项核心配置）
                    string portName = cmbPort.SelectedItem.ToString();
                    int baudRate = (int)cmbBaudRate.SelectedItem;
                    int dataBits = (int)cmbDataBits.SelectedItem;
                    Parity parity = (Parity)cmbParity.SelectedItem;
                    StopBits stopBits = (StopBits)cmbStopBits.SelectedItem;

                    _portService.Configure(portName, baudRate, dataBits, parity, stopBits);
                    _portService.Open();
                    UpdateUIForOpened();
                    SetStatus($"{portName} 已打开 | {baudRate}-{dataBits}-{parity}-{stopBits}");
                }
                catch (UnauthorizedAccessException)
                {
                    SetStatus($"无法打开 {cmbPort.SelectedItem}：端口被占用或不存在。请检查设备管理器。");
                }
                catch (Exception ex)
                {
                    SetStatus($"打开失败：{ex.Message}");
                }
            }
        }

        // ================================================================
        // 发送文本按钮（对照豆包教程 3.5-① 发送普通字符串）
        // 教学：sp.Write("hello") 用 Encoding 属性（默认 ASCII）把字符串转字节发出去。
        // 工控场景基本不用这种方式——协议指令都是固定字节序列，不是自然语言。
        // ================================================================
        private void btnSendText_Click(object sender, EventArgs e)
        {
            if (!_portService.IsOpen)
            {
                SetStatus("请先打开串口");
                return;
            }

            string text = txtSend.Text.Trim();
            if (string.IsNullOrEmpty(text))
                return;

            try
            {
                _portService.Send(text);
                AppendLog($"[发送 文本] {DateTime.Now:HH:mm:ss.fff} → {text}");
                txtSend.Clear();
            }
            catch (Exception ex)
            {
                SetStatus($"发送失败：{ex.Message}");
            }
        }

        // ================================================================
        // 发送十六进制按钮（对照豆包教程 3.5-② 发送字节数组）
        // 
        // 教学：工控通信的标准方式。输入 "01 03 00 00 00 01 84 0A"，
        // 程序把它转成 byte[] 直接发出去。
        // 
        // 这条指令用 Modbus RTU 协议解读：
        //   01      站号（发给 1 号设备）
        //   03      功能码（读保持寄存器）
        //   00 00   起始地址
        //   00 01   读取数量（1个寄存器 = 2字节）
        //   84 0A   CRC16 校验码
        // 
        // 以后你看任何设备手册的数据帧，全是这种十六进制字节序列。
        // ================================================================
        private void btnSendHex_Click(object sender, EventArgs e)
        {
            if (!_portService.IsOpen)
            {
                SetStatus("请先打开串口");
                return;
            }

            string hexText = txtSend.Text.Trim();
            if (string.IsNullOrEmpty(hexText))
                return;

            try
            {
                byte[] data = ParseHexString(hexText);
                _portService.Send(data);

                string hexDisplay = BitConverter.ToString(data).Replace("-", " ");
                AppendLog($"[发送 HEX ] {DateTime.Now:HH:mm:ss.fff} → {hexDisplay}");
                txtSend.Clear();
            }
            catch (FormatException fex)
            {
                SetStatus($"格式错误：{fex.Message}");
            }
            catch (Exception ex)
            {
                SetStatus($"发送失败：{ex.Message}");
            }
        }

        // ================================================================
        // 清空日志
        // ================================================================
        private void btnClear_Click(object sender, EventArgs e)
        {
            txtLog.Clear();
        }

        // ================================================================
        // ★ 数据接收回调 —— 整个程序最关键的跨线程处理（对照豆包教程 3.4）
        //
        // 教学：这个回调执行在子线程（串口读取线程），不是 UI 线程！
        // 直接写 txtLog.AppendText(...) 会抛 InvalidOperationException：
        //   "跨线程操作无效: 从不是创建控件的线程访问它"
        //
        // 解决办法分两步：
        //   1. InvokeRequired 判断当前是否在 UI 线程
        //   2. 不在的话用 BeginInvoke 委托 UI 线程执行
        //
        // BeginInvoke vs Invoke：
        //   Invoke      = 同步，等 UI 线程执行完才返回（会阻塞串口读取线程）
        //   BeginInvoke = 异步，不等待（推荐，不阻塞串口线程）
        //
        // 豆包教程里写的是 this.Invoke(new Action(() => { ... }))，
        // 简化了 InvokeRequired 判断。直接 Invoke 也能跑，但加上判断更严谨。
        // ================================================================
        private void OnDataReceived(byte[] data)
        {
            // 转十六进制字符串 —— 工控报文全是十六进制
            string hex = BitConverter.ToString(data).Replace("-", " ");

            // ★ 跨线程调度到 UI 线程
            if (this.InvokeRequired)
            {
                this.BeginInvoke(new Action(() => AppendLog($"[接收] {DateTime.Now:HH:mm:ss.fff} ← {hex}")));
            }
            else
            {
                AppendLog($"[接收] {DateTime.Now:HH:mm:ss.fff} ← {hex}");
            }
        }

        private void OnErrorOccurred(string error)
        {
            if (this.InvokeRequired)
            {
                this.BeginInvoke(new Action(() =>
                {
                    AppendLog($"[错误] {DateTime.Now:HH:mm:ss.fff} {error}");
                    SetStatus(error);
                }));
            }
            else
            {
                AppendLog($"[错误] {DateTime.Now:HH:mm:ss.fff} {error}");
                SetStatus(error);
            }
        }

        // ================================================================
        // 窗口关闭时确保串口释放
        // ================================================================
        private void Form1_FormClosing(object sender, FormClosingEventArgs e)
        {
            if (_portService.IsOpen)
            {
                _portService.Close();
            }
            _portService.Dispose();
        }

        // ================================================================
        // UI 状态更新方法
        // ================================================================

        private void UpdateUIForOpened()
        {
            // 控件可用性
            cmbPort.Enabled = false;
            cmbBaudRate.Enabled = false;
            cmbDataBits.Enabled = false;
            cmbParity.Enabled = false;
            cmbStopBits.Enabled = false;

            // 按钮状态
            btnOpenClose.Text = "关闭串口";
            btnOpenClose.BackColor = Color.FromArgb(0xD3, 0x2F, 0x2F); // 红色

            // 连接指示
            lblConnection.Text = "● 已连接";
        }

        private void UpdateUIForClosed()
        {
            cmbPort.Enabled = true;
            cmbBaudRate.Enabled = true;
            cmbDataBits.Enabled = true;
            cmbParity.Enabled = true;
            cmbStopBits.Enabled = true;

            btnOpenClose.Text = "打开串口";
            btnOpenClose.BackColor = Color.FromArgb(0x38, 0x8E, 0x3C); // 绿色

            lblConnection.Text = "○ 未连接";
        }

        private void SetStatus(string message)
        {
            lblStatus.Text = message;
        }

        /// <summary>
        /// 往日志区追加文本，自动截断防止内存溢出。
        /// </summary>
        private void AppendLog(string text)
        {
            txtLog.AppendText(text + Environment.NewLine);

            // 超过 30000 字符自动截旧内容
            if (txtLog.TextLength > 30000)
            {
                txtLog.Text = "... (自动截断旧日志) ...\r\n"
                    + txtLog.Text.Substring(txtLog.Text.Length - 20000);
                txtLog.SelectionStart = txtLog.TextLength;
                txtLog.ScrollToCaret();
            }
        }

        // ================================================================
        // 工具方法：十六进制字符串 → 字节数组
        //
        // 输入 "01 03 FF 00" → 输出 byte[] { 0x01, 0x03, 0xFF, 0x00 }
        //
        // 逻辑很简单：
        //   1. 去掉空格、横线等分隔符 → "0103FF00"
        //   2. 每两个字符一组，Convert.ToByte("FF", 16) → 255
        //
        // 这是串口编程里最常用的小工具，以后写 Modbus 协议解析天天用。
        // ================================================================
        private byte[] ParseHexString(string hex)
        {
            if (string.IsNullOrWhiteSpace(hex))
                throw new FormatException("输入为空");

            // 去掉常见分隔符
            hex = hex.Replace(" ", "").Replace("-", "").Replace(",", "").Replace("0x", "").Replace("0X", "").Trim();

            if (hex.Length % 2 != 0)
                throw new FormatException($"长度必须是偶数（当前 {hex.Length} 个字符）。检查是否漏写了一个数字。");

            byte[] result = new byte[hex.Length / 2];
            for (int i = 0; i < result.Length; i++)
            {
                result[i] = Convert.ToByte(hex.Substring(i * 2, 2), 16);
            }
            return result;
        }
    }
}
