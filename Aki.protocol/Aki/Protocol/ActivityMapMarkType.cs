using Google.Protobuf.Reflection;

namespace Aki.Protocol;

public enum ActivityMapMarkType
{
	[OriginalName("None")]
	None,
	[OriginalName("WithActivity")]
	WithActivity,
	[OriginalName("WithGuideQuest")]
	WithGuideQuest
}
