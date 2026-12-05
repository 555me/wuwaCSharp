using Google.Protobuf.Reflection;

namespace Aki.Protocol;

public enum EntityBeamReceiveType
{
	[OriginalName("BeginAction")]
	BeginAction,
	[OriginalName("CompleteAction")]
	CompleteAction,
	[OriginalName("StopAction")]
	StopAction
}
