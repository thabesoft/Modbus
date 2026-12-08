using System.Diagnostics.CodeAnalysis;
using ThabeSoft.Modbus.Primitives;

namespace ThabeSoft.Modbus.DataUnits.Applicatioins;


/// <summary>
/// 提供 ModbusTcp 请求报文 编码/解码 能力
/// </summary>
/// <typeparam name="TProtocolDataUnit">协议数据单元</typeparam>
/// <param name="dataUnitCodec">协议数据单元编码器</param>
internal sealed class ModbusTcpAduCodec<TProtocolDataUnit>(
        IDataUnitCodec<TProtocolDataUnit> dataUnitCodec
    ) : IDataUnitCodec<ModbusTcpAdu<TProtocolDataUnit>>
        where TProtocolDataUnit : IDataUnit<TProtocolDataUnit>
{
    public Result TryDecode(ReadOnlySpan<byte> source, [NotNullWhen(true)] out ModbusTcpAdu<TProtocolDataUnit> dataUnit)
    {
        dataUnit = default;
        var unpacker = new SpanReader(source);

        var result =
            unpacker.TryReadUInt16BigEndian(out var transactionId) |
            unpacker.TryReadUInt16BigEndian(out var protocolId) |
            unpacker.TryReadUInt16BigEndian(out var contentByteLength) |
            unpacker.TryReadByte(out var slaveId) |
            unpacker.TryReadDataUnit(contentByteLength - 1, dataUnitCodec, out var pdu);

        if (!result) return result;
        if (protocolId != 0) return result | ErrorTypes.InvalidProtocolId;

        dataUnit = new(transactionId, slaveId, pdu);
        return Result.Success;
    }

    public Result TryEncode(Span<byte> destination, ModbusTcpAdu<TProtocolDataUnit> dataUnit)
    {
        var packer = new SpanWriter(destination);

        return
            packer.TryWriteUInt16BigEndian(dataUnit.TransactionId) |
            packer.TryWriteUInt16BigEndian(dataUnit.ProtocolId) |
            packer.TryWriteUInt16BigEndian((ushort)(1 + dataUnit.ProtocolDataUnit.FullByteLength)) |
            packer.TryWriteByte(dataUnit.SlaveId) |
            packer.TryWriteDataUnit(dataUnit.ProtocolDataUnit, dataUnitCodec);
    }
}
