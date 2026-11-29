using Google.Protobuf.Reflection;

namespace Aki.Protocol;

public enum PhotographSubType
{
	[OriginalName("None")]
	None = 0,
	[OriginalName("PhotographSub")]
	PhotographSub = 7,
	[OriginalName("Role")]
	Role = 8,
	[OriginalName("Quest")]
	Quest = 9
}
