using Google.Protobuf.Reflection;

namespace Aki.Protocol;

public enum RogueChallengeModeType
{
	[OriginalName("None")]
	None,
	[OriginalName("NormalInst")]
	NormalInst,
	[OriginalName("TowerTrial")]
	TowerTrial
}
