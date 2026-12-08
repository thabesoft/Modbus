namespace ThabeSoft.Modbus.DataUnits.Applicatioins;


/// <summary>
/// 表示一个 ModbusTcp 请求报文
/// </summary>
/// <typeparam name="TProtocolDataUnit">协议数据单元</typeparam>

public readonly record struct ModbusTcpAdu<TProtocolDataUnit> : IDataUnit<ModbusTcpAdu<TProtocolDataUnit>>
        where TProtocolDataUnit : IDataUnit<TProtocolDataUnit>
{
    /// <inheritdoc/>
    /// <param name="transactionId">事务 Id</param>
    /// <param name="slaveId">从站 Id</param>
    /// <param name="protocolDataUnit">协议数据单元</param>
    public ModbusTcpAdu(
        ushort transactionId,
        byte slaveId,
        TProtocolDataUnit protocolDataUnit)
    {
        TransactionId = transactionId;
        ProtocolId = 0;
        SlaveId = slaveId;
        ProtocolDataUnit = protocolDataUnit;
        FullByteLength = (ushort)(7 + protocolDataUnit.FullByteLength);
    }


    /// <summary>
    /// 事务 Id
    /// </summary>
    public ushort TransactionId { get; }
    /// <summary>
    /// 协议 Id
    /// </summary>
    public ushort ProtocolId { get; }
    /// <summary>
    /// 从站 Id
    /// </summary>
    public byte SlaveId { get; }
    /// <summary>
    /// 协议数据单元
    /// </summary>
    public TProtocolDataUnit ProtocolDataUnit { get; }
    /// <summary>
    /// 总字节长度
    /// </summary>
    public ushort FullByteLength { get; }
}