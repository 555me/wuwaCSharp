using Google.Protobuf.Reflection;

namespace Aki.Protocol;

public enum RacingBetsRoundActionType
{
	[OriginalName("MatchStart")]
	MatchStart = 0,
	[OriginalName("RoundStart")]
	RoundStart = 1,
	[OriginalName("MatchRoundDice")]
	MatchRoundDice = 3,
	[OriginalName("DangoRoundStart")]
	DangoRoundStart = 2,
	[OriginalName("DangoMove")]
	DangoMove = 4,
	[OriginalName("DangoSkill")]
	DangoSkill = 5,
	[OriginalName("DangoChangeHigh")]
	DangoChangeHigh = 6,
	[OriginalName("CameraMove")]
	CameraMove = 7,
	[OriginalName("Destination")]
	Destination = 8,
	[OriginalName("UpdateRank")]
	UpdateRank = 9,
	[OriginalName("Transmit")]
	Transmit = 10,
	[OriginalName("OrganEffect")]
	OrganEffect = 11,
	[OriginalName("BlackHoleTransmit")]
	BlackHoleTransmit = 12
}
