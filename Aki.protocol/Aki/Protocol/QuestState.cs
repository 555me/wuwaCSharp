using Google.Protobuf.Reflection;

namespace Aki.Protocol;

public enum QuestState
{
	[OriginalName("InActive")]
	InActive,
	[OriginalName("Ready")]
	Ready,
	[OriginalName("Progress")]
	Progress,
	[OriginalName("Finish")]
	Finish,
	[OriginalName("Delete")]
	Delete
}
