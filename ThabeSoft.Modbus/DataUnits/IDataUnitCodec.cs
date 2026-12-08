using System.Diagnostics.CodeAnalysis;
using ThabeSoft.Modbus.Primitives;

namespace ThabeSoft.Modbus.DataUnits;


/// <summary>
/// 数据单元编码/解码器
/// </summary>
/// <typeparam name="TDataUnit">数据单元类型</typeparam>
public interface IDataUnitCodec<TDataUnit>
    where TDataUnit : IDataUnit<TDataUnit>
{
    /// <summary>
    /// 尝试编码
    /// </summary>
    /// <param name="destination">编码所存缓冲区</param>
    /// <param name="dataUnit">数据单元</param>
    Result TryEncode(Span<byte> destination, TDataUnit dataUnit);

    /// <summary>
    /// 尝试解码
    /// </summary>
    /// <param name="source">二进制数据源</param>
    /// <param name="dataUnit">解码的数据单元</param>
    Result TryDecode(ReadOnlySpan<byte> source, [NotNullWhen(true)] out TDataUnit? dataUnit);
}