using Google.Protobuf.Reflection;

namespace Aki.Protocol;

public enum RacingBetsDangoActionType
{
	[OriginalName("Move")]
	Move,
	[OriginalName("Skill")]
	Skill,
	[OriginalName("Dice")]
	Dice,
	[OriginalName("ChangeHigh")]
	ChangeHigh,
	[OriginalName("DangoTransmit")]
	DangoTransmit,
	[OriginalName("Organ")]
	Organ,
	[OriginalName("DangoBlackHoleTransmit")]
	DangoBlackHoleTransmit
}
