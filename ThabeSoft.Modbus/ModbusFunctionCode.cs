namespace ThabeSoft.Modbus;


/// <summary>
/// Modbus 标准功能码常量
/// </summary>
public readonly record struct ModbusFunctionCode
{
    private const byte ExceptionFlag = 0x80;

    #region --预设--

    /// <summary>
    /// 0x01：读线圈 (Read Coils)
    /// </summary>
    public static ModbusFunctionCode ReadCoil => new(0x01);

    /// <summary>
    /// 0x02：读离散输入 (Read Discrete Inputs)
    /// </summary>
    public static ModbusFunctionCode ReadDiscreteInput => new(0x02);

    /// <summary>
    /// 0x03：读保持寄存器 (Read Holding Registers)
    /// </summary>
    public static ModbusFunctionCode ReadHoldingRegister => new(0x03);

    /// <summary>
    /// 0x04：读输入寄存器 (Read Input Registers)
    /// </summary>
    public static ModbusFunctionCode ReadInputRegister => new(0x04);

    /// <summary>
    /// 0x05：写单个线圈 (Write Single Coil)
    /// </summary>
    public static ModbusFunctionCode WriteSingleCoil => new(0x05);

    /// <summary>
    /// 0x06：写单个寄存器 (Write Single Register)
    /// </summary>
    public static ModbusFunctionCode WriteSingleRegister => new(0x06);

    /// <summary>
    /// 0x07：读异常状态 (Read Exception Status)，多用于串行 RTU
    /// </summary>
    public static ModbusFunctionCode ReadExceptionStatus => new(0x07);

    /// <summary>
    /// 0x08：诊断 (Diagnostics)
    /// </summary>
    public static ModbusFunctionCode Diagnostics => new(0x08);

    /// <summary>
    /// 0x0B：获取通信事件计数器 (Get Comm Event Counter)
    /// </summary>
    public static ModbusFunctionCode GetCommEventCounter => new(0x0B);

    /// <summary>
    /// 0x0C：获取通信事件日志 (Get Comm Event Log)
    /// </summary>
    public static ModbusFunctionCode GetCommEventLog => new(0x0C);

    /// <summary>
    /// 0x0F：写多个线圈 (Write Multiple Coils)
    /// </summary>
    public static ModbusFunctionCode WriteMultipleCoils => new(0x0F);

    /// <summary>
    /// 0x10：写多个寄存器 (Write Multiple Registers)
    /// </summary>
    public static ModbusFunctionCode WriteMultipleRegisters => new(0x10);

    /// <summary>
    /// 0x11：报告从站标识 (Report Server ID)
    /// </summary>
    public static ModbusFunctionCode ReportServerId => new(0x11);

    /// <summary>
    /// 0x14：读文件记录 (Read File Record)
    /// </summary>
    public static ModbusFunctionCode ReadFileRecord => new(0x14);

    /// <summary>
    /// 0x15：写文件记录 (Write File Record)
    /// </summary>
    public static ModbusFunctionCode WriteFileRecord => new(0x15);

    /// <summary>
    /// 0x16：掩码写寄存器 (Mask Write Register)
    /// </summary>
    public static ModbusFunctionCode MaskWriteRegister => new(0x16);

    /// <summary>
    /// 0x17：读写多个寄存器 (Read/Write Multiple Registers)
    /// </summary>
    public static ModbusFunctionCode ReadWriteMultipleRegisters => new(0x17);

    /// <summary>
    /// 0x18：读 FIFO 队列 (Read FIFO Queue)
    /// </summary>
    public static ModbusFunctionCode ReadFifoQueue => new(0x18);

    #endregion


    private readonly byte _value;
    private ModbusFunctionCode(byte value, bool isException = false)
    {
        _value = value;
        IsException = isException;
    }


    public bool IsException { get; }

    public bool IsStandardRead =>
        this == ReadCoil || this == ReadDiscreteInput || this == ReadHoldingRegister || this == ReadInputRegister;
    public bool IsStandardWrite =>
        this == WriteSingleCoil || this == WriteSingleRegister || this == WriteMultipleCoils || this == WriteMultipleRegisters;


    public ModbusFunctionCode AsException() => new(_value, true);
    public ModbusFunctionCode AsOriginal() => new(_value, false);


    public static implicit operator byte(ModbusFunctionCode code)
    {
        if (code.IsException)
        {
            return AsExceptionFunctionCode(code._value);
        }

        return code._value;
    }
    public static implicit operator ModbusFunctionCode(byte code)
    {
        if (IsExceptionResponse(code))
        {
            return new(AsOriginalFunctionCode(code), true);
        }

        return new(code);
    }


    /// <summary>
    /// 是否是异常码
    /// </summary>
    public static bool IsExceptionResponse(byte functionCode) =>
        (functionCode & ExceptionFlag) != 0;

    /// <summary>
    /// 转为原始功能码
    /// </summary>
    /// <param name="exceptionFunctionCode">异常功能码</param>
    public static byte AsOriginalFunctionCode(byte exceptionFunctionCode) =>
        (byte)(exceptionFunctionCode & ~ExceptionFlag);

    /// <summary>
    /// 转为异常功能码
    /// </summary>
    /// <param name="originalFunctionCode">原始功能码</param>
    public static byte AsExceptionFunctionCode(byte originalFunctionCode) =>
        (byte)(originalFunctionCode | ExceptionFlag);
}