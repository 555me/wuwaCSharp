using Google.Protobuf.Reflection;

namespace Aki.Protocol;

public enum FsmStateBehaviorType
{
	[OriginalName("BT_Enter")]
	BtEnter,
	[OriginalName("BT_Exit")]
	BtExit,
	[OriginalName("BT_BindStart")]
	BtBindStart,
	[OriginalName("BT_BindEnd")]
	BtBindEnd,
	[OriginalName("BT_Task")]
	BtTask
}
