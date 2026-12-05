using Google.Protobuf.Reflection;

namespace Aki.Protocol;

public enum FavorQuestType
{
	[OriginalName("Talk")]
	Talk,
	[OriginalName("Favor")]
	Favor
}
