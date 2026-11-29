using Google.Protobuf.Reflection;

namespace Aki.Protocol;

public enum PhBaPlanAttrDeal
{
	[OriginalName("PhBaDefault")]
	PhBaDefault,
	[OriginalName("PhBaLock")]
	PhBaLock,
	[OriginalName("PhBaDiscard")]
	PhBaDiscard
}
