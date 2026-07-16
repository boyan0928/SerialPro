using System;
using System.IO.Ports;

namespace WindowsFormsApp1.Services
{
    /// <summary>
    /// 串口通信服务层 —— 封装 System.IO.Ports.SerialPort 的底层操作。
    /// 
    /// ================================================================
    /// 串口 vs TCP Socket 对照表（它们本质完全相同，都是字节流收发）
    /// ================================================================
    ///   TCP Socket                    SerialPort
    ///   ────────────────────────────  ────────────────────────────
    ///   寻址 IP + Port                寻址 COM口号 + 5个参数
    ///   连接 Connect()                 打开 Open()
    ///   断开 Close()                   关闭 Close()
    ///   发送 Send(byte[])              发送 Write(byte[], offset, count)
    ///   接收 Receive(byte[])           接收 Read(byte[], offset, count)
    ///   异步通知 BeginReceive/Async     异步通知 DataReceived 事件
    ///
    /// ================================================================
    /// 五个必须参数（行业标配 8N1 = 8数据位+无校验+1停止位）
    /// ================================================================
    ///   PortName  — COM口号，如 "COM3"（设备管理器→端口 里看）
    ///   BaudRate  — 波特率，双方"语速"，不一致=乱码，常用9600/115200
    ///   DataBits  — 数据位，一次发几个有效bit，工控固定8
    ///   Parity    — 校验位，简单查错，工控基本都关掉(None)
    ///   StopBits  — 停止位，说完一句话的停顿，工控固定1
    ///
    /// ★ DataReceived 事件运行在子线程！不能直接操作 UI！
    ///   本类只负责收数据通过事件抛出，调度到 UI 线程是 Form1 的职责。
    /// ================================================================
    /// </summary>
    public class SerialPortService : IDisposable
    {
        private SerialPort _serialPort;

        /// <summary>收到数据时触发，参数是原始字节数组。★ 在子线程触发！</summary>
        public event Action<byte[]> DataReceived;

        /// <summary>串口出错时触发。</summary>
        public event Action<string> ErrorOccurred;

        public bool IsOpen => _serialPort?.IsOpen ?? false;

        /// <summary>
        /// 获取系统当前所有可用串口名称列表。
        /// 读的是 Windows 注册表，不是实时扫描硬件，刚插入的设备可能不立即可见。
        /// </summary>
        public static string[] GetAvailablePorts() => SerialPort.GetPortNames();

        /// <summary>
        /// 配置串口参数。必须先 Configure 再 Open，不能在 Open 状态下改参数。
        /// 跟 Socket 不能在连接后改 IP 一样道理。
        /// </summary>
        public void Configure(string portName, int baudRate, int dataBits, Parity parity, StopBits stopBits)
        {
            if (_serialPort != null)
            {
                _serialPort.DataReceived -= OnDataReceived;
                _serialPort.ErrorReceived -= OnErrorReceived;
                _serialPort.Dispose();
            }

            _serialPort = new SerialPort(portName, baudRate, parity, dataBits, stopBits)
            {
                ReadTimeout = 500,
                WriteTimeout = 500,
                Encoding = System.Text.Encoding.ASCII
            };

            _serialPort.DataReceived += OnDataReceived;
            _serialPort.ErrorReceived += OnErrorReceived;
        }

        /// <summary>
        /// DataReceived 事件处理。
        /// ★ 三个关键认识：
        /// 1. 串口是流式传输，没有消息边界。粘包和 TCP 一模一样。
        /// 2. BytesToRead 是缓冲区当前累积量，不是单条消息长度。
        /// 3. DataReceived 可能在 Close() 之后仍触发（.NET SerialPort 已知 bug），
        ///    所以必须检查 IsOpen。
        /// </summary>
        private void OnDataReceived(object sender, SerialDataReceivedEventArgs e)
        {
            try
            {
                if (_serialPort == null || !_serialPort.IsOpen)
                    return;

                int bytesToRead = _serialPort.BytesToRead;
                if (bytesToRead <= 0)
                    return;

                byte[] buffer = new byte[bytesToRead];
                _serialPort.Read(buffer, 0, bytesToRead);

                DataReceived?.Invoke(buffer);
            }
            catch (TimeoutException)
            {
                // 读超时，暂时没数据，正常情况
            }
            catch (Exception ex)
            {
                ErrorOccurred?.Invoke($"接收异常：{ex.Message}");
            }
        }

        private void OnErrorReceived(object sender, SerialErrorReceivedEventArgs e)
        {
            ErrorOccurred?.Invoke($"硬件错误：{e.EventType}");
        }

        /// <summary>
        /// 打开串口。Open() 会独占 COM 口资源。
        /// </summary>
        public void Open()
        {
            if (_serialPort == null)
                throw new InvalidOperationException("请先调用 Configure 配置串口参数");

            if (!_serialPort.IsOpen)
            {
                _serialPort.Open();
                _serialPort.DiscardInBuffer();
            }
        }

        /// <summary>
        /// 关闭串口。先解绑事件防止关闭过程中触发导致异常。
        /// </summary>
        public void Close()
        {
            if (_serialPort != null && _serialPort.IsOpen)
            {
                _serialPort.DataReceived -= OnDataReceived;
                _serialPort.ErrorReceived -= OnErrorReceived;
                _serialPort.Close();
            }
        }

        /// <summary>
        /// 发送字节数组——工控通信标准方式。
        /// 例：byte[] cmd = { 0x01,0x03,0x00,0x00,0x00,0x01,0x84,0x0A };
        /// </summary>
        public void Send(byte[] data)
        {
            if (!IsOpen)
                throw new InvalidOperationException("串口未打开");
            _serialPort.Write(data, 0, data.Length);
        }

        /// <summary>
        /// 发送字符串（不推荐工控使用，建议始终用 Send(byte[])）
        /// </summary>
        public void Send(string text)
        {
            if (!IsOpen)
                throw new InvalidOperationException("串口未打开");
            _serialPort.Write(text);
        }

        public void Dispose()
        {
            Close();
            _serialPort?.Dispose();
            _serialPort = null;
        }
    }
}
