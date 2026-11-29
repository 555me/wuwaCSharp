using System.Text.Json.Serialization;
using CSharpScript.Core.Common;

namespace Aki.TDConfigMgr.Action;

[JsonConverter(typeof(EDisplayModeInSkillOpJsonConverter))]
[EnumExtensions]
public enum EDisplayModeInSkillOp
{
	Ashen,
	Hide,
	Disable,
	Show
}
