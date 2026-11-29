using Google.Protobuf.Reflection;

namespace Aki.Protocol;

public enum EControlState
{
	[OriginalName("EControlStateLetGo")]
	LetGo,
	[OriginalName("EControlStateFreeThrowing")]
	FreeThrowing,
	[OriginalName("EControlStateLockBaseThrowing")]
	LockBaseThrowing,
	[OriginalName("EControlStateLockEntityThrowing")]
	LockEntityThrowing
}
