using System.Text.Json.Serialization;
using CSharpScript.Core.Common;

namespace CSharpScript.Game.Module.Activity.ActivityContent.DropCatch;

[JsonConverter(typeof(EDropCatchGameplayLeftMsgTypeJsonConverter))]
[EnumExtensions]
public enum EDropCatchGameplayLeftMsgType
{
	[EnumStringMember("Gameplay")]
	Gameplay,
	[EnumStringMember("DropItem")]
	DropItem
}
