using System.Text.Json.Serialization;
using CSharpScript.Core.Common;

namespace CSharpScript.Game.Module.Activity.ActivityContent.DropCatch;

[JsonConverter(typeof(EDropCatchCommandSourceJsonConverter))]
[EnumExtensions]
public enum EDropCatchCommandSource
{
	[EnumStringMember("Skill")]
	Skill
}
