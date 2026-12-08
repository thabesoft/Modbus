#if !NETCOREAPP3_0_OR_GREATER && !NETSTANDARD2_1_OR_GREATER

#pragma warning disable IDE0130 // 命名空间与文件夹结构不匹配
namespace System.Diagnostics.CodeAnalysis;
#pragma warning restore IDE0130 // 命名空间与文件夹结构不匹配


[AttributeUsage(AttributeTargets.Parameter, Inherited = false)]
internal sealed class DoesNotReturnIfAttribute(bool parameterValue) : Attribute
{
    public bool ParameterValue { get; } = parameterValue;
}

#endif