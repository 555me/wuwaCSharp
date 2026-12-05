using CSharpScript.Core.Common;

namespace CSharpScript.Game.LevelGamePlay.PianoGameplay;

[EnumExtensions]
public enum EPianoGameplayQteFailReason
{
	[EnumStringMember("超时")]
	Timeout,
	[EnumStringMember("按下按键顺序错误")]
	WrongKey
}
