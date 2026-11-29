using System.Text.Json.Serialization;
using CSharpScript.Core.Common;

namespace Aki.TDConfigMgr.Action;

[JsonConverter(typeof(ETeamDisplayModeInSkillOpJsonConverter))]
[EnumExtensions]
public enum ETeamDisplayModeInSkillOp
{
	Normal,
	Lock
}
