using System.Buffers.Binary;
using ThabeSoft.Modbus.DataUnits;

namespace ThabeSoft.Modbus.Primitives;


/// <summary>
/// 提供读缓冲区后自动调整下标的能力
/// </summary>
public ref struct SpanReader
{
    private int _currentIndex;
    private readonly ReadOnlySpan<byte> _source = [];


    public SpanReader(ReadOnlySpan<byte> source) => _source = source;
    public static implicit operator SpanReader(ReadOnlySpan<byte> source) => new(source);



    /// <summary>
    /// 尝试读取一个字节
    /// </summary>
    /// <param name="value">读取到的值</param>
    public Result TryReadByte(out byte value)
    {
        value = default;

        if (_currentIndex > _source.Length)
        {
            return ErrorTypes.BufferTooShort;
        }

        value = _source[_currentIndex++];
        return Result.Success;
    }
    /// <summary>
    /// 尝试读取一些字节
    /// </summary>
    /// <param name="length">要读取的长度</param>
    /// <param name="value">读取到的值</param>
    public Result TryReadBytes(int length, out ReadOnlySpan<byte> value)
    {
        value = default;

        if (_currentIndex + length > _source.Length)
        {
            return ErrorTypes.BufferTooShort;
        }

        value = _source.Slice(_currentIndex, length);

        _currentIndex += length;
        return Result.Success;
    }

    /// <summary>
    /// 尝试用大端序读取一个UInt16
    /// </summary>
    /// <param name="value">读取到的值</param>
    public Result TryReadUInt16BigEndian(out ushort value)
    {
        value = default;

        if (_currentIndex + 1 > _source.Length)
        {
            return ErrorTypes.BufferTooShort;
        }

        if (!BinaryPrimitives.TryReadUInt16BigEndian(_source.Slice(_currentIndex, 2), out value))
        {
            return ErrorTypes.BufferTooShort;
        }

        _currentIndex += 2;
        return Result.Success;
    }

    /// <summary>
    /// 尝试读取一个数据单元
    /// </summary>
    /// <param name="codec">数据单元编码器</param>
    /// <param name="value">读取到的值</param>
    public Result TryReadDataUnit<TDataUnit>(
            int dataLength,
            IDataUnitCodec<TDataUnit> codec,
            out TDataUnit value
        ) where TDataUnit : notnull, IDataUnit<TDataUnit>
    {
        value = default!;

        if (_currentIndex + dataLength > _source.Length)
        {
            return ErrorTypes.BufferTooShort;
        }

        if (!codec.TryDecode(_source.Slice(_currentIndex, dataLength), out value!))
        {
            return ErrorTypes.BufferTooShort;
        }

        _currentIndex += dataLength;
        return Result.Success;
    }
}