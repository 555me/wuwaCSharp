using Google.Protobuf.Reflection;

namespace Aki.Protocol;

public enum PilotThrowOperationType
{
	[OriginalName("PTOThrow")]
	Ptothrow,
	[OriginalName("PTOCancel")]
	Ptocancel
}
