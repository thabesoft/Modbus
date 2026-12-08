#if !NET10_0_OR_GREATER

using System.Diagnostics;
using System.Diagnostics.CodeAnalysis;

#pragma warning disable IDE0130 // 命名空间与文件夹结构不匹配
namespace System;
#pragma warning restore IDE0130 // 命名空间与文件夹结构不匹配


internal static class ObjectDisposedExceptionPolyfills
{
    extension(ObjectDisposedException)
    {
        [StackTraceHidden]
        public static void ThrowIf([DoesNotReturnIf(true)] bool condition, object instance)
        {
            if (!condition) return;
            throw new ObjectDisposedException(instance.GetType().Name);
        }
    }
}

#endif