using Google.Protobuf.Reflection;

namespace Aki.Protocol;

public enum BanChatType
{
	[OriginalName("None")]
	None,
	[OriginalName("All")]
	All,
	[OriginalName("Friend")]
	Friend,
	[OriginalName("Foreign")]
	Foreign,
	[OriginalName("Team")]
	Team
}
