using Google.Protobuf.Reflection;

namespace Aki.Protocol;

public enum ArchiveType
{
	[OriginalName("NoneArchive")]
	NoneArchive,
	[OriginalName("NormalArchive")]
	NormalArchive,
	[OriginalName("OverdueVersion")]
	OverdueVersion,
	[OriginalName("OverdueTime")]
	OverdueTime,
	[OriginalName("OverdueChangeSex")]
	OverdueChangeSex
}
