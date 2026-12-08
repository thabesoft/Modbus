#if !NETCOREAPP3_0_OR_GREATER && !NET5_0_OR_GREATER

#pragma warning disable IDE0130 // 命名空间与文件夹结构不匹配
namespace System.Diagnostics.CodeAnalysis;
#pragma warning restore IDE0130 // 命名空间与文件夹结构不匹配


/// <summary>
/// Polyfill for NotNullWhenAttribute
/// </summary>
[AttributeUsage(AttributeTargets.Parameter, Inherited = false)]
internal sealed class NotNullWhenAttribute(bool returnValue) : Attribute
{
    public bool ReturnValue { get; } = returnValue;
}

#endif