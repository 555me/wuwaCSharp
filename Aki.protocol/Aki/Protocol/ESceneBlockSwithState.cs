using Google.Protobuf.Reflection;

namespace Aki.Protocol;

public enum ESceneBlockSwithState
{
	[OriginalName("BStateAll")]
	BstateAll,
	[OriginalName("BStateSimple")]
	BstateSimple,
	[OriginalName("BStateComplete")]
	BstateComplete
}
