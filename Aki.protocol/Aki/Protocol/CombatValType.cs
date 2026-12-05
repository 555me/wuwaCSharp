using Google.Protobuf.Reflection;

namespace Aki.Protocol;

public enum CombatValType
{
	[OriginalName("CVT_None")]
	CvtNone,
	[OriginalName("CVT_VirtualHp")]
	CvtVirtualHp
}
