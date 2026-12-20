using Google.Protobuf.Reflection;

namespace Aki.Protocol;

public enum FollowShooterInteractPointLeaveState
{
	[OriginalName("LeaveStarted")]
	LeaveStarted,
	[OriginalName("LeaveFinished")]
	LeaveFinished
}
