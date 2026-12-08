namespace ThabeSoft.Modbus;


/// <summary>
/// Modbus 标准异常码
/// </summary>
public readonly record struct ModbusExceptionCode
{
    #region --预设--

    /// <summary>
    /// 0x01: Illegal Function，非法功能码，从站不支持该功能
    /// </summary>
    public static ModbusExceptionCode IllegalFunction => new(0x01);

    /// <summary>
    /// 0x02: Illegal Data Address，非法数据地址，地址超出设备范围
    /// </summary>
    public static ModbusExceptionCode IllegalDataAddress => new(0x02);

    /// <summary>
    /// 0x03: Illegal Data Value，非法数据值，请求参数数值不合法
    /// </summary>
    public static ModbusExceptionCode IllegalDataValue => new(0x03);

    /// <summary>
    /// 0x04: Slave Device Failure，从站设备故障，执行请求时内部出错
    /// </summary>
    public static ModbusExceptionCode SlaveDeviceFailure => new(0x04);

    /// <summary>
    /// 0x05: Acknowledge，确认，任务已接收，需要较长时间后台处理
    /// </summary>
    public static ModbusExceptionCode Acknowledge => new(0x05);

    /// <summary>
    /// 0x06: Slave Device Busy，从站忙，请稍后重试
    /// </summary>
    public static ModbusExceptionCode SlaveDeviceBusy => new(0x06);

    /// <summary>
    /// 0x07: Negative Acknowledge，否定确认，无法执行请求程序
    /// </summary>
    public static ModbusExceptionCode NegativeAcknowledge => new(0x07);

    /// <summary>
    /// 0x08: Memory Parity Error，内存奇偶校验错误
    /// </summary>
    public static ModbusExceptionCode MemoryParityError => new(0x08);

    /// <summary>
    /// 0x0A: Gateway Path Unavailable，网关路径不可达
    /// </summary>
    public static ModbusExceptionCode GatewayPathUnavailable => new(0x0A);

    /// <summary>
    /// 0x0B: Gateway Target Device Failed To Respond，网关下游设备无响应
    /// </summary>
    public static ModbusExceptionCode GatewayTargetDeviceFailedToRespond => new(0x0B);


    #endregion


    private readonly byte _value;
    private ModbusExceptionCode(byte value) => _value = value;
}