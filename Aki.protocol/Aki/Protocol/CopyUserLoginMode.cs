using Google.Protobuf.Reflection;

namespace Aki.Protocol;

public enum CopyUserLoginMode
{
	[OriginalName("CopyUserLoginModeNone")]
	None,
	[OriginalName("QuickFormation")]
	QuickFormation
}
