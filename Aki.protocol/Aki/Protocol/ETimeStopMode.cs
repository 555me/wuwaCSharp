using Google.Protobuf.Reflection;

namespace Aki.Protocol;

public enum ETimeStopMode
{
	[OriginalName("ETimeStopModeNone")]
	None,
	[OriginalName("ETimeStopModeBlueprint")]
	Blueprint,
	[OriginalName("ETimeStopModeGameplay")]
	Gameplay,
	[OriginalName("ETimeStopModeLevelEvent")]
	LevelEvent,
	[OriginalName("ETimeStopModeGM")]
	Gm,
	[OriginalName("ETimeStopModeSkill")]
	Skill,
	[OriginalName("ETimeStopModeMAX")]
	Max
}
