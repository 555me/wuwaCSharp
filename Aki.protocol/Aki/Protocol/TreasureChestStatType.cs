using Google.Protobuf.Reflection;

namespace Aki.Protocol;

public enum TreasureChestStatType
{
	[OriginalName("OneTime")]
	OneTime,
	[OriginalName("HsinToken")]
	HsinToken
}
