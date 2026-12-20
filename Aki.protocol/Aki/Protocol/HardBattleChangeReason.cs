using Google.Protobuf.Reflection;

namespace Aki.Protocol;

public enum HardBattleChangeReason
{
	[OriginalName("HBCRQuest")]
	Hbcrquest,
	[OriginalName("HBCRInstFailed")]
	HbcrinstFailed,
	[OriginalName("HBCRBigWorldFailed")]
	HbcrbigWorldFailed
}
