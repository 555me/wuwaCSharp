using System.Text.Json.Serialization;
using CSharpScript.Core.Common;

namespace Aki.TDConfigMgr.Action;

[JsonConverter(typeof(ECameraOperationTypeJsonConverter))]
[EnumExtensions]
public enum ECameraOperationType
{
	Enable,
	EnableSection,
	Disable
}
