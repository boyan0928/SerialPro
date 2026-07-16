# 串口通信学习工具（SerialPortDemo）

一个用于学习串口通信原理的 WinForms 上位机程序，基于 .NET Framework 4.7.2 + C#，从零理解 SerialPort 与 TCP Socket 的共通本质。

---

## 项目简介

本项目是串口通信从零到实践的学习项目，旨在让你通过**可运行的代码 + 虚拟串口环境**，在不购买任何硬件的情况下完整理解串口通信的全链路——从打开 COM 口、配置参数、发送接收字节，到理解波特率、数据格式、RS232/RS485 的区别。

核心认知：**串口通信和 TCP Socket 通信本质完全相同——都是字节流的收发，区别仅在于寻址方式**。TCP 靠 IP + 端口号寻址，串口靠 COM 口号 + 五个参数寻址。

---

## 技术栈

| 项 | 说明 |
|---|---|
| 语言 | C# 7.3 |
| 框架 | .NET Framework 4.7.2 |
| UI 框架 | Windows Forms (WinForms) |
| 架构 | 事件驱动（Form + Service 层） |
| 核心类库 | System.IO.Ports.SerialPort |

---

## 项目结构

```
WindowsFormsApp1/
├── WindowsFormsApp1.csproj    # 项目文件，引用 System.IO.Ports
├── Program.cs                 # Main() 入口
├── Form1.cs                   # ★ 主窗体，全部业务逻辑 + 教学注释
├── Form1.Designer.cs          # 控件布局声明（VS 设计器风格）
├── Form1.resx                 # 资源文件
└── Services/
    └── SerialPortService.cs   # ★ 串口通信服务层封装
```

### 各文件职责

**Program.cs** — 应用入口，设置 STAThread 和视觉样式后启动 Form1。

**Form1.cs** — 核心文件，包含：
- 串口配置（COM 口 / 波特率 / 数据位 / 校验位 / 停止位）
- 打开 / 关闭串口逻辑
- 发送文本和 HEX 数据
- 数据接收回调（含跨线程 `InvokeRequired` 处理）
- 十六进制字符串解析工具方法
- 所有方法均有中文教学注释

**Form1.Designer.cs** — WinForms 控件声明和布局代码，包含：
- 顶部蓝色标题栏（Panel + Label）
- 左侧"串口配置"分组框（5 个 ComboBox + 2 个 Button）
- 右侧"发送数据"分组框（TextBox + 2 个 Button）
- 右侧"接收日志"分组框（深色背景等宽字体 TextBox + 清空按钮）
- 底部灰色状态栏

**SerialPortService.cs** — 串口封装层，职责：

| 方法 | 说明 |
|---|---|
| `GetAvailablePorts()` | 扫描系统 COM 口列表 |
| `Configure(...)` | 配置 5 个串口参数 |
| `Open()` | 打开串口（调用 Windows CreateFile API 独占端口） |
| `Close()` | 关闭串口（解绑事件再关闭，防 bug） |
| `Send(byte[])` | 发送字节数组（工控标准方式） |
| `Send(string)` | 发送字符串（不推荐工控使用） |

---

## 界面说明

运行后的界面分为四个区域：

<img width="922" height="652" alt="Image" src="https://github.com/user-attachments/assets/65eaa491-a404-45aa-bf64-d9bfd35a5125" />

```
┌──────────────────────────────────────────────────────────────┐
│ [蓝色标题栏] 串口通信学习工具 | SerialPort = ...    ● 已连接  │
├──────────────┬───────────────────────────────────────────────┤
│ 串口配置      │  发送数据                                       │
│              │  ┌───────────────────────────────────────────┐ │
│ COM口:  [▼] │  │ 输入要发送的内容（文本或十六进制）         │ │
│ 波特率: [▼]  │  └───────────────────────────────────────────┘ │
│ 数据位: [▼]  │          [发送文本] [发送十六进制]              │
│ 校验位: [▼]  │                                                │
│ 停止位: [▼]  │  接收日志                                       │
│              │  ┌───────────────────────────────────────────┐ │
│ 9600-8-N-1   │  │ 深色区域，等宽字体，十六进制显示           │ │
│ [打开串口]    │  │ [接收] 14:30:01.123 ← 01 02 03 04       │ │
│ [刷新端口]    │  └───────────────────────────────────────────┘ │
│              │                          [清空日志]             │
├──────────────┴───────────────────────────────────────────────┤
│ [状态栏] COM3 已打开 | 9600-8-None-One                         │
└──────────────────────────────────────────────────────────────┘
```

