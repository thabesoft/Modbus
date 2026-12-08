using System.Buffers.Binary;
using ThabeSoft.Modbus.DataUnits;

namespace ThabeSoft.Modbus.Primitives;


/// <summary>
/// 提供写缓冲区后自动调整下标的能力
/// </summary>
public ref struct SpanWriter
{
    private int _currentIndex;
    private readonly Span<byte> _destination = [];


    public SpanWriter(Span<byte> destination) => _destination = destination;
    public static implicit operator SpanWriter(Span<byte> source) => new(source);


    /// <summary>
    /// 尝试写入一个字节
    /// </summary>
    /// <param name="value">要写入的值</param>
    public Result TryWriteByte(byte value)
    {
        if (_currentIndex > _destination.Length)
        {
            return ErrorTypes.BufferTooShort;
        }
        _destination[_currentIndex] = value;

        _currentIndex++;
        return Result.Success;
    }

    /// <summary>
    /// 尝试写入一些字节
    /// </summary>
    /// <param name="value">要写入的值</param>
    public Result TryWriteBytes(ReadOnlySpan<byte> value)
    {
        if (_currentIndex + value.Length > _destination.Length)
        {
            return ErrorTypes.BufferTooShort;
        }
        if (!value.TryCopyTo(_destination.Slice(_currentIndex, value.Length)))
        {
            return ErrorTypes.BufferTooShort;
        }

        _currentIndex += value.Length;
        return Result.Success;
    }

    /// <summary>
    /// 尝试用大端序写入一个UInt16
    /// </summary>
    /// <param name="value">要写入的值</param>
    public Result TryWriteUInt16BigEndian(ushort value)
    {
        if (_currentIndex + 2 > _destination.Length)
        {
            return ErrorTypes.BufferTooShort;
        }

        if (!BinaryPrimitives.TryWriteUInt16BigEndian(_destination.Slice(_currentIndex, 2), value))
        {
            return ErrorTypes.BufferTooShort;
        }

        _currentIndex += 2;
        return Result.Success;
    }

    /// <summary>
    /// 尝试写入一个数据单元
    /// </summary>
    /// <typeparam name="TDataUnit">数据单元类型</typeparam>
    /// <param name="dataUnit">数据单元</param>
    /// <param name="codec">数据单元编码器</param>
    public Result TryWriteDataUnit<TDataUnit>(TDataUnit dataUnit, IDataUnitCodec<TDataUnit> codec)
        where TDataUnit : IDataUnit<TDataUnit>
    {
        if (_currentIndex + dataUnit.FullByteLength > _destination.Length)
        {
            return ErrorTypes.BufferTooShort;
        }

        var encodeResult = codec.TryEncode(_destination.Slice(_currentIndex, dataUnit.FullByteLength), dataUnit);
        if (!encodeResult) return encodeResult;

        _currentIndex += dataUnit.FullByteLength;
        return Result.Success;
    }
}
