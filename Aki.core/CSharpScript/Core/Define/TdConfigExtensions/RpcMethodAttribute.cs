using System;

namespace CSharpScript.Core.Define.TdConfigExtensions;

[AttributeUsage(AttributeTargets.Method, AllowMultiple = false)]
internal sealed class RpcMethodAttribute : Attribute
{
}
