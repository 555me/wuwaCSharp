using Google.Protobuf.Reflection;

namespace Aki.Protocol;

public enum RogueArchiveState
{
	[OriginalName("CantSave")]
	CantSave,
	[OriginalName("CanSave")]
	CanSave,
	[OriginalName("Saved")]
	Saved
}
