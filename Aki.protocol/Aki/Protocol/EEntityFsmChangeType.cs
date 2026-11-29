using Google.Protobuf.Reflection;

namespace Aki.Protocol;

public enum EEntityFsmChangeType
{
	[OriginalName("Enter")]
	Enter = 0,
	[OriginalName("Exit")]
	Exit = 1,
	[OriginalName("BindStart")]
	BindStart = 3,
	[OriginalName("BindEnd")]
	BindEnd = 4,
	[OriginalName("Task")]
	Task = 5
}
