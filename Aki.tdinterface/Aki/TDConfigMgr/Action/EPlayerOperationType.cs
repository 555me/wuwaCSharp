using System.Text.Json.Serialization;
using CSharpScript.Core.Common;

namespace Aki.TDConfigMgr.Action;

[JsonConverter(typeof(EPlayerOperationTypeJsonConverter))]
[EnumExtensions]
public enum EPlayerOperationType
{
	EnableAll,
	DisableAll,
	DisableModule
}