- **串口配置区**：打开串口后变灰锁定，防止运行中途改参数导致通信异常
- **发送区**：支持文本模式和十六进制模式，Hex 输入支持空格/横线/无分隔符三种格式
- **接收日志区**：深色背景 + Consolas 等宽字体，工控调试标准风格。所有数据加时间戳，超过 30000 字符自动截断防止内存溢出
- **状态栏**：实时显示当前状态和串口参数

---

## 串口通信核心概念

### 五个必须参数（行业标配："8N1"）

| 参数 | 说明 | 常用值 |
|---|---|---|
| **PortName** | COM 口号 | COM1, COM3...（设备管理器→端口 查看） |
| **BaudRate** | 波特率（通信速度 / "语速"） | 9600, 115200。双方必须一致，否则乱码 |
| **DataBits** | 数据位（每帧有效数据位数） | 工控固定 8 |
| **Parity** | 校验位（简单查错） | 工控通常关闭（None） |
| **StopBits** | 停止位（帧结束停顿） | 工控固定 1 |

### RS232 vs RS485

| | RS232 | RS485 |
|---|---|---|
| 接线数 | 至少 3 根（TX, RX, GND） | 2 根（A, B 差分信号） |
| 连接数 | 一对一 | 最多 32 个设备 |
| 距离 | ≤ 15 米 | ≤ 1200 米 |
| 电压 | -15V ~ +15V | 差分 ±5V 左右 |
| 接头 | DB9 九针口 | 无统一标准，常用端子 |

**代码层面完全一样——** 无论是 RS232 还是 RS485，你的 C# 代码一行不用改，都是 `SerialPort.Open()` → `Write(byte[])` → `DataReceived` 事件。

### TX / RX / GND

| 引脚 | 全称 | 含义 |
|---|---|---|
| TX | Transmit | 发送数据 |
| RX | Receive | 接收数据 |
| GND | Ground | 公共地线（参考电压） |

接线原则：TX 接对方 RX，RX 接对方 TX，GND 接 GND。

### DataReceived 跨线程问题

`SerialPort.DataReceived` 事件在**子线程（线程池线程）**中触发，不能直接操作 UI 控件。WinForms 中必须使用 `InvokeRequired` 判断 + `BeginInvoke` 回到 UI 线程：

```csharp
private void OnDataReceived(byte[] data)
{
    string hex = BitConverter.ToString(data).Replace("-", " ");

    if (this.InvokeRequired)
    {
        this.BeginInvoke(new Action(() => {
            txtLog.AppendText($"[接收] {DateTime.Now:HH:mm:ss.fff} ← {hex}\r\n");
        }));
    }
    else
    {
        txtLog.AppendText($"[接收] {DateTime.Now:HH:mm:ss.fff} ← {hex}\r\n");
    }
}
```

### 粘包问题

串口是**流式传输**，没有消息边界。设备连发两次 `01 02` 和 `03 04`，你这边可能一次性读到 `01 02 03 04`。解决办法：在通信协议中定义帧格式（帧头 + 长度 + 数据 + 校验），从字节流中切分出完整帧。

---

## 开发环境配置

### 必需软件

| 软件 | 用途 | 下载 |
|---|---|---|
| Visual Studio 2019+ | 编译运行项目 | https://visualstudio.microsoft.com |
| com0com | 虚拟串口配对（无硬件测试） | https://sourceforge.net/projects/com0com/ |
| xTools 或任意串口调试助手 | 作为通信对端 | 各串口工具官网 |

### 虚拟串口环境搭建

在没有真实硬件的情况下，使用 com0com 虚拟串口 + xTools 串口调试助手实现软件闭环测试：

**步骤 1：安装 com0com**

