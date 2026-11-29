using Google.Protobuf.Reflection;

namespace Aki.Protocol;

public enum SceneDateUpdateReason
{
	[OriginalName("TimeFlowAuto")]
	TimeFlowAuto,
	[OriginalName("LevelPlayAuto")]
	LevelPlayAuto,
	[OriginalName("PlayerOperate")]
	PlayerOperate
}
