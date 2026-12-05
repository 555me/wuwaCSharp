using Google.Protobuf.Reflection;

namespace Aki.Protocol;

public enum ChatChannelType
{
	[OriginalName("Default")]
	Default,
	[OriginalName("Private")]
	Private,
	[OriginalName("Team")]
	Team
}
