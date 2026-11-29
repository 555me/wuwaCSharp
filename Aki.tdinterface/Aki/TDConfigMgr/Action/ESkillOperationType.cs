using System.Text.Json.Serialization;
using CSharpScript.Core.Common;

namespace Aki.TDConfigMgr.Action;

[JsonConverter(typeof(ESkillOperationTypeJsonConverter))]
[EnumExtensions]
public enum ESkillOperationType
{
	Enable,
	Disable,
	DisableSection
}
