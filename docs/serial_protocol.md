# 上位机 — 串口通讯协议说明

## 概述
- 串口通信，默认波特率：9600（程序中 `mySerialPort.BaudRate = 9600`）。
- 设备地址（从机地址）固定为 `0x01`（请求报文第 0 字节）。
- 协议为类 Modbus 风格（功能码 `0x03` 读、`0x10` 写多寄存器），但实现细节以代码中请求构造为准。
- 报文尾部带 2 字节 CRC（代码中由 `CRC16` 函数计算并追加到报文末尾）。

---

## CRC 计算与附加顺序
- CRC 使用表驱动的 16 位算法（见代码 `ArrayCRCHigh` 和 `checkCRCLow` 表）。
- 计算函数：`Int16 CRC16(byte[] data, int arrayLength)`，对前 `arrayLength` 字节计算。
- 代码发送时将计算结果按下面方式放入报文末尾：
  - penultimate = `(byte)((crc & 0xff00) >> 8)`
  - last = `(byte)(crc & 0x00ff)`
- 在示例中以 `CRC_LO CRC_HI` 表示两字节 CRC（具体顺序建议以代码计算函数在实际帧上验证）。

---

## 报文总体格式（基于代码实现）

- 读寄存器（功能码 `0x03`，由 `readMutiReg(UInt16 addr, int len)` 构造）：
  - Byte[0] = SlaveAddr (0x01)
  - Byte[1] = 0x03
  - Byte[2] = AddrHigh
  - Byte[3] = AddrLow
  - Byte[4] = LenHigh
  - Byte[5] = LenLow
  - Byte[6] = CRC_LO
  - Byte[7] = CRC_HI

- 写多寄存器（功能码 `0x10`，由 `writeMutiReg(byte[] dat, UInt16 addr)` 构造）：
  - Byte[0] = SlaveAddr (0x01)
  - Byte[1] = 0x10
  - Byte[2] = AddrHigh
  - Byte[3] = AddrLow
  - Byte[4] = (byte)(dat.Length / 2 & 0xFF)
  - Byte[5] = (byte)(dat.Length & 0xFF)
  - Byte[6..] = dat（直接拷贝）
  - 末尾追加 2 字节 CRC

> 注意：代码在第 4、5 字节的用法并不完全等同于标准 Modbus 的寄存器数量字段，请以代码实现为准。

---

## 常用寄存器地址
- `0x1000` — 设备时间寄存器区域（写 7 字节 BCD 时间）。
- `0x2000` — 传感器配置区（读取/写入 `Node` 结构数据）。
- `0x3000` — 设备信息区（读写 `DEVICE_INFO` 数据结构）。

---

## DEVICE_INFO 数据布局（payload 起始偏移为 0）
- 0..7    (8 bytes)  — `deviceID`（DEVICE_ID）
- 8..15   (8 bytes)  — `deviceName`（DEVICE_NAME）
- 16..23  (8 bytes)  — `dEVICE_VER`（DEVICE_VER）
- 24..29  (6 bytes)  — `dEVICE_PRO_TIME`（出厂时间，BCD 存放）
- 30      (1 byte)   — `openTime`
- 31      (1 byte)   — `saveType`
- 32..35  (4 bytes)  — `dEVICE_RUN_TIME`
- 36..37  (2 bytes)  — `saveTime` (UInt16)
- 38      (1 byte)   — `alarmState`
- 39      (1 byte)   — `TX_ADDR`
- 40..41  (2 bytes)  — `saveNum` (UInt16)
- 42..43  (2 bytes)  — `deviceSleepTime` (UInt16)
- 44..47  (4 bytes)  — `save_addr`（DEVICE_SAVE_ADDR）
- 48..51  (4 bytes)  — `dEVICE_BAUD`（DEVICE_BAUD，按 BitConverter.ToInt32 解读波特率）

---

## 分帧与拼包处理（接收端处理逻辑）
- 设备发送长数据时会分 64 字节的块传输，块内包含地址/长度等头部信息。
- 上位机接收后在 `timer_sensorrec_Tick` 做拼包：
  - 遍历接收缓冲（去掉最后 2 字节 CRC），如果 `i % 64 == 0` 则跳过 3 字节头；如果 `i % 64 == 62` 则跳过 5 字节中间头；其余字节为有效 payload。
  - 拼接后的有效 payload 长度应能被 `Marshal.SizeOf(typeof(Node))` 整除，才能按 `Node` 重构传感器数组。

---

## 常见操作流程
- 建连并初始化时间：
  - 打开串口 -> 写时间 (`writeMutiReg(date, 0x1000)`) -> 读设备信息 (`readMutiReg(0x3000, StructToBytes(deviceInfo).Length)`) -> 读传感器信息 (`readMutiReg(0x2000, size)`)。
- 配置传感器：上位机将所有 `Node` 串成 `sensor_array`，分 56 字节块发送到 `0x2000`，设备响应写确认后继续下一块。

---

## 报文示例（十六进制，CRC 用占位符表示）

1) 读取设备信息（请求）
- 说明：读取 `0x3000`，长度 52（0x0034）
- 请求（不含 CRC）：
```
01 03 30 00 00 34
```
- 带 CRC：
```
01 03 30 00 00 34 CRC_LO CRC_HI
```
- 典型响应（不含 CRC）：
```
01 03 34 <52 bytes deviceInfo payload>
```

2) 写入设备时间（示例）
- 假设 `date` 长度为 7 字节，上位机调用 `writeMutiReg(date, 0x1000)`。
- 发送（不含 CRC）：
```
01 10 10 00 03 07 <7 date bytes>
```
- 带 CRC：
```
01 10 10 00 03 07 <7 date bytes> CRC_LO CRC_HI
```

3) 配置传感器 block 写（写 `0x2000` 起始）
- 上位机将 `sensor_array` 分片（每片 56 字节）发送，单片示例（不含 CRC）：
```
01 10 20 00 <lenHigh> <lenLow> <56 bytes data chunk>
```
- 设备会返回写确认帧，代码在接收端根据返回码处理下一片。

---

## 解析建议与注意事项
- 该实现不是严格标准 Modbus：`writeMutiReg` 中第 4、5 字节的含义与标准 Modbus 不完全一致，设备端应按本代码的实现约定解析。
- 分帧拼接逻辑需要严格按上面描述实现才能正确解析 `Node` 列表。
- CRC 必须与代码中的 `CRC16` 函数一致；在调试时建议使用同样的 CRC 实现生成并验证帧。

---

如果需要，我可以基于此文档为某个具体命令计算并填入真实 CRC（请指定要计算的命令及完整报文字节）。
