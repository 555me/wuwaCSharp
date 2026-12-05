using Google.Protobuf.Reflection;

namespace Aki.Protocol;

public enum RogueWeeklyEntryType
{
	[OriginalName("Unknow")]
	Unknow = 0,
	[OriginalName("Goods")]
	Goods = 2,
	[OriginalName("CommonBuff")]
	CommonBuff = 9
}
