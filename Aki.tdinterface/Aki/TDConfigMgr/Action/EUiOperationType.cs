using System.Text.Json.Serialization;
using CSharpScript.Core.Common;

namespace Aki.TDConfigMgr.Action;

[JsonConverter(typeof(EUiOperationTypeJsonConverter))]
[EnumExtensions]
public enum EUiOperationType
{
	Enable,
	EnableSectionalUi,
	Disable
}
