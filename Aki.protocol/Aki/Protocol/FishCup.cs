using Google.Protobuf.Reflection;

namespace Aki.Protocol;

public enum FishCup
{
	[OriginalName("SilverCup")]
	SilverCup,
	[OriginalName("NormalCup")]
	NormalCup,
	[OriginalName("GoldCup")]
	GoldCup
}
