# 传感器查询响应解析

说明：
- 上述原始数据由多个 Modbus 响应分帧组成（功能码 `0x03`，每帧包含分帧头及 CRC）。
- 该工程中已有拼包与解析逻辑（见 `timer_sensorrec_Tick`），解析步骤如下：
  1. 按接收缓冲逐字节遍历，去掉每 64 字节分片内的头部（首片跳过 3 字节；当偏移 %64 == 62 时跳过 5 字节中间头）。
  2. 去掉最后两个字节的 CRC（每个整体回应在最后带 2 字节 CRC）。
  3. 将拼接后的有效 payload 按 `Marshal.SizeOf(typeof(Node))` 分片，每片调用 `BytesToStuct` 反序列化为 `Node` 结构。

原始接收（用户提供，已按空格分隔）：

```
01 03 20 66 66 86 40 FC 8C 85 40 00 97 F0 46 D8 1A 0E 39 00 00 00 00 54 06 96 07 00 00 00 00 66 66 86 40 00 00 60 40 66 66 66 40 9A 99 89 40 9A 99 89 40 9A 99 89 40 00 00 00 00 00 06 B5 26 0D
01 03 20 E7 B3 D8 B5 E7 C1 BF 28 42 41 54 29 00 00 00 56 00 00 00 00 00 00 00 01 00 F0 01 00 20 00 00 A0 40 FB C8 9F 46 55 D3 3A 47 B5 B4 DC 3E 6A 41 24 C3 79 01 FE 05 00 00 00 00 00 00 3D 5E
01 03 20 00 40 00 00 80 3F 00 00 00 40 00 C0 79 C4 00 00 00 3F 00 00 00 00 00 00 00 00 00 01 BC D7 CD E9 28 43 48 34 29 00 00 00 00 00 00 00 25 76 6F 6C 00 00 00 00 02 00 48 02 00 20 00 E9 A3
01 03 20 00 C8 42 96 F3 18 3F 55 B5 01 47 F6 ED 83 39 69 44 8F 3D D8 00 6D 20 00 00 00 00 00 00 20 42 00 00 C8 41 00 00 48 42 00 C0 79 C4 00 00 00 40 00 00 00 00 00 00 00 00 00 00 BF C9 F3 95
01 03 20 C8 BC C6 F8 28 45 58 29 00 00 00 00 00 00 25 4C 45 4C 00 00 00 00 00 00 A0 02 00 20 00 00 F0 41 00 00 F0 41 80 3A 00 47 34 39 A5 3A C8 1E 14 BF CB 01 8F 42 00 00 00 00 33 33 A7 42 D7
01 03 20 41 00 00 94 41 00 00 B8 41 5C 8F A2 41 66 66 AA 41 33 33 A7 41 00 00 00 00 02 03 D1 F5 C6 F8 28 4F 32 29 00 00 00 00 00 00 00 00 25 76 6F 6C 00 00 00 00 02 00 00 00 00 00 00 00 60 9A
01 03 20 7A 44 BE 37 6D 44 80 49 00 47 BC 74 13 3D 4A 6C 69 C3 38 18 89 4F 00 40 9C 47 00 00 FA 43 00 00 C0 41 00 00 48 42 00 C0 79 C4 00 00 C0 40 00 00 00 00 00 00 00 00 00 02 D2 BB D1 A1 F1
01 03 20 F5 BB AF CC BC 28 43 4F 29 00 00 00 00 70 70 6D 00 00 00 00 00 00 00 00 00 00 00 00 00 C8 42 8C 97 86 3F D5 2E 00 47 8F C2 75 3C 6D E7 23 C0 FA 00 70 17 00 40 9C 47 00 00 48 42 BC 35
01 03 20 00 00 20 41 00 00 A0 41 00 C0 79 C4 00 00 00 3F 00 00 00 00 00 00 00 00 00 04 C1 F2 BB AF C7 E2 28 48 32 53 29 00 00 00 00 00 70 70 6D 00 00 00 00 00 01 00 00 00 00 00 00 00 7A 72 66
01 03 20 44 00 00 7A 44 55 3E 00 47 B5 B4 DC 3E 6A 41 24 C3 18 00 50 28 00 40 9C 47 00 00 FA 43 00 00 C0 41 00 00 48 42 00 C0 79 C4 00 00 00 00 00 00 00 00 00 00 00 00 00 05 D2 BB D1 F5 F0 D9
01 03 20 BB AF CC BC 28 43 4F 29 00 00 00 00 70 70 6D 00 00 00 00 00 00 00 00 00 00 00 14 D3
```

