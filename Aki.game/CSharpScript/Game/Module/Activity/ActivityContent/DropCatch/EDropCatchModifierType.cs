using System.Text.Json.Serialization;
using CSharpScript.Core.Common;

namespace CSharpScript.Game.Module.Activity.ActivityContent.DropCatch;

[JsonConverter(typeof(EDropCatchModifierTypeJsonConverter))]
[EnumExtensions]
public enum EDropCatchModifierType
{
	[EnumStringMember("Override")]
	Override,
	[EnumStringMember("Rate")]
	Rate,
	[EnumStringMember("Offset")]
	Offset
}
