using Google.Protobuf.Reflection;

namespace Aki.Protocol;

public enum DangoBrawlPhase
{
	[OriginalName("EventSelect")]
	EventSelect,
	[OriginalName("Prepare")]
	Prepare,
	[OriginalName("Fighting")]
	Fighting,
	[OriginalName("FightRestore")]
	FightRestore
}
