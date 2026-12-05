using Google.Protobuf.Reflection;

namespace Aki.Protocol;

public enum SourceType
{
	[OriginalName("UnDefine")]
	UnDefine = 0,
	[OriginalName("SourceEntity")]
	SourceEntity = 3,
	[OriginalName("SourceQuest")]
	SourceQuest = 4
}
