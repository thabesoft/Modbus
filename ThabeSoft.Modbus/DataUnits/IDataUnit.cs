namespace ThabeSoft.Modbus.DataUnits;


/// <summary>
/// 表示一个数据单元
/// </summary>
/// <typeparam name="TSelf">实现该接口的具体数据单元类型</typeparam>
public interface IDataUnit<TSelf>
    where TSelf : IDataUnit<TSelf>
{
    /// <summary>
    /// 所占用的总字节长度
    /// </summary>
    ushort FullByteLength { get; }
}