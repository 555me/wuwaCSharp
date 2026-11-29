using CSharpScript.Core.Common;

namespace CSharpScript.Game.Module.MapRogue;

[EnumExtensions]
public enum EMapRogueSpineAnim
{
	[EnumStringMember("Idle")]
	Idle,
	[EnumStringMember("Run")]
	Move,
	[EnumStringMember("Cheer")]
	Cheer,
	[EnumStringMember("Fight")]
	Fight
}