下载并安装 com0com（开源免费），安装过程中会自动安装虚拟串口驱动。

**步骤 2：创建虚拟串口对**

1. 打开 com0com 设置工具（Setup Command Prompt 或 GUI）

2. 点击 "Add Pair" 创建一对虚拟串口，例如 COM3 ↔ COM4

3. 两个端口内部用虚拟线连接：COM3 的 TX 接 COM4 的 RX，反之亦然

4. 点击 "Apply" 使配置生效

<img width="445" height="364" alt="Image" src="https://github.com/user-attachments/assets/89814935-3671-4258-b2cc-f0fa6a0671da" />

**步骤 3：验证**

1. 打开设备管理器 → 端口(COM 和 LPT)，确认 COM3 和 COM4 已出现
2. 用本程序打开 COM3，xTools 打开 COM4
3. 两边参数设为一致（9600-8-None-1）
4. 在本程序中发送数据，xTools 应能收到；反之亦然

### com0com 注意事项

- com0com 默认**不模拟波特率**——两边设不同的波特率也能通信（因为是纯内存拷贝，不产生真实电信号）。要测试真实环境下波特率不匹配的后果，需勾选 "emulate baud rate" 选项
- com0com 在端口关闭时默认缓存数据，重新打开后会一次性倒出——这不是粘包，是缓冲区堆积
- 如果想体验真正的粘包现象，保持两端都打开，快速连续发送两条短消息即可观察到

---

## 串口调试助手

### xTools 简介

xTools 是一款功能丰富的串口调试工具，支持：

- 设备控制：打开/关闭 COM 口，配置波特率等参数

- 数据收发：手动输入十六进制或文本数据发送，实时显示接收数据

- 定时发送：按固定间隔自动发送数据（用于模拟下位机行为）

- 自动应答：收到特定数据后自动回复（用于模拟 PLC 应答）

- 数据转发：在两个 COM 口之间转发数据

- 日志格式：支持时间戳、毫秒精度、十六进制/ASCII 双栏显示

<img width="1368" height="800" alt="Image" src="https://github.com/user-attachments/assets/3a8f4fae-ede4-42c9-ba56-99e871fe63b2" />

### 其他推荐串口调试工具

| 工具 | 特点 |
|---|---|
| **xTools** | 功能全面，支持定时发送和自动应答 |
| **SSCOM** | 国产经典，轻量简洁 |
| **AccessPort** | 支持端口监控（抓包），调试利器 |
| **PuTTY** | 跨平台，支持串口/Telnet/SSH |
| **Serial Port Monitor** | 商业软件，专业抓包分析 |

---

## 关键代码解读

### 1. 串口 vs TCP Socket 对照

```csharp
// TCP Socket 方式
var client = new TcpClient();
client.Connect("192.168.1.100", 502);  // IP + 端口寻址
NetworkStream stream = client.GetStream();
stream.Write(data, 0, data.Length);    // 发字节数组
byte[] buffer = new byte[1024];
int len = stream.Read(buffer, 0, 1024); // 收字节数组
client.Close();

// SerialPort 方式（完全相同的逻辑）
var sp = new SerialPort("COM3", 9600, Parity.None, 8, StopBits.One);
sp.Open();                              // COM口 + 参数寻址
sp.Write(data, 0, data.Length);         // 发字节数组
byte[] buffer = new byte[1024];
int len = sp.Read(buffer, 0, 1024);     // 收字节数组
sp.Close();
```

### 2. 十六进制字符串转字节数组

工控通信中，所有协议指令最终都是 `byte[]`。这个方法是串口编程里最常用的工具：

```csharp
/// 输入: "01 03 00 00 00 01 84 0A" → 输出: byte[] { 0x01, 0x03, 0x00, ... }
private byte[] ParseHexString(string hex)
{
    hex = hex.Replace(" ", "").Replace("-", "").Replace(",", "")
             .Replace("0x", "").Replace("0X", "").Trim();

    if (hex.Length % 2 != 0)
        throw new FormatException("十六进制字符串长度必须是偶数");

    byte[] result = new byte[hex.Length / 2];
    for (int i = 0; i < result.Length; i++)
        result[i] = Convert.ToByte(hex.Substring(i * 2, 2), 16);
    return result;
}
```

