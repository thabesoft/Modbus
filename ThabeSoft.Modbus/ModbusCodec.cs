using ThabeSoft.Modbus.DataUnits;
using ThabeSoft.Modbus.DataUnits.Applicatioins;
using ThabeSoft.Modbus.DataUnits.Protocols;
using ThabeSoft.Modbus.Primitives;

namespace ThabeSoft.Modbus;

public static class ModbusCodec
{
    public static class Tcp
    {
        public static IDataUnitCodec<ModbusTcpAdu<ModbusReadRequestPdu>> ReadRequest { get; } =
            new ModbusTcpAduCodec<ModbusReadRequestPdu>(ModbusReadRequestPduCodec.Instance);

        public static IDataUnitCodec<ModbusTcpAdu<ModbusReadResponsePdu>> ReadResponse { get; } =
            new ModbusTcpAduCodec<ModbusReadResponsePdu>(ModbusReadResponsePduCodec.Instance);
    }
}

public static class ModbusAdu
{
    public static class Tcp
    {
        public static Result TryCreateReadCoilsRequest(
            ushort transactionId,
            byte slaveId,
            ushort startAddress,
            ushort quantity,
            out ModbusTcpAdu<ModbusReadRequestPdu> result
            )
        {
            result = default;

            var pduCreateResult = ModbusReadRequestPdu.TryCreateCoil(startAddress, quantity, out var pdu);
            if (!pduCreateResult) return pduCreateResult;

            result = new(transactionId, slaveId, pdu);
            return Result.Success;
        }


        public static Result TryCreateReadCoilsResponse(
            ushort transactionId,
            byte slaveId,
            ModbusFunctionCode functionCode,
            ReadOnlySpan<byte> values,
            out ModbusTcpAdu<ModbusReadResponsePdu> result
            )
        {
            result = default;
            var pduCreateResult = ModbusReadResponsePdu.TryCreate(functionCode, values, out var pdu);
            if (!pduCreateResult) return pduCreateResult;

            result = new(transactionId, slaveId, pdu);
            return Result.Success;
        }
    }
}