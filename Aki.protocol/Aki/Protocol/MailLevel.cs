using Google.Protobuf.Reflection;

namespace Aki.Protocol;

public enum MailLevel
{
	[OriginalName("None")]
	None,
	[OriginalName("General")]
	General,
	[OriginalName("Important")]
	Important,
	[OriginalName("Administration")]
	Administration
}
