using Google.Protobuf.Reflection;

namespace Aki.Protocol;

public enum LivingStatus
{
	[OriginalName("Alive")]
	Alive,
	[OriginalName("Dead")]
	Dead,
	[OriginalName("Init")]
	Init,
	[OriginalName("Dying")]
	Dying,
	[OriginalName("LossDying")]
	LossDying
}
