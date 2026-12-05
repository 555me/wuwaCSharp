using Google.Protobuf.Reflection;

namespace Aki.Protocol;

public enum SkinRewardActivityRewardState
{
	[OriginalName("InitState")]
	InitState,
	[OriginalName("TaskComplete")]
	TaskComplete,
	[OriginalName("TaskRewarded")]
	TaskRewarded
}
