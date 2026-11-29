using Google.Protobuf.Reflection;

namespace Aki.Protocol;

public enum ChatChannelNoticeType
{
	[OriginalName("None")]
	None,
	[OriginalName("EnterTeam")]
	EnterTeam,
	[OriginalName("ExitTeam")]
	ExitTeam,
	[OriginalName("ClearMessages")]
	ClearMessages
}
