using Google.Protobuf.Reflection;

namespace Aki.Protocol.Debug;

public enum ECheatInput
{
	[OriginalName("ECheatInputDefault")]
	Default,
	[OriginalName("ECheatInputDel")]
	Del,
	[OriginalName("ECheatInputEnd")]
	End
}