> 说明：每行以 `01 03 20` 开头，表示这是从地址 0x2000 读取到的传感器区数据块的响应；每块后续包含 32（0x20）字节计数和实际 payload（本回复中保留原始字节以便复核）。

解析与输出建议（已在项目中可直接使用）：

- 直接解析并生成 Markdown 的方法（推荐）
  1. 在 `mainMenu` 的 `timer_sensorrec_Tick` 校验并拼接完 `sensor_buf` 后，调用下面的辅助函数 `ExportSensorListToMarkdown(sensor_buf, len, "docs/sensors_parsed.md")`。
  2. 该函数会把每个 `Node` 反序列化，并把常用字段（传感器名称、单位、量程、当前浓度、AD、零点、校准值、报警阈值、k、b、adc 通道、精度等）格式化成 Markdown 表格写入文件。

示例 C# 函数（可直接复制到 `mainMenu` 类内）：

```csharp
// 解析拼接后的 payload 并输出 Markdown（用到现有的 BytesToStuct 与 StructToBytes）
public void ExportSensorListToMarkdown(byte[] payload, int payloadLen, string outPath)
{
    int nodeSize = Marshal.SizeOf(typeof(Node));
    int count = payloadLen / nodeSize;
    var sb = new StringBuilder();
    sb.AppendLine("# 解析后的传感器列表\n");
    sb.AppendLine($"解析时间：{DateTime.Now}\n");
    sb.AppendLine("|Index|Name|Unit|Range|CurConc|CurAD|ZeroAD|OnceAD|ZeroConc|OnceConc|LowAlarm|HighAlarm|k|b|ADCh|Acc|");
    sb.AppendLine("|---:|---|---|---:|---:|---:|---:|---:|---:|---:|---:|---:|---:|---:|---:|---:|");

    for (int i = 0; i < count; i++)
    {
        byte[] tmp = new byte[nodeSize];
        Array.Copy(payload, i * nodeSize, tmp, 0, nodeSize);
        var obj = BytesToStuct(tmp, typeof(Node));
        if (obj == null) continue;
        Node n = (Node)obj;
        string name = Encoding.Default.GetString(StructToBytes(n.data.sensor_Name)).Trim('\0');
        string unit = Encoding.Default.GetString(StructToBytes(n.data.sensor_Unit)).Trim('\0');
        sb.AppendLine($"|{i}|{name}|{unit}|{n.data.sensorRange}|{n.data.sensorCurentConcentration}|{n.data.sensorCurentADVal}|{n.data.zeroADVal}|{n.data.onceADVal}|{n.data.zeroConcentration}|{n.data.onceConcentration}|{n.data.lowAlarmVal}|{n.data.highAlarmVal}|{n.data.k}|{n.data.b}|{n.data.adch}|{n.data.acc}|");
    }
    File.WriteAllText(outPath, sb.ToString(), Encoding.Default);
}
```

我已将原始十六进制原文保存在上方，建议你在本工程内运行上面的导出函数（或我可以帮你把该函数直接加入 `mainMenu.cs` 并在收到数据后自动写出 `docs/sensors_parsed.md`）。

需要我现在把导出函数插入到 `mainMenu.cs` 并在接收完成处自动调用以生成 `docs/sensors_parsed.md` 吗？