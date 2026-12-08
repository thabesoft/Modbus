using System.Buffers;
using ThabeSoft.Modbus.Primitives;

namespace ThabeSoft.Modbus.DataUnits.Protocols;


public readonly struct ModbusReadResponsePdu :
    IDataUnit<ModbusReadResponsePdu>, IDisposable
{
    private readonly DisposeFlag _disposeFlag = new();
    private readonly byte[] _buffer = [];
    private readonly byte _dataByteLength;


    private ModbusReadResponsePdu(
        byte functionCode,
        ReadOnlySpan<byte> values)
    {
        FunctionCode = functionCode;
        _dataByteLength = (byte)values.Length;

        _buffer = ArrayPool<byte>.Shared.Rent(values.Length);
        values.CopyTo(_buffer.AsSpan(0, values.Length));

        FullByteLength = (ushort)(2 + _dataByteLength);
    }


    public byte FunctionCode { get; }
    public ReadOnlySpan<byte> Data => _buffer.AsSpan(0, _dataByteLength);
    public ushort FullByteLength { get; }

    public void Dispose()
    {
        if (!_disposeFlag.TryMarkDisposed()) return;
        ArrayPool<byte>.Shared.Return(_buffer);
    }


    public static Result TryCreate(
        ModbusFunctionCode functionCode,
        ReadOnlySpan<byte> values,
        out ModbusReadResponsePdu pdu)
    {
        pdu = default;

        if (!functionCode.IsStandardRead)
            return ErrorTypes.InvalidFunctionCode;
        if (values.Length == 0)
            return ErrorTypes.QuantityIsZero;
        if (values.Length > byte.MaxValue)
            return ErrorTypes.BufferTooShort;


        pdu = new ModbusReadResponsePdu(functionCode, values);
        return Result.Success;
    }
}