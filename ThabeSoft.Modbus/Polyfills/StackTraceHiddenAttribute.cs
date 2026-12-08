#if !NET6_0_OR_GREATER

#pragma warning disable IDE0130 // 命名空间与文件夹结构不匹配
namespace System.Diagnostics;
#pragma warning restore IDE0130 // 命名空间与文件夹结构不匹配


/// <summary>
/// Polyfill for StackTraceHiddenAttribute
/// </summary>
[AttributeUsage(
    AttributeTargets.Class |
    AttributeTargets.Method |
    AttributeTargets.Constructor |
    AttributeTargets.Struct,
    Inherited = false)]
internal sealed class StackTraceHiddenAttribute : Attribute;

#endif