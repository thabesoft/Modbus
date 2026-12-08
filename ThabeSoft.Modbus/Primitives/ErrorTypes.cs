namespace ThabeSoft.Modbus.Primitives;


/// <summary>
/// 当前项目出现的所有错误类型
/// </summary>
[Flags]
public enum ErrorTypes
{
    None = 0,

    /// <summary>缓冲区长度不足</summary>
    BufferTooShort = 2,

    /// <summary>无效协议码</summary>
    InvalidProtocolId = 4,

    /// <summary>无效功能码</summary>
    InvalidFunctionCode = 4,

    QuantityIsZero = 8,
}