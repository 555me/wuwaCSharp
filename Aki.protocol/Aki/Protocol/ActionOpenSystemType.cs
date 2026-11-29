using Google.Protobuf.Reflection;

namespace Aki.Protocol;

public enum ActionOpenSystemType
{
	[OriginalName("None")]
	None,
	[OriginalName("ActionOpenSystem")]
	ActionOpenSystem,
	[OriginalName("SoaringChallenge")]
	SoaringChallenge,
	[OriginalName("FishingHandIn")]
	FishingHandIn,
	[OriginalName("GreatSwordChallenge")]
	GreatSwordChallenge,
	[OriginalName("InfrHandIn")]
	InfrHandIn,
	[OriginalName("MotorRaceChallenge")]
	MotorRaceChallenge,
	[OriginalName("InfrV2HandIn")]
	InfrV2HandIn,
	[OriginalName("GiantSystem")]
	GiantSystem,
	[OriginalName("MechaScore")]
	MechaScore
}
