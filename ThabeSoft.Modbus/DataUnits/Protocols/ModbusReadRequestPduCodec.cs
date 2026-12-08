using System.Diagnostics.CodeAnalysis;
using ThabeSoft.Modbus.Primitives;

namespace ThabeSoft.Modbus.DataUnits.Protocols;


internal sealed class ModbusReadRequestPduCodec : IDataUnitCodec<ModbusReadRequestPdu>
{
    public static ModbusReadRequestPduCodec Instance { get; } = new();
    private ModbusReadRequestPduCodec() { }


    public Result TryDecode(ReadOnlySpan<byte> source, [NotNullWhen(true)] out ModbusReadRequestPdu dataUnit)
    {
        dataUnit = default;

        if (source.Length < ModbusReadRequestPdu.GetFullLength())
        {
            return ErrorTypes.BufferTooShort;
        }

        SpanReader spanReader = source;

        var result =
            spanReader.TryReadByte(out var functionCode) |
            spanReader.TryReadUInt16BigEndian(out var startAddress) |
            spanReader.TryReadUInt16BigEndian(out var quantity);

        if (!result) return result;
        return ModbusReadRequestPdu.TryCreate(functionCode, startAddress, quantity, out dataUnit);
    }

    public Result TryEncode(Span<byte> destination, ModbusReadRequestPdu dataUnit)
    {
        if (destination.Length < dataUnit.FullByteLength)
        {
            return ErrorTypes.BufferTooShort;
        }

        SpanWriter spanWriter = destination;

        return
            spanWriter.TryWriteByte(dataUnit.FunctionCode) |
            spanWriter.TryWriteUInt16BigEndian(dataUnit.StartAddress) |
            spanWriter.TryWriteUInt16BigEndian(dataUnit.Quantity);
    }
}