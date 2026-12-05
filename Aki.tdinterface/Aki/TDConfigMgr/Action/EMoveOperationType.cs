using System.Text.Json.Serialization;
using CSharpScript.Core.Common;

namespace Aki.TDConfigMgr.Action;

[JsonConverter(typeof(EMoveOperationTypeJsonConverter))]
[EnumExtensions]
public enum EMoveOperationType
{
	Enable,
	Disable
}