### 3. Microsofde RTU 报文示例

程序默认发送框中预填了 Modbus RTU 报文：

```
01 03 00 00 00 01 84 0A
│  │  └─┬──┘ └─┬──┘ └─┬─┘
│  │    │      │       └── CRC16 校验码（84 0A）
│  │    │      └── 读取数量（1个寄存器 = 2字节）
│  │    └── 起始地址（从地址 0 开始读）
│  └── 功能码 03：读保持寄存器
└── 站号 01：发给地址为 1 的设备
```

---

## 上位机 / 下位机概念

```
┌─────────────────┐     RS232/RS485      ┌─────────────────┐
│   上位机 (PC)    │  TX ←──────────→ RX  │  下位机 (PLC等) │
│                  │  RX ←──────────→ TX  │                 │
│  跑 Windows      │  GND ──────────── GND│  跑固件程序      │
│  C# 程序操作串口  │                      │  监听串口等指令  │
└─────────────────┘                      └─────────────────┘
```

- **上位机**：运行在 PC 上，负责界面显示、用户交互、数据处理
- **下位机**：运行在嵌入式设备（PLC、单片机）上，负责直接控制硬件
- "上位/下位"是**角色**而非设备属性，同一台 PLC 对 PC 是下位机，对伺服驱动器是上位机
- 上位机通过通信协议（如 Modbus RTU）向下位机发指令、读取数据

---

## 运行步骤

1. 用 Visual Studio 打开 `WindowsFormsApp1.csproj`
2. 按 F5 编译运行
3. 确保 com0com 已创建虚拟串口对（如 COM3 ↔ COM4）
4. 点"刷新端口"，选择 COM3
5. 点"打开串口"（按钮变红，配置区锁定）
6. 打开 xTools，连接 COM4，参数设为 9600-8-None-1
7. 在程序发送区输入 HEX 数据（如 `01 03 00 00 00 01 84 0A`），点"发送十六进制"
8. 在 xTools 中可以看到收到的数据；xTools 发送的数据也会出现在程序的接收日志区
<img width="1845" height="652" alt="Image" src="https://github.com/user-attachments/assets/963f635d-b2a7-4804-a312-05351b60f7dc" />
---

## 常见问题

**Q: 没有真实串口设备怎么测试？**
A: 使用 com0com 创建虚拟串口对 + xTools 作为对端，完全不需要硬件。

**Q: 点"打开串口"报错"端口被占用"？**
A: 另一个程序（如 xTools、其他串口助手）已打开了同一个 COM 口。关掉那个程序，或者换一个口。

**Q: 设备管理器里没有 COM 口？**
A: 如果是笔记本电脑，可能主板没有物理串口。安装 com0com 或插入 USB 转串口模块后会出现。

**Q: 收到的数据全是乱码？**
A: 检查两侧的波特率是否一致——真实硬件上波特率不匹配会直接导致乱码（com0com 需勾选 "emulate baud rate" 才会模拟此行为）。

**Q: 为什么 xTools 关掉重开后，程序一下子收到一大堆旧数据？**
A: com0com 默认在端口关闭时缓存数据。这是缓冲区堆积，不是粘包。收到的大量数据实际上是在端口关闭期间积攒的。

**Q: 如何体验真正的粘包现象？**
A: 保持 COM3 和 COM4 都打开，在 xTools 中取消选中"优化帧间隔"，然后连发两条短数据。观察程序接收日志是否合并显示。

---

## 后续学习方向

完成本项目后，可以继续深入：

1. **Modbus RTU 协议**：在现有串口通信基础上，实现 Modbus 帧的组装、发送、解析
2. **RS485 总线通信**：一主多从的轮询机制、站号寻址
3. **与真实 PLC 通信**：将虚拟串口替换为真实硬件，用 Modbus RTU 读取/写入 PLC 寄存器
4. **上位机应用开发**：将串口通信集成到完整的工控上位机中（数据采集、曲线显示、报警处理）

---

## License

MIT

---

*项目创建于 2026-07-16，用于个人学习串口通信原理。*
