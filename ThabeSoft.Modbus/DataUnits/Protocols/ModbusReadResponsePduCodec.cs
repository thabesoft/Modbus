using System.Diagnostics.CodeAnalysis;
using ThabeSoft.Modbus.Primitives;

namespace ThabeSoft.Modbus.DataUnits.Protocols;


public sealed class ModbusReadResponsePduCodec : IDataUnitCodec<ModbusReadResponsePdu>
{
    public static ModbusReadResponsePduCodec Instance { get; } = new();
    private ModbusReadResponsePduCodec() { }


    public Result TryDecode(ReadOnlySpan<byte> source, [NotNullWhen(true)] out ModbusReadResponsePdu dataUnit)
    {
        SpanReader spanReader = source;
        dataUnit = default;

        var result =
            spanReader.TryReadByte(out var functionCode) |
            spanReader.TryReadByte(out var dataByteLength) |
            spanReader.TryReadBytes(dataByteLength, out var datas);

        if (!result) return result;
        return ModbusReadResponsePdu.TryCreate(functionCode, datas, out dataUnit);
    }

    public Result TryEncode(Span<byte> destination, ModbusReadResponsePdu dataUnit)
    {
        SpanWriter spanWriter = destination;

        if (destination.Length < dataUnit.FullByteLength)
        {
            return ErrorTypes.BufferTooShort;
        }

        return
            spanWriter.TryWriteByte(dataUnit.FunctionCode) |
            spanWriter.TryWriteBytes(dataUnit.Data);
    }
}