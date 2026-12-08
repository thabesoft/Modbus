using Moq;
using System.Text;

namespace ThabeSoft.Modbus.UnitTests;


[TestClass]
public sealed class ModbusCodecTests
{
    [TestMethod]
    [DataRow(ushort.MinValue, byte.MinValue, ushort.MinValue, (ushort)1)]
    [DataRow(ushort.MaxValue, byte.MaxValue, ushort.MaxValue, ushort.MaxValue)]
    public void ReadCoilsRequest(ushort transactionId, byte slaveId, ushort startAddress, ushort quantity)
    {
        var reqCodec = ModbusCodec.Tcp.ReadRequest;

        var createAduResult = ModbusAdu.Tcp.TryCreateReadCoilsRequest(
            transactionId: transactionId,
            slaveId: slaveId,
            startAddress: startAddress,
            quantity: quantity,
            out var reqAdu);
        Assert.IsTrue(createAduResult, createAduResult.ToString());


        Span<byte> reqBuffer = stackalloc byte[reqAdu.FullByteLength];
        TestContext.WriteLine(Format("初始值", reqBuffer));

        var encodeResult = reqCodec.TryEncode(reqBuffer, reqAdu);
        Assert.IsTrue(encodeResult, encodeResult.ToString());
        TestContext.WriteLine(Format("编码后", reqBuffer));

        var decodeResult = reqCodec.TryDecode(reqBuffer, out var decodeReqAdu);
        Assert.IsTrue(decodeResult, decodeResult.ToString());
    }

    [TestMethod]
    public void ReadResponse()
    {
        var respCodec = ModbusCodec.Tcp.ReadResponse;

        Span<byte> buffer = stackalloc byte[1];
        buffer[0] = 0b0000_1111;

        var createAduResult = ModbusAdu.Tcp.TryCreateReadCoilsResponse(
            transactionId: 1,
            slaveId: 1,
            functionCode: ModbusFunctionCode.ReadCoil,
            values: buffer,
            out var respAdu);
        Assert.IsTrue(createAduResult, createAduResult.ToString());


        Span<byte> reqBuffer = stackalloc byte[respAdu.FullByteLength];
        TestContext.WriteLine(Format("初始值", reqBuffer));

        var encodeResult = respCodec.TryEncode(reqBuffer, respAdu);
        Assert.IsTrue(encodeResult, encodeResult.ToString());
        TestContext.WriteLine(Format("编码后", reqBuffer));

        var decodeResult = respCodec.TryDecode(reqBuffer, out var decodeReqAdu);
        Assert.IsTrue(decodeResult, decodeResult.ToString());
    }




    public static string Format(string title, ReadOnlySpan<byte> bytes)
    {
        StringBuilder sb = new();
        sb.Append($"{title}:");

        foreach (byte i in bytes)
            sb.AppendFormat(" {0:X2}", i);

        return sb.ToString();
    }

    public TestContext TestContext { get; set; }
}

