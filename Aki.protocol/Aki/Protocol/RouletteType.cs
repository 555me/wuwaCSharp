using Google.Protobuf.Reflection;

namespace Aki.Protocol;

public enum RouletteType
{
	[OriginalName("Explore")]
	Explore,
	[OriginalName("Function")]
	Function,
	[OriginalName("TrapDefense")]
	TrapDefense,
	[OriginalName("Motorcycle")]
	Motorcycle,
	[OriginalName("Mecha")]
	Mecha
}
