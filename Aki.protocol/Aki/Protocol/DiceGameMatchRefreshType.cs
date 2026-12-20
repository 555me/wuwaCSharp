using Google.Protobuf.Reflection;

namespace Aki.Protocol;

public enum DiceGameMatchRefreshType
{
	[OriginalName("Scramble")]
	Scramble,
	[OriginalName("Exchange")]
	Exchange
}
