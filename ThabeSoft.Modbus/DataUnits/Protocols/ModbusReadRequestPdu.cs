using ThabeSoft.Modbus.Primitives;

namespace ThabeSoft.Modbus.DataUnits.Protocols;


/// <summary>
/// 表示一个 Modbus 读请求报文
/// </summary>
public readonly record struct ModbusReadRequestPdu : IDataUnit<ModbusReadRequestPdu>
{
    private ModbusReadRequestPdu(
            byte functionCode,
            ushort startAddress,
            ushort quantity
    )
    {
        FunctionCode = functionCode;
        StartAddress = startAddress;
        Quantity = quantity;
    }

    /// <summary>
    /// 功能码
    /// </summary>
    public byte FunctionCode { get; }

    /// <summary>
    /// 读取起始地址
    /// </summary>
    public ushort StartAddress { get; }

    /// <summary>
    /// 读取数量
    /// </summary>
    public ushort Quantity { get; }

    /// <summary>
    /// 总字节长度
    /// </summary>
    public ushort FullByteLength { get; } = 5;

    /// <summary>
    /// 尝试创建
    /// </summary>
    /// <param name="functionCode">功能码</param>
    /// <param name="startAddress">起始地址</param>
    /// <param name="quantity">读取数量</param>
    /// <param name="result">创建结果</param>
    public static Result TryCreate(
        byte functionCode,
        ushort startAddress,
        ushort quantity,
        out ModbusReadRequestPdu result)
    {
        if (functionCode is 0x01 or 0x02 or 0x03 or 0x04)
        {
            result = new(functionCode, startAddress, quantity);
            return Result.Success;
        }

        result = default;
        return ErrorTypes.InvalidFunctionCode;
    }

    /// <summary>
    /// 读线圈
    /// </summary>
    /// <param name="startAddress">起始地址</param>
    /// <param name="quantity">读取线圈数量</param>
    public static Result TryCreateCoil(ushort startAddress, ushort quantity, out ModbusReadRequestPdu result) =>
        TryCreate(
            functionCode: ModbusFunctionCode.ReadCoil,
            startAddress: startAddress,
            quantity: quantity,
            result: out result);

    /// <summary>
    /// 读离散输入
    /// </summary>
    /// <param name="startAddress">起始地址</param>
    /// <param name="quantity">读取线圈数量</param>
    public static Result TryCreateDiscreteInput(ushort startAddress, ushort quantity, out ModbusReadRequestPdu result) =>
        TryCreate(
            functionCode: ModbusFunctionCode.ReadDiscreteInput,
            startAddress: startAddress,
            quantity: quantity,
            result: out result);

    /// <summary>
    /// 读保持寄存器
    /// </summary>
    /// <param name="startAddress">起始地址</param>
    /// <param name="quantity">读取寄存器数量</param>
    public static Result TryCreateHoldingRegister(ushort startAddress, ushort quantity, out ModbusReadRequestPdu result) =>
        TryCreate(
            functionCode: ModbusFunctionCode.ReadHoldingRegister,
            startAddress: startAddress,
            quantity: quantity,
            result: out result);

    /// <summary>
    /// 读输入寄存器
    /// </summary>
    /// <param name="startAddress">起始地址</param>
    /// <param name="quantity">读取寄存器数量</param>
    public static Result TryCreateInputRegister(ushort startAddress, ushort quantity, out ModbusReadRequestPdu result) =>
        TryCreate(
            functionCode: ModbusFunctionCode.ReadInputRegister,
            startAddress: startAddress,
            quantity: quantity,
            result: out result);


    public static ushort GetFullLength() => 5;
}
