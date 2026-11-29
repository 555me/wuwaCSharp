using Google.Protobuf.Reflection;

namespace Aki.Protocol;

public enum RogueTalentState
{
	[OriginalName("Unlock")]
	Unlock = 0,
	[OriginalName("Lock")]
	Lock = -1,
	[OriginalName("Active")]
	Active = 1
}
