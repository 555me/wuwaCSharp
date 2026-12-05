using System.Text.Json.Serialization;
using CSharpScript.Core.Common;

namespace Aki.TDConfigMgr.Action;

[JsonConverter(typeof(ESceneInteractionOperationTypeJsonConverter))]
[EnumExtensions]
public enum ESceneInteractionOperationType
{
	Enable,
	Disable
}
